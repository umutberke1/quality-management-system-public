import { cleanup, fireEvent, render, screen, waitFor } from '@testing-library/react'
import { afterEach, beforeEach, expect, test, vi } from 'vitest'
import { App } from './App'
import { DOCUMENT_TYPE_POLICY } from './moduleData'

// Testlerdeki sahte API'nin kabul ettiği hesap; gerçek bir parola değildir.
const TEST_ACCOUNT = { username: 'test.kullanici', email: 'test.kullanici@belek.edu.tr', password: 'test-parolasi', fullName: 'Test Kullanıcısı' }
const TEST_USER = {
  id: '1', username: TEST_ACCOUNT.username, email: TEST_ACCOUNT.email, fullName: TEST_ACCOUNT.fullName,
  roles: ['Kalite Yöneticisi'], permissions: ['records.manage', 'records.approve', 'system.manage', 'units.manage'],
}

const field = (name: string, label: string, kind: string, extra: Record<string, unknown> = {}) =>
  ({ name, label, kind, required: false, lookup: null, options: null, inList: true, readOnly: false, maxLength: null, ...extra })
const meta = (key: string, title: string, fields: unknown[], extra: Record<string, unknown> = {}) => ({
  key, title, fields, unitField: null, yearField: null, statusField: null, approval: false, files: false,
  canDeactivate: false, readOnly: false, permission: 'records.manage', children: [], ...extra,
})
const CATALOG = [
  meta('quality_documents', 'Dokümantasyon', [
    field('documentTypeId', 'Doküman türü', 'lookup', { required: true, lookup: 'document_types' }),
    field('name', 'Doküman adı', 'text', { required: true }),
    field('code', 'Kod', 'text', { required: true }),
    field('status', 'Durum', 'choice', { readOnly: true, options: [{ value: 'draft', label: 'Taslak' }, { value: 'pending', label: 'Onay bekliyor' }] }),
  ], { statusField: 'status', approval: true, files: true }),
  meta('risks', 'Risk kütüğü', [field('description', 'Risk tanımı', 'longText', { required: true })]),
  meta('units', 'Birimler', [field('code', 'Kısa kod', 'text'), field('name', 'Ad', 'text')], { permission: 'units.manage' }),
]
const DASHBOARD = {
  year: 2026, pendingApprovals: 3, risksUnderWatch: 2, activitiesAwaitingEvidence: 1, publishedOrActive: 7,
  strategic: { overallRate: 80, indicatorsOnTarget: 4, indicatorsWithData: 5, byAim: [{ code: 'A1', name: 'Eğitim', target: 100, actual: 80, rate: 80 }] },
  pdca: { plan: 50, do: 40, check: null, act: 10, overall: 33.3 },
  recent: [], tasks: [{ resourceKey: 'quality_documents', recordId: 'd1', title: 'Kalite Politikası', unitName: 'Rektörlük', status: 'pending' }],
  announcements: [{ id: 'a1', title: 'Öz değerlendirme takvimi', content: 'Raporlar ay sonuna kadar yüklenir.', importance: 'important', publishFrom: '2026-12-01', isRead: false }],
}

let apiStatus = 200
let documents: Array<Record<string, unknown>> = []

function jsonResponse(status: number, body: unknown) {
  return { ok: status >= 200 && status < 300, status, json: async () => body } as Response
}

const fetchMock = vi.fn(async (url: string, init?: RequestInit) => {
  const path = url.split('?')[0]
  const method = init?.method ?? 'GET'
  if (path.endsWith('/api/v1/auth/login')) {
    const { identifier, password } = JSON.parse(String(init?.body)) as { identifier: string; password: string }
    const known = [TEST_ACCOUNT.username, TEST_ACCOUNT.email].includes(identifier.trim().toLowerCase())
    return known && password === TEST_ACCOUNT.password
      ? jsonResponse(200, { token: 'test-belirteci', expiresAtUtc: new Date(Date.now() + 3_600_000).toISOString(), user: TEST_USER })
      : jsonResponse(401, { title: 'Giriş başarısız' })
  }
  if (path.endsWith('/api/v1/auth/logout')) return jsonResponse(204, null)
  if (apiStatus !== 200) return jsonResponse(apiStatus, {})
  if (path.endsWith('/api/v1/dashboard')) return jsonResponse(200, DASHBOARD)
  if (path.endsWith('/api/v1/resources')) return jsonResponse(200, CATALOG)
  if (path.endsWith('/options')) return jsonResponse(200, path.includes('document_types') ? [{ id: DOCUMENT_TYPE_POLICY, label: 'Politika' }] : [])
  if (path.endsWith('/history') || path.endsWith('/files')) return jsonResponse(200, [])
  if (path.endsWith('/api/v1/resources/quality_documents') && method === 'POST') {
    const created = { id: 'yeni-1', status: 'draft', ...JSON.parse(String(init?.body)) }
    documents.push(created)
    return jsonResponse(201, created)
  }
  const single = path.match(/\/api\/v1\/resources\/quality_documents\/([^/]+)$/)
  if (single) return jsonResponse(200, documents.find((item) => item.id === single[1]))
  if (path.includes('/api/v1/resources/')) {
    const items = path.endsWith('quality_documents') ? documents : []
    return jsonResponse(200, { items, total: items.length, page: 1, pageSize: 25 })
  }
  return jsonResponse(404, {})
})
vi.stubGlobal('fetch', fetchMock)

beforeEach(() => {
  // Node 26'da localStorage bayraksız tanımsız olabilir.
  window.localStorage?.clear()
  window.sessionStorage?.clear()
  apiStatus = 200
  documents = []
  fetchMock.mockClear()
})
afterEach(() => cleanup())

function renderApp({ signedIn = true } = {}) {
  if (signedIn) {
    window.sessionStorage.setItem('bu-kys-oturum', JSON.stringify({
      token: 'test-belirteci',
      expiresAtUtc: new Date(Date.now() + 3_600_000).toISOString(),
      user: { ...TEST_USER, role: 'Kalite Yöneticisi', initials: 'TK' },
    }))
  }
  return render(<App />)
}

function login(identifier: string, password: string) {
  fireEvent.change(screen.getByLabelText(/e-posta veya kullanıcı adı/i), { target: { value: identifier } })
  fireEvent.change(screen.getByLabelText(/^parola$/i), { target: { value: password } })
  fireEvent.click(screen.getByRole('button', { name: /giriş yap/i }))
}

test('uygulama giriş ekranıyla açılır', () => {
  renderApp({ signedIn: false })
  expect(screen.getByRole('heading', { name: /oturum açın/i })).toBeInTheDocument()
  expect(screen.queryByRole('heading', { name: /kalite süreçlerinde ortak görünüm/i })).not.toBeInTheDocument()
  expect(screen.queryByText(/deneme hesabı/i)).not.toBeInTheDocument()
})

test('hatalı parola ile giriş reddedilir', async () => {
  renderApp({ signedIn: false })
  login(TEST_ACCOUNT.username, 'yanlis-parola')
  expect(await screen.findByRole('alert')).toHaveTextContent(/hatalı/i)
})

test('sunucuya ulaşılamazsa anlaşılır hata gösterilir', async () => {
  fetchMock.mockRejectedValueOnce(new TypeError('Failed to fetch'))
  renderApp({ signedIn: false })
  login(TEST_ACCOUNT.username, TEST_ACCOUNT.password)
  expect(await screen.findByRole('alert')).toHaveTextContent(/sunucuya ulaşılamadı/i)
})

test('kullanıcı adı ile giriş yapılır', async () => {
  renderApp({ signedIn: false })
  login(TEST_ACCOUNT.username, TEST_ACCOUNT.password)
  expect(await screen.findByRole('heading', { name: /kalite süreçlerinde ortak görünüm/i })).toBeInTheDocument()
  const loginCall = fetchMock.mock.calls.find(([url]) => url.endsWith('/api/v1/auth/login'))!
  expect(JSON.parse(String(loginCall[1]?.body))).toMatchObject({ identifier: TEST_ACCOUNT.username, remember: false })
})

test('e-posta ile giriş yapılır ve oturum kapatılabilir', async () => {
  renderApp({ signedIn: false })
  login(TEST_ACCOUNT.email.toUpperCase(), TEST_ACCOUNT.password)
  expect((await screen.findAllByText(TEST_ACCOUNT.fullName)).length).toBeGreaterThan(0)
  fireEvent.click(screen.getByRole('button', { name: /oturumu kapat/i }))
  expect(screen.getByRole('heading', { name: /oturum açın/i })).toBeInTheDocument()
  expect(fetchMock.mock.calls.some(([url]) => url.endsWith('/api/v1/auth/logout'))).toBe(true)
  expect(window.sessionStorage.getItem('bu-kys-oturum')).toBeNull()
})

test('API isteğine belirteç eklenir, 401 gelince giriş ekranına dönülür', async () => {
  apiStatus = 401
  renderApp()
  expect(await screen.findByRole('heading', { name: /oturum açın/i })).toBeInTheDocument()
  expect(screen.getByRole('status')).toHaveTextContent(/süresi doldu/i)
  const dashboardCall = fetchMock.mock.calls.find(([url]) => url.includes('/api/v1/dashboard'))!
  expect(new Headers(dashboardCall[1]?.headers).get('Authorization')).toBe('Bearer test-belirteci')
})

test('genel bakış özetini veritabanından gösterir', async () => {
  renderApp()
  expect(screen.getByRole('heading', { name: /kalite süreçlerinde ortak görünüm/i })).toBeInTheDocument()
  expect(await screen.findByText('Kalite Politikası')).toBeInTheDocument()
  expect(screen.getByText('5 göstergenin 4\'i hedefte')).toBeInTheDocument()
  expect(screen.getByRole('button', { name: '1 okunmamış duyuru' })).toBeInTheDocument()
  expect(screen.getByRole('heading', { name: /kılavuzdaki modüller/i })).toBeInTheDocument()
})

test('risk matrisi alt görünümünü açar ve puanı günceller', async () => {
  renderApp()
  fireEvent.click(screen.getAllByRole('button', { name: /risk yönetimi/i })[0])
  fireEvent.click(screen.getByRole('tab', { name: 'Risk Matrisi' }))
  expect(screen.getByRole('heading', { name: 'Risk Matrisi' })).toBeInTheDocument()
  fireEvent.click(screen.getByRole('button', { name: /etki 5, olasılık 5, puan 25/i }))
  expect(screen.getByText(/25 · çok yüksek/i)).toBeInTheDocument()
  await waitFor(() => expect(fetchMock.mock.calls.some(([url]) => url.includes('/api/v1/resources/risks?'))).toBe(true))
})

test('sistem yönetimi ve mobil arama kontrollerini erişilebilir sunar', () => {
  renderApp()
  fireEvent.click(screen.getAllByRole('button', { name: 'Sistem Yönetimi' })[0])
  expect(screen.getByRole('tab', { name: 'Personel Yetkilendirme Yönetimi' })).toBeInTheDocument()
  expect(screen.getByRole('tab', { name: 'Uygulama İzinlerim' })).toBeInTheDocument()
  const searchToggle = screen.getAllByRole('button', { name: 'Aramayı aç' }).at(-1)!
  fireEvent.click(searchToggle)
  expect(screen.getAllByRole('button', { name: 'Aramayı kapat' }).at(-1)).toHaveAttribute('aria-expanded', 'true')
})

test('politika kaydını API ile oluşturur ve onaya gönderme adımını sunar', async () => {
  renderApp()
  fireEvent.click(screen.getAllByRole('button', { name: 'Politika' })[0])
  fireEvent.click(await screen.findByRole('button', { name: /yeni kayıt/i }))
  fireEvent.change(await screen.findByLabelText(/doküman adı/i), { target: { value: 'Test Politikası' } })
  fireEvent.change(screen.getByLabelText(/^kod/i), { target: { value: 'POL-TEST' } })
  expect(screen.queryByLabelText(/doküman türü/i)).not.toBeInTheDocument()
  fireEvent.click(screen.getByRole('button', { name: 'Kaydet' }))

  await waitFor(() => expect(documents).toHaveLength(1))
  expect(documents[0]).toMatchObject({ name: 'Test Politikası', code: 'POL-TEST', documentTypeId: DOCUMENT_TYPE_POLICY })
  expect(await screen.findByRole('button', { name: 'Onaya gönder' })).toBeInTheDocument()
  expect(screen.getByText('Dosyalar ve kanıtlar')).toBeInTheDocument()
})

test('duyuru paneli açılınca ve kayıt kaydedilince duyurular yeniden yüklenir', async () => {
  renderApp()
  const dashboardCalls = () => fetchMock.mock.calls.filter(([url]) => url.includes('/api/v1/dashboard')).length
  const bell = await screen.findByRole('button', { name: '1 okunmamış duyuru' })
  const initial = dashboardCalls()

  fireEvent.click(bell)
  await waitFor(() => expect(dashboardCalls()).toBe(initial + 1))
  fireEvent.click(bell)
  expect(dashboardCalls()).toBe(initial + 1)

  fireEvent.click(screen.getAllByRole('button', { name: 'Politika' })[0])
  fireEvent.click(await screen.findByRole('button', { name: /yeni kayıt/i }))
  fireEvent.change(await screen.findByLabelText(/doküman adı/i), { target: { value: 'Test Politikası' } })
  fireEvent.change(screen.getByLabelText(/^kod/i), { target: { value: 'POL-TEST' } })
  fireEvent.click(screen.getByRole('button', { name: 'Kaydet' }))
  await waitFor(() => expect(documents).toHaveLength(1))
  await waitFor(() => expect(dashboardCalls()).toBe(initial + 2))
})
