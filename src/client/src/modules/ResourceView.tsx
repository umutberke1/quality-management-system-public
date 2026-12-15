import { FormEvent, useCallback, useEffect, useRef, useState } from 'react'
import { ArrowLeft, Check, ChevronLeft, ChevronRight, Download, FileText, KeyRound, Pencil, Plus, Search, Send, Trash2, Upload, X } from 'lucide-react'
import type { AuthUser } from '../auth/authApi'
import {
  downloadCsv,
  resourceApi,
  type FieldMeta,
  type FileInfo,
  type HistoryEntry,
  type Option,
  type ResourceMeta,
  type ResourceRecord,
} from '../data/resourceApi'
import { statusClass } from '../moduleData'

const APPROVE = 'records.approve'
const HISTORY_ACTIONS: Record<string, string> = { submit: 'Onaya gönderildi', approve: 'Onaylandı', reject: 'Reddedildi', revise: 'Revizyon kaydedildi' }
const MONTHS = ['Ocak', 'Şubat', 'Mart', 'Nisan', 'Mayıs', 'Haziran', 'Temmuz', 'Ağustos', 'Eylül', 'Ekim', 'Kasım', 'Aralık']
const currentYear = new Date().getFullYear()
const years = Array.from({ length: 8 }, (_, index) => currentYear + 1 - index)

type Lookups = Record<string, Option[]>
type Toast = (message: string) => void

// ── Katalog ve seçim listeleri ─────────────────────────────────────────────

const optionCache = new Map<string, Promise<Option[]>>()

function loadOptions(key: string) {
  if (!optionCache.has(key)) optionCache.set(key, resourceApi.options(key).catch((reason) => { optionCache.delete(key); throw reason }))
  return optionCache.get(key)!
}

export function invalidateOptions(key: string) { optionCache.delete(key) }

function useMeta(key: string) {
  const [meta, setMeta] = useState<ResourceMeta | null>(null)
  const [error, setError] = useState<string | null>(null)
  useEffect(() => {
    let live = true
    setMeta(null)
    resourceApi.catalog()
      .then((catalog) => {
        if (!live) return
        const found = catalog.find((item) => item.key === key)
        if (found) setMeta(found)
        else setError('Bu ekranın tanımı sunucuda bulunamadı.')
      })
      .catch((reason: Error) => live && setError(reason.message))
    return () => { live = false }
  }, [key])
  return { meta, error }
}

function useLookups(meta: ResourceMeta | null, extra: string[] = []) {
  const [lookups, setLookups] = useState<Lookups>({})
  const keys = [...new Set([...(meta?.fields.map((field) => field.lookup).filter((key): key is string => Boolean(key)) ?? []), ...extra])].join(',')
  useEffect(() => {
    if (!keys) return
    let live = true
    Promise.all(keys.split(',').map(async (key) => [key, await loadOptions(key).catch(() => [])] as const))
      .then((entries) => live && setLookups(Object.fromEntries(entries)))
    return () => { live = false }
  }, [keys])
  return lookups
}

const canWrite = (meta: ResourceMeta, user: AuthUser) => !meta.readOnly && user.permissions.includes(meta.permission)
const fieldCamel = (name: string) => name.charAt(0).toLowerCase() + name.slice(1)
const fieldKey = (field: FieldMeta) => fieldCamel(field.name)

// ── Değer biçimleme ─────────────────────────────────────────────

export function formatValue(field: FieldMeta, value: unknown, lookups: Lookups): string {
  if (value === null || value === undefined || value === '') return '—'
  switch (field.kind) {
    case 'lookup': return lookups[field.lookup ?? '']?.find((option) => option.id === value)?.label ?? '—'
    case 'multiLookup': {
      const ids = Array.isArray(value) ? value as string[] : []
      const labels = ids.map((id) => lookups[field.lookup ?? '']?.find((option) => option.id === id)?.label).filter(Boolean)
      return labels.length ? labels.join(', ') : '—'
    }
    case 'choice': return field.options?.find((option) => option.value === String(value))?.label ?? String(value)
    case 'boolean': return value ? 'Evet' : 'Hayır'
    case 'month': return MONTHS[Number(value) - 1] ?? String(value)
    case 'number': return Number(value).toLocaleString('tr-TR', { maximumFractionDigits: 4 })
    case 'date': {
      const text = String(value)
      const date = new Date(text.length === 10 ? `${text}T00:00:00` : text)
      if (Number.isNaN(date.getTime())) return text
      return text.length === 10
        ? date.toLocaleDateString('tr-TR')
        : date.toLocaleString('tr-TR', { dateStyle: 'short', timeStyle: 'short' })
    }
    default: return String(value)
  }
}

function recordTitle(meta: ResourceMeta, record: ResourceRecord, lookups: Lookups) {
  const preferred = ['name', 'title', 'code', 'description', 'plannedImprovement', 'serviceName', 'item']
  const field = preferred.map((name) => meta.fields.find((item) => fieldKey(item) === name)).find((item) => item && record[fieldKey(item)])
    ?? meta.fields.find((item) => item.kind !== 'boolean' && record[fieldKey(item)] !== null && record[fieldKey(item)] !== undefined)
  const text = field ? formatValue(field, record[fieldKey(field)], lookups) : meta.title
  return text.length > 90 ? `${text.slice(0, 87)}...` : text
}

function statusOf(meta: ResourceMeta, record: ResourceRecord) {
  const field = meta.statusField ? meta.fields.find((item) => item.name === meta.statusField) : undefined
  if (!field) return null
  const value = String(record[fieldKey(field)] ?? '')
  return { value, label: field.options?.find((option) => option.value === value)?.label ?? value }
}

// ── Liste ekranı ─────────────────────────────────────────────

type DrawerEntry =
  | { mode: 'view'; key: string; id: string }
  | { mode: 'form'; key: string; id?: string; defaults: Record<string, string> }

export function ResourceView({ resource, filters = {}, user, onToast, openRecordId, onDataChanged }: {
  resource: string
  filters?: Record<string, string>
  user: AuthUser
  onToast: Toast
  openRecordId?: string
  /** Kayıt eklenince, değişince veya silinince çağrılır; üst bilgi çubuğundaki duyuru ve özet sayıları yenilenir. */
  onDataChanged?: () => void
}) {
  const { meta, error: metaError } = useMeta(resource)
  const lookups = useLookups(meta, meta?.unitField ? ['units'] : [])
  const [search, setSearch] = useState('')
  const [appliedSearch, setAppliedSearch] = useState('')
  const [year, setYear] = useState('')
  const [unitId, setUnitId] = useState('')
  const [status, setStatus] = useState('')
  const [includeInactive, setIncludeInactive] = useState(false)
  const [page, setPage] = useState(1)
  const [items, setItems] = useState<ResourceRecord[]>([])
  const [total, setTotal] = useState(0)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [version, setVersion] = useState(0)
  const [stack, setStack] = useState<DrawerEntry[]>(openRecordId ? [{ mode: 'view', key: resource, id: openRecordId }] : [])
  const pageSize = 25
  const filterKey = JSON.stringify(filters)

  const activeFilters = useCallback(() => {
    const result: Record<string, string> = { ...filters }
    if (meta?.yearField && year) result[fieldCamel(meta.yearField)] = year
    if (meta?.unitField && unitId) result[fieldCamel(meta.unitField)] = unitId
    if (meta?.statusField && status) result[fieldCamel(meta.statusField)] = status
    return result
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [filterKey, meta, year, unitId, status])

  useEffect(() => { setPage(1) }, [appliedSearch, year, unitId, status, includeInactive, filterKey])
  useEffect(() => {
    const timer = window.setTimeout(() => setAppliedSearch(search.trim()), 300)
    return () => window.clearTimeout(timer)
  }, [search])
  useEffect(() => {
    if (!meta) return
    let live = true
    setLoading(true)
    resourceApi.list(resource, { search: appliedSearch, filters: activeFilters(), includeInactive, page, pageSize })
      .then((result) => { if (live) { setItems(result.items); setTotal(result.total); setError(null) } })
      .catch((reason: Error) => live && setError(reason.message))
      .finally(() => live && setLoading(false))
    return () => { live = false }
  }, [meta, resource, appliedSearch, activeFilters, includeInactive, page, version])

  if (metaError) return <div className="panel"><p className="form-error" role="alert">{metaError}</p></div>
  if (!meta) return <div className="loading-list" aria-label="Ekran yükleniyor">{[1, 2, 3].map((item) => <span key={item} />)}</div>

  const columns = meta.fields.filter((field) => field.inList && field.name !== meta.statusField && field.name !== 'isActive' && !(fieldCamel(field.name) in filters)).slice(0, 6)
  const writable = canWrite(meta, user)
  const hasActive = meta.fields.some((field) => field.name === 'isActive')
  const statusField = meta.statusField ? meta.fields.find((field) => field.name === meta.statusField) : undefined
  const changed = () => { invalidateOptions(resource); setVersion((value) => value + 1); onDataChanged?.() }

  const exportCsv = async () => {
    try {
      const all = await resourceApi.list(resource, { search: appliedSearch, filters: activeFilters(), includeInactive, pageSize: 500 })
      const fields = meta.fields.filter((field) => field.kind !== 'multiLookup' || lookups[field.lookup ?? ''])
      downloadCsv(`${resource}.csv`, fields.map((field) => field.label), all.items.map((item) => fields.map((field) => formatValue(field, item[fieldKey(field)], lookups))))
      onToast(`${all.items.length} kayıt Excel uyumlu CSV olarak indirildi.`)
    } catch (reason) {
      onToast(reason instanceof Error ? reason.message : 'Dışa aktarılamadı.')
    }
  }

  return <>
    <section className="panel records-panel">
      <div className="panel-heading records-heading">
        <div><h2>{meta.title}</h2><p>{loading ? 'Yükleniyor…' : `${total} kayıt`}</p></div>
        <div className="table-tools">
          <label><Search /><input type="search" value={search} onChange={(event) => setSearch(event.target.value)} aria-label="Kayıtlarda ara" placeholder="Tabloda ara" /></label>
          {meta.yearField && <select value={year} onChange={(event) => setYear(event.target.value)} aria-label="Yıla göre süz"><option value="">Tüm yıllar</option>{years.map((item) => <option key={item}>{item}</option>)}</select>}
          {meta.unitField && <select value={unitId} onChange={(event) => setUnitId(event.target.value)} aria-label="Birime göre süz"><option value="">Tüm birimler</option>{(lookups.units ?? []).map((option) => <option key={option.id} value={option.id}>{option.label}</option>)}</select>}
          {statusField?.options && <select value={status} onChange={(event) => setStatus(event.target.value)} aria-label="Duruma göre süz"><option value="">Tüm durumlar</option>{statusField.options.map((option) => <option key={option.value} value={option.value}>{option.label}</option>)}</select>}
          {hasActive && <label className="check-control"><input type="checkbox" checked={includeInactive} onChange={(event) => setIncludeInactive(event.target.checked)} />Pasifler</label>}
          <button className="icon-button" aria-label="Listeyi Excel uyumlu CSV olarak indir" title="Excel'e aktar" onClick={() => void exportCsv()}><Download /></button>
          {writable && <button className="primary-button" onClick={() => setStack([{ mode: 'form', key: resource, defaults: filters }])}><Plus />Yeni kayıt</button>}
        </div>
      </div>
      {error ? <p className="form-error" role="alert">{error}</p>
        : !loading && items.length === 0 ? <div className="empty-state"><Search /><h3>{appliedSearch || year || unitId || status ? 'Filtreyle eşleşen kayıt yok' : 'Bu bölüm henüz boş'}</h3><p>{writable ? 'Kılavuzdaki alanlarla ilk kaydı oluşturarak başlayın.' : 'Bu ekranda kayıt eklemek için yetkiniz yok.'}</p>{writable && !appliedSearch && <button className="primary-button" onClick={() => setStack([{ mode: 'form', key: resource, defaults: filters }])}><Plus />İlk kaydı oluştur</button>}</div>
        : <div className="table-responsive"><table>
          <thead><tr>{columns.map((field) => <th key={field.name} scope="col">{field.label}</th>)}{statusField && <th scope="col">{statusField.label}</th>}<th scope="col"><span className="visually-hidden">İşlem</span></th></tr></thead>
          <tbody>{items.map((item) => {
            const state = statusOf(meta, item)
            return <tr key={item.id} className={item.isActive === false ? 'inactive' : ''}>
              {columns.map((field, index) => <td key={field.name}>{index === 0 ? <button className="cell-link" onClick={() => setStack([{ mode: 'view', key: resource, id: item.id }])}>{formatValue(field, item[fieldKey(field)], lookups)}</button> : <span className={field.kind === 'longText' ? 'clamp' : ''}>{formatValue(field, item[fieldKey(field)], lookups)}</span>}</td>)}
              {statusField && <td>{state && <span className={`status-badge ${statusClass(state.value)}`}>{state.label}</span>}</td>}
              <td><button className="icon-button" aria-label="Kaydı aç" onClick={() => setStack([{ mode: 'view', key: resource, id: item.id }])}><ChevronRight /></button></td>
            </tr>
          })}</tbody>
        </table></div>}
      {total > pageSize && <div className="pager"><button className="secondary-button" disabled={page === 1} onClick={() => setPage(page - 1)}><ChevronLeft />Önceki</button><span>{page} / {Math.ceil(total / pageSize)}</span><button className="secondary-button" disabled={page * pageSize >= total} onClick={() => setPage(page + 1)}>Sonraki<ChevronRight /></button></div>}
    </section>
    {stack.length > 0 && <RecordDrawer stack={stack} setStack={setStack} user={user} onToast={onToast} onChanged={changed} version={version} />}
  </>
}

// ── Çekmece: kayıt ayrıntısı, form ve alt kayıtlar ─────────────────────────────────────────────

function RecordDrawer({ stack, setStack, user, onToast, onChanged, version }: {
  stack: DrawerEntry[]
  setStack: React.Dispatch<React.SetStateAction<DrawerEntry[]>>
  user: AuthUser
  onToast: Toast
  onChanged: () => void
  version: number
}) {
  const closeRef = useRef<HTMLButtonElement>(null)
  const entry = stack[stack.length - 1]
  const close = () => setStack([])
  const back = () => setStack((current) => current.slice(0, -1))
  const push = (next: DrawerEntry) => setStack((current) => [...current, next])

  useEffect(() => {
    const previous = document.activeElement instanceof HTMLElement ? document.activeElement : null
    const onKey = (event: KeyboardEvent) => { if (event.key === 'Escape') setStack([]) }
    document.addEventListener('keydown', onKey)
    return () => { document.removeEventListener('keydown', onKey); previous?.focus() }
  }, [setStack])
  useEffect(() => { closeRef.current?.focus() }, [stack.length])

  return <div className="detail-drawer" role="dialog" aria-modal="true" aria-labelledby="detail-title">
    <button className="drawer-scrim" aria-label="Kapat" tabIndex={-1} onClick={close} />
    <aside>
      <div className="drawer-head">
        {stack.length > 1 ? <button className="secondary-button" onClick={back}><ArrowLeft />Geri</button> : <span />}
        <button ref={closeRef} className="icon-button" aria-label="Kapat" onClick={close}><X /></button>
      </div>
      {entry.mode === 'form'
        ? <RecordForm key={`${entry.key}-${entry.id ?? 'new'}`} resource={entry.key} id={entry.id} defaults={entry.defaults} onCancel={stack.length > 1 ? back : close}
            onSaved={(record, created) => {
              onChanged()
              onToast(created ? 'Kayıt oluşturuldu.' : 'Değişiklikler kaydedildi.')
              setStack((current) => created && current.length === 1 ? [{ mode: 'view', key: entry.key, id: record.id }] : current.slice(0, -1))
            }} />
        : <RecordDetail key={`${entry.key}-${entry.id}-${version}`} resource={entry.key} id={entry.id} user={user} onToast={onToast} onChanged={onChanged} onClose={stack.length > 1 ? back : close} push={push} version={version} />}
    </aside>
  </div>
}

function RecordDetail({ resource, id, user, onToast, onChanged, onClose, push, version }: {
  resource: string; id: string; user: AuthUser; onToast: Toast; onChanged: () => void; onClose: () => void; push: (entry: DrawerEntry) => void; version: number
}) {
  const { meta } = useMeta(resource)
  const lookups = useLookups(meta)
  const [record, setRecord] = useState<ResourceRecord | null>(null)
  const [history, setHistory] = useState<HistoryEntry[]>([])
  const [error, setError] = useState<string | null>(null)
  const [busy, setBusy] = useState(false)

  useEffect(() => {
    let live = true
    resourceApi.get(resource, id).then((item) => live && setRecord(item)).catch((reason: Error) => live && setError(reason.message))
    resourceApi.history(resource, id).then((items) => live && setHistory(items)).catch(() => live && setHistory([]))
    return () => { live = false }
  }, [resource, id, version])

  if (error) return <p className="form-error" role="alert">{error}</p>
  if (!meta || !record) return <div className="loading-list" aria-label="Kayıt yükleniyor">{[1, 2, 3].map((item) => <span key={item} />)}</div>

  const writable = canWrite(meta, user)
  const state = statusOf(meta, record)
  const canApprove = user.permissions.includes(APPROVE)
  const run = async (action: () => Promise<unknown>, message: string) => {
    setBusy(true)
    try { await action(); onChanged(); onToast(message) } catch (reason) { onToast(reason instanceof Error ? reason.message : 'İşlem tamamlanamadı.') } finally { setBusy(false) }
  }
  const transition = (action: 'submit' | 'approve' | 'reject') => {
    let note: string | undefined
    if (action === 'reject') {
      note = window.prompt('Ret gerekçesini yazın (zorunlu):')?.trim()
      if (!note) return
    }
    void run(() => resourceApi.transition(resource, id, action, note), action === 'submit' ? 'Kayıt onaya gönderildi.' : action === 'approve' ? 'Kayıt onaylandı.' : 'Kayıt reddedildi.')
  }
  const remove = () => {
    const verb = meta.canDeactivate ? 'pasifleştirmek' : 'silmek'
    if (!window.confirm(`Bu kaydı ${verb} istiyor musunuz?${meta.canDeactivate ? ' Pasif kayıtlar listede "Pasifler" seçilerek görülebilir.' : ' Bu işlem geri alınamaz.'}`)) return
    setBusy(true)
    resourceApi.remove(resource, id)
      .then(() => { onChanged(); onToast(meta.canDeactivate ? 'Kayıt pasifleştirildi.' : 'Kayıt silindi.'); onClose() })
      .catch((reason: Error) => onToast(reason.message))
      .finally(() => setBusy(false))
  }
  const resetPassword = () => {
    const password = window.prompt('Yeni parola (en az 8 karakter):')
    if (!password) return
    void run(() => resourceApi.resetPassword(id, password), 'Parola güncellendi.')
  }

  return <>
    <span className="record-code">{meta.title}</span>
    <h2 id="detail-title">{recordTitle(meta, record, lookups)}</h2>
    {state && <p><span className={`status-badge ${statusClass(state.value)}`}>{state.label}</span>{record.isActive === false && <span className="status-badge taslak">Pasif</span>}</p>}
    <dl>{meta.fields.map((field) => <div key={field.name}><dt>{field.label}</dt><dd>{formatValue(field, record[fieldKey(field)], lookups)}</dd></div>)}</dl>
    {writable && <div className="drawer-actions">
      {meta.approval && ['draft', 'rejected'].includes(state?.value ?? '') && <button className="primary-button" disabled={busy} onClick={() => transition('submit')}><Send />Onaya gönder</button>}
      {meta.approval && state?.value === 'pending' && canApprove && <><button className="primary-button" disabled={busy} onClick={() => transition('approve')}><Check />Onayla</button><button className="danger-button" disabled={busy} onClick={() => transition('reject')}><X />Reddet</button></>}
      {state?.value !== 'pending' && <button className="secondary-button" disabled={busy} onClick={() => push({ mode: 'form', key: resource, id, defaults: {} })}><Pencil />Düzenle</button>}
      {resource === 'users' && <button className="secondary-button" disabled={busy} onClick={resetPassword}><KeyRound />Parola belirle</button>}
      {(record.isActive !== false || !meta.canDeactivate) && <button className="danger-button" disabled={busy} onClick={remove}><Trash2 />{meta.canDeactivate ? 'Pasifleştir' : 'Sil'}</button>}
    </div>}
    {meta.files && <FileSection resource={resource} id={id} writable={writable} onToast={onToast} onChanged={() => resourceApi.history(resource, id).then(setHistory).catch(() => undefined)} />}
    {meta.children.map((child) => <ChildList key={`${child.resource}-${child.foreignKey}`} title={child.title} resource={child.resource} foreignKey={fieldCamel(child.foreignKey)} parentId={id} user={user} push={push} version={version} />)}
    {history.length > 0 && <div className="record-history"><h3>İşlem geçmişi</h3><ol>{history.map((item, index) => <li key={`${item.at}-${index}`}><strong>{HISTORY_ACTIONS[item.action] ?? item.action}</strong>{item.note && <em>{item.note}</em>}<span>{item.userName ?? 'Sistem'} · {new Date(item.at).toLocaleString('tr-TR', { dateStyle: 'short', timeStyle: 'short' })}</span></li>)}</ol></div>}
  </>
}

function ChildList({ title, resource, foreignKey, parentId, user, push, version }: {
  title: string; resource: string; foreignKey: string; parentId: string; user: AuthUser; push: (entry: DrawerEntry) => void; version: number
}) {
  const { meta } = useMeta(resource)
  const lookups = useLookups(meta)
  const [items, setItems] = useState<ResourceRecord[] | null>(null)
  useEffect(() => {
    let live = true
    resourceApi.list(resource, { filters: { [foreignKey]: parentId }, pageSize: 200 })
      .then((page) => live && setItems(page.items)).catch(() => live && setItems([]))
    return () => { live = false }
  }, [resource, foreignKey, parentId, version])
  if (!meta) return null
  const columns = meta.fields.filter((field) => field.inList && fieldKey(field) !== foreignKey).slice(0, 3)
  return <section className="child-section">
    <div><h3>{title}</h3>{canWrite(meta, user) && <button className="secondary-button" onClick={() => push({ mode: 'form', key: resource, defaults: { [foreignKey]: parentId } })}><Plus />Ekle</button>}</div>
    {items === null ? <p className="muted">Yükleniyor…</p> : items.length === 0 ? <p className="muted">Kayıt yok.</p>
      : <ul>{items.map((item) => <li key={item.id}><button onClick={() => push({ mode: 'view', key: resource, id: item.id })}>
        <span>{columns.map((field) => formatValue(field, item[fieldKey(field)], lookups)).join(' · ')}</span>
        {statusOf(meta, item) && <span className={`status-badge ${statusClass(statusOf(meta, item)!.value)}`}>{statusOf(meta, item)!.label}</span>}
        <ChevronRight /></button></li>)}</ul>}
  </section>
}

function FileSection({ resource, id, writable, onToast, onChanged }: { resource: string; id: string; writable: boolean; onToast: Toast; onChanged: () => void }) {
  const [files, setFiles] = useState<FileInfo[]>([])
  const [uploading, setUploading] = useState(false)
  const inputRef = useRef<HTMLInputElement>(null)
  const reload = useCallback(() => { resourceApi.files(resource, id).then(setFiles).catch(() => setFiles([])) }, [resource, id])
  useEffect(reload, [reload])

  const upload = async (file: File | undefined) => {
    if (!file) return
    setUploading(true)
    try { await resourceApi.upload(resource, id, file); reload(); onChanged(); onToast(`${file.name} yüklendi.`) }
    catch (reason) { onToast(reason instanceof Error ? reason.message : 'Dosya yüklenemedi.') }
    finally { setUploading(false); if (inputRef.current) inputRef.current.value = '' }
  }
  const remove = async (file: FileInfo) => {
    if (!window.confirm(`${file.fileName} dosyası silinsin mi?`)) return
    try { await resourceApi.deleteFile(file.id); reload(); onChanged(); onToast('Dosya silindi.') }
    catch (reason) { onToast(reason instanceof Error ? reason.message : 'Dosya silinemedi.') }
  }

  return <section className="child-section">
    <div><h3>Dosyalar ve kanıtlar</h3>{writable && <label className="secondary-button upload-button"><Upload />{uploading ? 'Yükleniyor…' : 'Dosya ekle'}<input ref={inputRef} type="file" disabled={uploading} onChange={(event) => void upload(event.target.files?.[0])} /></label>}</div>
    {files.length === 0 ? <p className="muted">Dosya eklenmemiş. En fazla 20 MB; PDF, Office, görsel, metin ve ZIP dosyaları kabul edilir.</p>
      : <ul>{files.map((file) => <li key={file.id} className="file-row"><FileText /><span><strong>{file.fileName}</strong><small>{(file.sizeBytes / 1024).toLocaleString('tr-TR', { maximumFractionDigits: 0 })} KB · {file.uploadedBy ?? '—'} · {new Date(file.uploadedAtUtc).toLocaleDateString('tr-TR')}</small></span>
        <button className="icon-button" aria-label={`${file.fileName} indir`} onClick={() => void resourceApi.download(file).catch((reason: Error) => onToast(reason.message))}><Download /></button>
        {writable && <button className="icon-button" aria-label={`${file.fileName} sil`} onClick={() => void remove(file)}><Trash2 /></button>}</li>)}</ul>}
  </section>
}

// ── Form ─────────────────────────────────────────────

function RecordForm({ resource, id, defaults, onCancel, onSaved }: {
  resource: string; id?: string; defaults: Record<string, string>; onCancel: () => void; onSaved: (record: ResourceRecord, created: boolean) => void
}) {
  const { meta } = useMeta(resource)
  const lookups = useLookups(meta)
  const [values, setValues] = useState<Record<string, unknown> | null>(null)
  const [password, setPassword] = useState('')
  const [error, setError] = useState<string | null>(null)
  const [saving, setSaving] = useState(false)

  useEffect(() => {
    if (!id) return
    resourceApi.get(resource, id).then(setValues).catch((reason: Error) => setError(reason.message))
  }, [resource, id])
  useEffect(() => {
    if (!meta || id) return
    const initial: Record<string, unknown> = {}
    for (const field of meta.fields) {
      const key = fieldKey(field)
      if (key in defaults) initial[key] = defaults[key]
      else if (field.name === 'isActive') initial[key] = true
      else if (field.kind === 'year') initial[key] = currentYear
      else if (field.kind === 'boolean') initial[key] = false
      else if (field.kind === 'multiLookup') initial[key] = []
    }
    // Varsayılanlar kullanıcının girdiği değerlerin üzerine yazılmaz.
    setValues((current) => current ? { ...initial, ...current } : initial)
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [meta, id])

  if (!meta || !values) return error ? <p className="form-error" role="alert">{error}</p> : <div className="loading-list" aria-label="Form yükleniyor">{[1, 2, 3].map((item) => <span key={item} />)}</div>

  const editable = meta.fields.filter((field) => !field.readOnly && !(fieldKey(field) in defaults))
  const set = (key: string, value: unknown) => setValues((current) => ({ ...current, [key]: value }))

  const submit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    setError(null)
    const body: Record<string, unknown> = {}
    for (const field of meta.fields.filter((item) => !item.readOnly)) {
      const key = fieldKey(field)
      const value = values[key]
      if (field.kind === 'multiLookup') body[key] = Array.isArray(value) ? value : []
      else if (field.kind === 'boolean') body[key] = Boolean(value)
      else if (value === '' || value === undefined) body[key] = null
      else if (['number', 'integer', 'year', 'month'].includes(field.kind)) body[key] = Number(String(value).replace(',', '.'))
      else body[key] = value
    }
    if (resource === 'users' && !id) body.password = password
    setSaving(true)
    try {
      const saved = id ? await resourceApi.update(resource, id, body) : await resourceApi.create(resource, body)
      invalidateOptions(resource)
      onSaved(saved, !id)
    } catch (reason) {
      setError(reason instanceof Error ? reason.message : 'Kayıt kaydedilemedi.')
    } finally {
      setSaving(false)
    }
  }

  return <form className="drawer-form" onSubmit={(event) => void submit(event)} noValidate>
    <span className="record-code">{meta.title}</span>
    <h2 id="detail-title">{id ? 'Kaydı düzenle' : 'Yeni kayıt'}</h2>
    <div className="form-grid">
      {editable.map((field) => <FieldInput key={field.name} field={field} value={values[fieldKey(field)]} lookups={lookups} onChange={(value) => set(fieldKey(field), value)} />)}
      {resource === 'users' && !id && <label className="wide"><span>İlk parola <b aria-hidden="true">*</b></span><input type="password" autoComplete="new-password" minLength={8} required value={password} onChange={(event) => setPassword(event.target.value)} /><small>En az 8 karakter. Parola yalnız özet (hash) olarak saklanır.</small></label>}
    </div>
    {meta.approval && !id && <p className="muted">Kayıt taslak olarak oluşturulur; ardından onaya gönderebilirsiniz.</p>}
    {error && <p className="form-error" role="alert">{error}</p>}
    <div className="form-actions"><button type="button" className="secondary-button" onClick={onCancel}>Vazgeç</button><button className="primary-button" type="submit" disabled={saving}>{saving ? 'Kaydediliyor…' : 'Kaydet'}</button></div>
  </form>
}

function FieldInput({ field, value, lookups, onChange }: { field: FieldMeta; value: unknown; lookups: Lookups; onChange: (value: unknown) => void }) {
  const label = <span>{field.label}{field.required && <b aria-hidden="true"> *</b>}</span>
  const text = value === null || value === undefined ? '' : String(value)
  const common = { required: field.required, 'aria-required': field.required }
  switch (field.kind) {
    case 'longText':
      return <label className="wide">{label}<textarea {...common} maxLength={field.maxLength ?? undefined} value={text} onChange={(event) => onChange(event.target.value)} /></label>
    case 'number':
      return <label>{label}<input {...common} type="text" inputMode="decimal" value={text} onChange={(event) => onChange(event.target.value)} /></label>
    case 'integer':
      return <label>{label}<input {...common} type="number" step={1} value={text} onChange={(event) => onChange(event.target.value)} /></label>
    case 'year':
      return <label>{label}<input {...common} type="number" min={2000} max={2100} value={text} onChange={(event) => onChange(event.target.value)} /></label>
    case 'month':
      return <label>{label}<select {...common} value={text} onChange={(event) => onChange(event.target.value)}><option value="">Seçiniz</option>{MONTHS.map((month, index) => <option key={month} value={index + 1}>{month}</option>)}</select></label>
    case 'date':
      return <label>{label}<input {...common} type="date" value={text.slice(0, 10)} onChange={(event) => onChange(event.target.value)} /></label>
    case 'boolean':
      return <label className="check-control"><input type="checkbox" checked={Boolean(value)} onChange={(event) => onChange(event.target.checked)} />{field.label}</label>
    case 'choice':
      return <label>{label}<select {...common} value={text} onChange={(event) => onChange(event.target.value)}><option value="">Seçiniz</option>{field.options?.map((option) => <option key={option.value} value={option.value}>{option.label}</option>)}</select></label>
    case 'lookup':
      return <label>{label}<select {...common} value={text} onChange={(event) => onChange(event.target.value)}><option value="">{field.required ? 'Seçiniz' : '— Yok —'}</option>{(lookups[field.lookup ?? ''] ?? []).map((option) => <option key={option.id} value={option.id}>{option.label}</option>)}</select></label>
    case 'multiLookup': {
      const selected = new Set(Array.isArray(value) ? value as string[] : [])
      const options = lookups[field.lookup ?? ''] ?? []
      return <fieldset className="wide multi-check"><legend>{field.label}</legend>{options.length === 0 ? <p className="muted">Seçenek yok.</p> : options.map((option) => <label key={option.id}><input type="checkbox" checked={selected.has(option.id)} onChange={(event) => {
        const next = new Set(selected)
        if (event.target.checked) next.add(option.id)
        else next.delete(option.id)
        onChange([...next])
      }} />{option.label}</label>)}</fieldset>
    }
    default:
      return <label>{label}<input {...common} maxLength={field.maxLength ?? undefined} value={text} onChange={(event) => onChange(event.target.value)} /></label>
  }
}
