import { FormEvent, useState } from 'react'
import { Eye, EyeOff, LogIn } from 'lucide-react'
import { login, LoginError, type AuthUser } from './authApi'
import logo from '../assets/logo.png'

export function LoginPage({ onLogin, notice }: { onLogin: (user: AuthUser) => void; notice?: string | null }) {
  const [showPassword, setShowPassword] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const [pending, setPending] = useState(false)

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const data = new FormData(event.currentTarget)
    const identifier = String(data.get('identifier') ?? '')
    const password = String(data.get('password') ?? '')
    if (!identifier.trim() || !password) {
      setError('E-posta veya kullanıcı adı ile parolanızı girin.')
      return
    }
    setPending(true)
    setError(null)
    try {
      onLogin(await login(identifier, password, data.get('remember') === 'on'))
    } catch (caught) {
      setError(caught instanceof LoginError ? caught.message : 'Giriş yapılamadı. Lütfen yeniden deneyin.')
      setPending(false)
    }
  }

  return (
    <main className="login-screen" id="main">
      <section className="login-card" aria-labelledby="login-title">
        <div className="login-brand">
          <img src={logo} alt="Antalya Belek Üniversitesi" width={186} height={58} />
          <small>Kalite Yönetim Sistemi</small>
        </div>

        <div className="login-heading">
          <h1 id="login-title">Oturum açın</h1>
          <p>Kurumsal e-posta adresiniz veya kullanıcı adınızla devam edin.</p>
        </div>

        {notice && !error && <p className="form-error login-error" role="status">{notice}</p>}

        <form className="login-form" onSubmit={handleSubmit} noValidate aria-busy={pending}>
          <label>
            <span>E-posta veya kullanıcı adı</span>
            <input name="identifier" autoComplete="username" autoCapitalize="none" spellCheck={false} placeholder="ad.soyad@belek.edu.tr" aria-invalid={error ? true : undefined} autoFocus />
          </label>
          <label>
            <span>Parola</span>
            <span className="password-field">
              <input name="password" type={showPassword ? 'text' : 'password'} autoComplete="current-password" aria-invalid={error ? true : undefined} />
              <button type="button" onClick={() => setShowPassword((value) => !value)} aria-label={showPassword ? 'Parolayı gizle' : 'Parolayı göster'} aria-pressed={showPassword}>
                {showPassword ? <EyeOff size={18} /> : <Eye size={18} />}
              </button>
            </span>
          </label>
          <label className="remember-row">
            <input type="checkbox" name="remember" />
            <span>Beni hatırla</span>
          </label>
          {error && <p className="form-error login-error" role="alert">{error}</p>}
          <button className="primary-button login-submit" type="submit" disabled={pending}>
            <LogIn size={18} />{pending ? 'Giriş yapılıyor…' : 'Giriş yap'}
          </button>
        </form>
      </section>
    </main>
  )
}
