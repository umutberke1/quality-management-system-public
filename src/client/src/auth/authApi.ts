// Kimlik doğrulama API'si istemcisi. Oturum belirteci tarayıcıda tutulur ve her API isteğine eklenir.

export type AuthUser = {
  id: string
  username: string
  email: string
  fullName: string
  role: string
  roles: string[]
  permissions: string[]
  initials: string
}

type StoredSession = { token: string; expiresAtUtc: string; user: AuthUser }

type LoginResponse = {
  token: string
  expiresAtUtc: string
  user: { id: string; username: string; email: string; fullName: string; roles: string[]; permissions: string[] }
}

export class LoginError extends Error {}

/** Bir API isteği 401 döndüğünde yayınlanır; uygulama giriş ekranına döner. */
export const SESSION_EXPIRED_EVENT = 'bu-kys:oturum-sona-erdi'

const apiUrl = import.meta.env.VITE_API_URL ?? ''
const SESSION_KEY = 'bu-kys-oturum'
const LEGACY_SESSION_KEY = 'abu-kys-oturum'

export async function login(identifier: string, password: string, remember: boolean): Promise<AuthUser> {
  let response: Response
  try {
    response = await fetch(`${apiUrl}/api/v1/auth/login`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ identifier, password, remember }),
    })
  } catch {
    throw new LoginError('Sunucuya ulaşılamadı. Bağlantınızı kontrol edip yeniden deneyin.')
  }
  if (response.status === 401) throw new LoginError('E-posta, kullanıcı adı veya parola hatalı.')
  if (!response.ok) throw new LoginError('Giriş şu anda yapılamıyor. Lütfen daha sonra yeniden deneyin.')

  const data = (await response.json()) as LoginResponse
  const user = toAuthUser(data.user)
  saveSession({ token: data.token, expiresAtUtc: data.expiresAtUtc, user }, remember)
  return user
}

export async function logout() {
  const session = readSession()
  clearSession()
  if (!session) return
  try {
    await fetch(`${apiUrl}/api/v1/auth/logout`, { method: 'POST', headers: { Authorization: `Bearer ${session.token}` } })
  } catch {
    // Sunucuya ulaşılamasa da yerel oturum kapatılmıştır; belirteç süresi dolunca geçersiz olur.
  }
}

/** Süresi dolmamış oturumun kullanıcısını döndürür. */
export function loadSession(): AuthUser | null {
  return readSession()?.user ?? null
}

/** API isteği atar; oturum varsa belirteci ekler, 401 gelirse oturumu kapatır. */
export async function authFetch(path: string, init: RequestInit = {}): Promise<Response> {
  const session = readSession()
  const headers = new Headers(init.headers)
  if (session) headers.set('Authorization', `Bearer ${session.token}`)
  const response = await fetch(`${apiUrl}${path}`, { ...init, headers })
  if (response.status === 401 && session) {
    clearSession()
    window.dispatchEvent(new Event(SESSION_EXPIRED_EVENT))
  }
  return response
}

export function hasPermission(user: AuthUser, permission: string) {
  return user.permissions.includes(permission)
}

function toAuthUser(user: LoginResponse['user']): AuthUser {
  return {
    ...user,
    role: user.roles[0] ?? 'Kullanıcı',
    initials: initialsOf(user.fullName),
  }
}

function initialsOf(fullName: string) {
  const parts = fullName.trim().split(/\s+/).filter(Boolean)
  const letters = parts.length > 1 ? [parts[0][0], parts.at(-1)![0]] : [fullName.trim()[0] ?? '?']
  return letters.join('').toLocaleUpperCase('tr')
}

function readSession(): StoredSession | null {
  for (const storage of storages()) {
    try {
      const raw = storage.getItem(SESSION_KEY)
      if (!raw) continue
      const session = JSON.parse(raw) as StoredSession
      if (session.token && new Date(session.expiresAtUtc).getTime() > Date.now()) return session
      storage.removeItem(SESSION_KEY)
    } catch {
      // Bozuk veya erişilemeyen depo oturum yok sayılır.
    }
  }
  return null
}

function saveSession(session: StoredSession, remember: boolean) {
  clearSession()
  try {
    (remember ? window.localStorage : window.sessionStorage).setItem(SESSION_KEY, JSON.stringify(session))
  } catch {
    // Depolama kapalıysa oturum yalnız sayfa açıkken sürer.
  }
}

function clearSession() {
  for (const storage of storages()) {
    try {
      storage.removeItem(SESSION_KEY)
      storage.removeItem(LEGACY_SESSION_KEY)
    } catch { /* yok say */ }
  }
}

function storages(): Storage[] {
  const list: Storage[] = []
  try { if (window.sessionStorage) list.push(window.sessionStorage) } catch { /* yok say */ }
  try { if (window.localStorage) list.push(window.localStorage) } catch { /* yok say */ }
  return list
}
