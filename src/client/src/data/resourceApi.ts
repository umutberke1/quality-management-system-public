// Kalite modüllerinin ortak API istemcisi (/api/v1/resources, /dashboard, /reports).
import { authFetch } from '../auth/authApi'

export type FieldKind =
  | 'text' | 'longText' | 'number' | 'integer' | 'year' | 'month' | 'date' | 'boolean' | 'choice' | 'lookup' | 'multiLookup'

export type FieldOption = { value: string; label: string }

export type FieldMeta = {
  name: string
  label: string
  kind: FieldKind
  required: boolean
  lookup: string | null
  options: FieldOption[] | null
  inList: boolean
  readOnly: boolean
  maxLength: number | null
}

export type ChildLink = { resource: string; foreignKey: string; title: string }

export type ResourceMeta = {
  key: string
  title: string
  fields: FieldMeta[]
  unitField: string | null
  yearField: string | null
  statusField: string | null
  approval: boolean
  files: boolean
  canDeactivate: boolean
  readOnly: boolean
  permission: string
  children: ChildLink[]
}

export type ResourceRecord = { id: string; [key: string]: unknown }
export type ResourcePage = { items: ResourceRecord[]; total: number; page: number; pageSize: number }
export type Option = { id: string; label: string }
export type HistoryEntry = { kind: string; action: string; note: string | null; userName: string | null; at: string }
export type FileInfo = { id: string; fileName: string; contentType: string | null; sizeBytes: number; uploadedBy: string | null; uploadedAtUtc: string }

export type RateRow = { code: string; name: string; target: number | null; actual: number | null; rate: number | null }
export type Dashboard = {
  year: number
  pendingApprovals: number
  risksUnderWatch: number
  activitiesAwaitingEvidence: number
  publishedOrActive: number
  strategic: { overallRate: number | null; indicatorsOnTarget: number; indicatorsWithData: number; byAim: RateRow[] }
  pdca: { plan: number | null; do: number | null; check: number | null; act: number | null; overall: number | null }
  recent: Array<{ summary: string; userName: string | null; unitName: string | null; at: string; resourceKey: string; recordId: string }>
  tasks: Array<{ resourceKey: string; recordId: string; title: string; unitName: string | null; status: string }>
  announcements: Array<{ id: string; title: string; content: string; importance: string; publishFrom: string; isRead: boolean }>
}
export type ReportTable = { title: string; columns: string[]; rows: Array<Array<string | number | null>> }

export class ApiError extends Error {
  constructor(message: string, readonly status: number) { super(message) }
}

async function request<T>(path: string, init: RequestInit = {}): Promise<T> {
  let response: Response
  try {
    response = await authFetch(path, init)
  } catch {
    throw new ApiError('Sunucuya ulaşılamadı. Bağlantınızı kontrol edip yeniden deneyin.', 0)
  }
  if (!response.ok) {
    let message = response.status === 403 ? 'Bu işlem için yetkiniz yok.' : response.status === 404 ? 'Kayıt bulunamadı.' : 'İşlem tamamlanamadı.'
    try {
      const body = await response.json() as { detail?: string; title?: string; errors?: Record<string, string[]> }
      message = body.detail ?? Object.values(body.errors ?? {})[0]?.[0] ?? body.title ?? message
    } catch { /* gövde yoksa varsayılan mesaj */ }
    throw new ApiError(message, response.status)
  }
  if (response.status === 204) return undefined as T
  return await response.json() as T
}

const json = (method: string, body?: unknown): RequestInit => ({
  method,
  headers: { 'Content-Type': 'application/json' },
  body: body === undefined ? undefined : JSON.stringify(body),
})

const base = '/api/v1/resources'
let catalogPromise: Promise<ResourceMeta[]> | null = null

export const resourceApi = {
  catalog() {
    catalogPromise ??= request<ResourceMeta[]>(base).catch((reason) => { catalogPromise = null; throw reason })
    return catalogPromise
  },
  list(key: string, query: { search?: string; filters?: Record<string, string>; includeInactive?: boolean; page?: number; pageSize?: number } = {}) {
    const params = new URLSearchParams()
    if (query.search) params.set('search', query.search)
    if (query.includeInactive) params.set('includeInactive', 'true')
    params.set('page', String(query.page ?? 1))
    params.set('pageSize', String(query.pageSize ?? 50))
    for (const [name, value] of Object.entries(query.filters ?? {})) if (value) params.set(`filter.${name}`, value)
    return request<ResourcePage>(`${base}/${key}?${params}`)
  },
  options: (key: string) => request<Option[]>(`${base}/${key}/options`),
  get: (key: string, id: string) => request<ResourceRecord>(`${base}/${key}/${id}`),
  create: (key: string, body: Record<string, unknown>) => request<ResourceRecord>(`${base}/${key}`, json('POST', body)),
  update: (key: string, id: string, body: Record<string, unknown>) => request<ResourceRecord>(`${base}/${key}/${id}`, json('PUT', body)),
  remove: (key: string, id: string) => request<void>(`${base}/${key}/${id}`, { method: 'DELETE' }),
  transition: (key: string, id: string, action: 'submit' | 'approve' | 'reject', note?: string) =>
    request<ResourceRecord>(`${base}/${key}/${id}/${action}`, json('POST', { note: note ?? null })),
  history: (key: string, id: string) => request<HistoryEntry[]>(`${base}/${key}/${id}/history`),
  resetPassword: (id: string, password: string) => request<void>(`${base}/users/${id}/password`, json('POST', { password })),
  files: (key: string, id: string) => request<FileInfo[]>(`${base}/${key}/${id}/files`),
  upload(key: string, id: string, file: File) {
    const form = new FormData()
    form.append('file', file)
    return request<FileInfo>(`${base}/${key}/${id}/files`, { method: 'POST', body: form })
  },
  deleteFile: (fileId: string) => request<void>(`${base}/files/${fileId}`, { method: 'DELETE' }),
  async download(file: FileInfo) {
    const response = await authFetch(`${base}/files/${file.id}`)
    if (!response.ok) throw new ApiError('Dosya indirilemedi.', response.status)
    saveBlob(await response.blob(), file.fileName)
  },
}

export const insightsApi = {
  dashboard: (year: number, unitId?: string) =>
    request<Dashboard>(`/api/v1/dashboard?year=${year}${unitId ? `&unitId=${unitId}` : ''}`),
  report: (name: string, year: number, unitId?: string) =>
    request<ReportTable>(`/api/v1/reports/${name}?year=${year}${unitId ? `&unitId=${unitId}` : ''}`),
  markRead: (id: string) => request<void>(`/api/v1/announcements/${id}/read`, { method: 'POST' }),
}

export function saveBlob(blob: Blob, fileName: string) {
  const url = URL.createObjectURL(blob)
  const link = document.createElement('a')
  link.href = url
  link.download = fileName
  link.click()
  URL.revokeObjectURL(url)
}

/** Excel'in Türkçe ayarlarıyla açabileceği CSV (noktalı virgül, UTF-8 BOM). */
export function downloadCsv(fileName: string, columns: string[], rows: Array<Array<unknown>>) {
  const cell = (value: unknown) => `"${String(value ?? '').replaceAll('"', '""')}"`
  const text = [columns, ...rows].map((row) => row.map(cell).join(';')).join('\r\n')
  saveBlob(new Blob([`﻿${text}`], { type: 'text/csv;charset=utf-8' }), fileName)
}
