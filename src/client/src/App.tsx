import { useCallback, useEffect, useMemo, useRef, useState } from 'react'
import {
  Bell,
  BookOpen,
  Check,
  CheckCircle2,
  ChevronRight,
  ExternalLink,
  FileText,
  LayoutDashboard,
  LogOut,
  Menu,
  Search,
  ShieldAlert,
} from 'lucide-react'
import logoDark from './assets/logo-dark.png'
import { loadSession, logout, SESSION_EXPIRED_EVENT, type AuthUser } from './auth/authApi'
import { LoginPage } from './auth/LoginPage'
import { insightsApi, resourceApi, type Dashboard as DashboardData, type Option } from './data/resourceApi'
import { locateResource, modules, statusClass, todayLabel, type ModuleDefinition, type ModuleKey } from './moduleData'
import { MyPermissions, ReportView, RiskMatrix } from './modules/InsightViews'
import { ResourceView } from './modules/ResourceView'

type Route = { view: 'dashboard' } | { view: ModuleKey; tab: number; recordId?: string }

const currentYear = new Date().getFullYear()
const MANUAL_URL = '/assets/bkys-15-kullanim-kilavuzu.pdf'
const STATUS_LABELS: Record<string, string> = { pending: 'Onay bekliyor', draft: 'Taslak', rejected: 'Reddedildi' }
const IMPORTANCE: Record<string, string> = { low: 'Az önemli', important: 'Önemli', very_important: 'Çok önemli' }

export function App() {
  const [user, setUser] = useState<AuthUser | null>(() => loadSession())
  const [notice, setNotice] = useState<string | null>(null)

  useEffect(() => {
    const onExpired = () => {
      setUser(null)
      setNotice('Oturumunuzun süresi doldu. Lütfen yeniden giriş yapın.')
    }
    window.addEventListener(SESSION_EXPIRED_EVENT, onExpired)
    return () => window.removeEventListener(SESSION_EXPIRED_EVENT, onExpired)
  }, [])

  if (!user) return <LoginPage notice={notice} onLogin={(signedIn) => { setNotice(null); setUser(signedIn) }} />

  return <Workspace user={user} onLogout={() => { void logout(); setUser(null) }} />
}

function Workspace({ user, onLogout }: { user: AuthUser; onLogout: () => void }) {
  const [route, setRoute] = useState<Route>({ view: 'dashboard' })
  const [menuOpen, setMenuOpen] = useState(false)
  const [notificationsOpen, setNotificationsOpen] = useState(false)
  const [globalQuery, setGlobalQuery] = useState('')
  const [mobileSearchOpen, setMobileSearchOpen] = useState(false)
  const [toast, setToast] = useState('')
  const [year, setYear] = useState(currentYear)
  const [unitId, setUnitId] = useState('')
  const [dashboard, setDashboard] = useState<DashboardData | null>(null)
  const [dashboardError, setDashboardError] = useState<string | null>(null)
  const [dashboardVersion, setDashboardVersion] = useState(0)
  const searchRef = useRef<HTMLInputElement>(null)

  useEffect(() => {
    let live = true
    insightsApi.dashboard(year, unitId || undefined)
      .then((data) => { if (live) { setDashboard(data); setDashboardError(null) } })
      .catch((reason: Error) => live && setDashboardError(reason.message))
    return () => { live = false }
  }, [year, unitId, dashboardVersion])
  useEffect(() => {
    const onKeyDown = (event: KeyboardEvent) => {
      if ((event.ctrlKey || event.metaKey) && event.key.toLocaleLowerCase('tr-TR') === 'k') {
        event.preventDefault()
        searchRef.current?.focus()
      }
      if (event.key === 'Escape') {
        setMenuOpen(false)
        setNotificationsOpen(false)
        setMobileSearchOpen(false)
      }
    }
    document.addEventListener('keydown', onKeyDown)
    return () => document.removeEventListener('keydown', onKeyDown)
  }, [])
  useEffect(() => {
    if (!toast) return
    const timer = window.setTimeout(() => setToast(''), 3600)
    return () => window.clearTimeout(timer)
  }, [toast])

  const navigate = useCallback((next: Route) => {
    setRoute(next)
    setMenuOpen(false)
    setMobileSearchOpen(false)
    setGlobalQuery('')
    if (next.view === 'dashboard') setDashboardVersion((value) => value + 1)
    window.scrollTo({ top: 0, behavior: 'smooth' })
  }, [])
  const openRecord = (resourceKey: string, recordId: string) => {
    const target = locateResource(resourceKey)
    if (target) navigate({ view: target.module, tab: target.tab, recordId })
  }
  const activeModule = route.view === 'dashboard' ? undefined : modules.find((module) => module.key === route.view)
  const searchResults = useMemo(() => {
    const query = globalQuery.toLocaleLowerCase('tr-TR').trim()
    if (query.length < 2) return []
    return modules.flatMap((module) => [
      ...(module.title.toLocaleLowerCase('tr-TR').includes(query) ? [{ id: module.key, title: module.title, detail: 'Modül', route: { view: module.key, tab: 0 } as Route }] : []),
      ...module.tabs.map((tab, index) => ({ tab, index }))
        .filter(({ tab }) => tab.title.toLocaleLowerCase('tr-TR').includes(query))
        .map(({ tab, index }) => ({ id: `${module.key}-${index}`, title: tab.title, detail: module.shortTitle, route: { view: module.key, tab: index } as Route })),
    ]).slice(0, 8)
  }, [globalQuery])
  const unread = dashboard?.announcements.filter((item) => !item.isRead) ?? []
  // Kayıt değişince veya duyuru paneli açılınca bir kez yenilenir; düzenli yoklama (polling) yapılmaz.
  const refreshDashboard = useCallback(() => setDashboardVersion((value) => value + 1), [])
  const toggleNotifications = () => {
    if (!notificationsOpen) refreshDashboard()
    setNotificationsOpen(!notificationsOpen)
  }
  const markRead = async (ids: string[]) => {
    await Promise.all(ids.map((id) => insightsApi.markRead(id).catch(() => undefined)))
    setDashboardVersion((value) => value + 1)
  }

  return <div className="app-shell">
    <a className="skip-link" href="#main">Ana içeriğe geç</a>
    <Sidebar route={route} open={menuOpen} onNavigate={navigate} user={user} riskCount={dashboard?.risksUnderWatch ?? 0} />
    {menuOpen && <button className="scrim" aria-label="Menüyü kapat" onClick={() => setMenuOpen(false)} />}
    <main id="main">
      <header className="topbar">
        <div className="topbar-leading">
          <button className="icon-button mobile-menu" aria-label="Menüyü aç" aria-expanded={menuOpen} onClick={() => setMenuOpen(true)}><Menu /></button>
          <div className="breadcrumbs"><span>Kalite Yönetimi</span><ChevronRight /><strong>{activeModule?.shortTitle ?? 'Genel Bakış'}</strong></div>
        </div>
        <div className="topbar-actions">
          <div className={`global-search ${mobileSearchOpen ? 'open' : ''}`}>
            <button className="mobile-search-toggle" aria-label={mobileSearchOpen ? 'Aramayı kapat' : 'Aramayı aç'} aria-expanded={mobileSearchOpen} onClick={() => { setMobileSearchOpen((open) => !open); window.setTimeout(() => searchRef.current?.focus(), 0) }}><Search /></button>
            <Search className="desktop-search-icon" />
            <input ref={searchRef} type="search" value={globalQuery} onChange={(event) => setGlobalQuery(event.target.value)} aria-label="Ekran ara" placeholder="Modül veya ekran ara" />
            <kbd>Ctrl K</kbd>
            {globalQuery.length >= 2 && <div className="search-results" role="listbox" aria-label="Arama sonuçları">{searchResults.length ? searchResults.map((result) => <button key={result.id} onClick={() => navigate(result.route)}><span><strong>{result.title}</strong><small>{result.detail}</small></span><ChevronRight /></button>) : <p>Aramanızla eşleşen ekran bulunamadı.</p>}</div>}
          </div>
          <div className="notification-wrap">
            <button className="icon-button notification-button" aria-label={`${unread.length} okunmamış duyuru`} aria-expanded={notificationsOpen} onClick={toggleNotifications}><Bell />{unread.length > 0 && <span>{unread.length}</span>}</button>
            {notificationsOpen && <div className="notification-panel" role="dialog" aria-label="Duyurular">
              <div className="notification-head"><div><h2>Duyurular</h2><p>{unread.length} okunmamış duyuru</p></div>{unread.length > 0 && <button onClick={() => void markRead(unread.map((item) => item.id))}>Tümünü okundu yap</button>}</div>
              {dashboard?.announcements.length ? dashboard.announcements.map((item) => <button className={item.isRead ? '' : 'unread'} key={item.id} onClick={() => void markRead([item.id])}><span><strong>{item.title}</strong><small>{item.content}</small><time>{IMPORTANCE[item.importance] ?? item.importance} · {new Date(item.publishFrom).toLocaleDateString('tr-TR')}</time></span></button>)
                : <p className="muted notification-empty">Yayında duyuru yok.</p>}
            </div>}
          </div>
          <div className="profile-chip"><span aria-hidden="true">{user.initials}</span><div><strong>{user.fullName}</strong><small>{user.role}</small></div></div>
          <button className="icon-button" onClick={onLogout} aria-label="Oturumu kapat" title="Oturumu kapat"><LogOut /></button>
        </div>
      </header>
      <div className="page-content">
        {route.view === 'dashboard' && <Dashboard data={dashboard} error={dashboardError} year={year} unitId={unitId} onYear={setYear} onUnit={setUnitId}
          onRetry={() => setDashboardVersion((value) => value + 1)} onNavigate={navigate} onOpenRecord={openRecord} />}
        {activeModule && route.view !== 'dashboard' && <ModulePage key={`${activeModule.key}-${route.tab}-${route.recordId ?? ''}`} module={activeModule} initialTab={route.tab} recordId={route.recordId} user={user} onToast={setToast} onDataChanged={refreshDashboard} />}
      </div>
    </main>
    {toast && <div className="toast-message" role="status"><Check />{toast}</div>}
  </div>
}

function Sidebar({ route, open, onNavigate, user, riskCount }: { route: Route; open: boolean; onNavigate: (route: Route) => void; user: AuthUser; riskCount: number }) {
  return <aside className={`sidebar ${open ? 'open' : ''}`} aria-label="Ana menü">
    <button className="brand-lockup" onClick={() => onNavigate({ view: 'dashboard' })} aria-label="BKYS genel bakış"><img src={logoDark} alt="Antalya Belek Üniversitesi" width={186} height={58} /></button>
    <div className="system-name"><span>BKYS 1.5</span><p>Bütünleşik Kalite Yönetim Sistemi</p></div>
    <nav>
      <button className={route.view === 'dashboard' ? 'active' : ''} onClick={() => onNavigate({ view: 'dashboard' })}><LayoutDashboard />Genel Bakış</button>
      <p>Kalite yönetimi</p>
      {modules.filter((module) => module.key !== 'system').map((module) => { const Icon = module.icon; return <button key={module.key} className={route.view === module.key ? 'active' : ''} onClick={() => onNavigate({ view: module.key, tab: 0 })}><Icon />{module.shortTitle}{module.key === 'risk' && riskCount > 0 && <span className="nav-count" aria-label={`${riskCount} izlemedeki risk`}>{riskCount}</span>}</button> })}
      <p>Sistem</p>
      {modules.filter((module) => module.key === 'system').map((module) => { const Icon = module.icon; return <button key={module.key} className={route.view === module.key ? 'active' : ''} onClick={() => onNavigate({ view: module.key, tab: 0 })}><Icon />{module.shortTitle}</button> })}
    </nav>
    <div className="sidebar-footer"><div className="avatar">{user.initials}</div><span><strong>{user.fullName}</strong><small>{user.role}</small></span></div>
  </aside>
}

const percent = (value: number | null | undefined) => value === null || value === undefined ? '—' : `%${Math.round(value)}`

function Dashboard({ data, error, year, unitId, onYear, onUnit, onRetry, onNavigate, onOpenRecord }: {
  data: DashboardData | null; error: string | null; year: number; unitId: string
  onYear: (year: number) => void; onUnit: (unitId: string) => void; onRetry: () => void
  onNavigate: (route: Route) => void; onOpenRecord: (resourceKey: string, recordId: string) => void
}) {
  const [units, setUnits] = useState<Option[]>([])
  const [taskFilter, setTaskFilter] = useState<'all' | 'pending' | 'draft'>('all')
  useEffect(() => { resourceApi.options('units').then(setUnits).catch(() => setUnits([])) }, [])
  const tasks = (data?.tasks ?? []).filter((task) => taskFilter === 'all' || task.status === taskFilter || (taskFilter === 'draft' && task.status === 'rejected'))
  const pdca = data?.pdca
  const pdcaSteps: Array<[string, number | null | undefined, ModuleKey]> = [['Planla', pdca?.plan, 'activity'], ['Uygula', pdca?.do, 'activity'], ['Kontrol Et', pdca?.check, 'performance'], ['Önlem Al', pdca?.act, 'improvement']]
  const resourceTitle = (key: string) => { const target = locateResource(key); return target ? modules.find((module) => module.key === target.module)?.tabs[target.tab].title : key }

  return <>
    <section className="welcome"><div><h1>Kalite süreçlerinde ortak görünüm</h1><p className="lead">Stratejik hedeflerden kanıt belgelerine kadar kurum genelindeki ilerlemeyi tek yerde izleyin.</p><div className="welcome-meta"><span>{todayLabel}</span></div></div>
      <div className="welcome-filters"><label className="select-control"><span>Birim</span><select value={unitId} onChange={(event) => onUnit(event.target.value)}><option value="">Tüm birimler</option>{units.map((unit) => <option key={unit.id} value={unit.id}>{unit.label}</option>)}</select></label>
        <label className="select-control compact"><span>Dönem</span><select value={year} onChange={(event) => onYear(Number(event.target.value))}>{[currentYear + 1, currentYear, currentYear - 1, currentYear - 2, currentYear - 3].map((item) => <option key={item}>{item}</option>)}</select></label></div></section>
    {error && <div className="placeholder-banner" role="alert"><span><strong>Özet alınamadı.</strong> {error}</span><button onClick={onRetry}>Yeniden dene</button></div>}
    <section className="status-strip" aria-label="Dönem özeti">
      <article><span className="status-icon red"><Bell /></span><div><strong>{data?.pendingApprovals ?? '—'}</strong><p>Onay bekleyen işlem</p></div><small>Tüm modüller</small></article>
      <article><span className="status-icon amber"><ShieldAlert /></span><div><strong>{data?.risksUnderWatch ?? '—'}</strong><p>İzlemedeki risk</p></div><small>Risk kütüğü</small></article>
      <article><span className="status-icon blue"><FileText /></span><div><strong>{data?.activitiesAwaitingEvidence ?? '—'}</strong><p>Kanıt bekleyen faaliyet</p></div><small>{year} dönemi</small></article>
      <article><span className="status-icon green"><CheckCircle2 /></span><div><strong>{data?.publishedOrActive ?? '—'}</strong><p>Yayımlanan / onaylı</p></div><small>{unitId ? 'Seçili birim' : 'Kurum geneli'}</small></article>
    </section>
    <div className="content-grid"><div className="main-column">
      <section className="panel performance-panel"><div className="panel-heading"><div><h2>Kurumsal performans görünümü</h2><p>{year} stratejik plan hedefleri ve gerçekleşme verileri</p></div><div className="legend"><span><i></i>Gerçekleşme oranı</span></div></div>
        {data && data.strategic.indicatorsWithData === 0 ? <div className="empty-state"><FileText /><h3>{year} için gösterge verisi yok</h3><p>Performans göstergelerinin yıl değerleri girildiğinde başarı oranı burada hesaplanır.</p><button className="secondary-button" onClick={() => onNavigate({ view: 'performance', tab: 1 })}>Gösterge değerlerini gir</button></div>
          : <div className="performance-body"><div className="gauge-wrap"><div className="gauge" style={{ '--value': Math.min(100, Math.round(data?.strategic.overallRate ?? 0)) } as React.CSSProperties}><div><strong>{percent(data?.strategic.overallRate)}</strong><span>Genel başarı</span></div></div><p>{data ? `${data.strategic.indicatorsWithData} göstergenin ${data.strategic.indicatorsOnTarget}'i hedefte` : 'Hesaplanıyor…'}</p></div>
            <div className="progress-list">{(data?.strategic.byAim ?? []).map((row) => <div key={row.code}><span><b>{row.code} {row.name}</b><em>{percent(row.rate)}</em></span><div className="track"><i style={{ '--w': `${Math.min(100, row.rate ?? 0)}%` } as React.CSSProperties}></i></div></div>)}</div></div>}
      </section>
      <section className="panel tasks-panel"><div className="panel-heading"><div><h2>Öncelikli işler</h2><p>Onay bekleyen, taslakta kalan ve reddedilen kayıtlar</p></div>
        <div className="segmented" aria-label="İş filtreleri"><button className={taskFilter === 'all' ? 'active' : ''} onClick={() => setTaskFilter('all')}>Tümü <span>{data?.tasks.length ?? 0}</span></button><button className={taskFilter === 'pending' ? 'active' : ''} onClick={() => setTaskFilter('pending')}>Onay</button><button className={taskFilter === 'draft' ? 'active' : ''} onClick={() => setTaskFilter('draft')}>Taslak / ret</button></div></div>
        <div className="record-list compact">{tasks.length ? tasks.map((task) => <button className="record-row" key={`${task.resourceKey}-${task.recordId}`} onClick={() => onOpenRecord(task.resourceKey, task.recordId)}><span className="record-code">{resourceTitle(task.resourceKey)}</span><span><strong>{task.title}</strong><small>{task.unitName ?? 'Kurum geneli'}</small></span><span className={`status-badge ${statusClass(task.status)}`}>{STATUS_LABELS[task.status] ?? task.status}</span><ChevronRight /></button>)
          : <div className="empty-state"><CheckCircle2 /><h3>Bekleyen iş bulunmuyor</h3><p>Bu filtrede işlem gerektiren bir kayıt yok.</p></div>}</div>
      </section>
      <section className="module-directory"><div className="section-heading"><div><h2>Kılavuzdaki modüller</h2><p>BKYS 1.5 bilgi mimarisine göre doğrudan erişim</p></div><small>{modules.length} modül</small></div>
        <div className="module-list">{modules.slice(0, 8).map((module) => { const Icon = module.icon; return <button key={module.key} onClick={() => onNavigate({ view: module.key, tab: 0 })}><span><Icon /></span><span><strong>{module.shortTitle}</strong><small>{module.description}</small></span><ChevronRight /></button> })}</div></section>
    </div>
    <aside className="side-column">
      <section className="cycle-panel"><div className="panel-heading"><div><h2>PUKÖ döngüsü</h2><p>{year} kalite dönemi</p></div></div>
        <div className="cycle-visual"><div className="cycle-center"><strong>{percent(pdca?.overall)}</strong><span>Dönem ilerlemesi</span></div>{pdcaSteps.map(([label, value, target]) => <button key={label} style={{ '--p': Math.round(value ?? 0) } as React.CSSProperties} onClick={() => onNavigate({ view: target, tab: 0 })}><b>{label}</b><small>{percent(value)}</small></button>)}</div>
        <p className="cycle-note">Planla: onaylı faaliyet oranı · Uygula: gerçekleşen ay oranı · Kontrol Et: girilen performans verisi oranı · Önlem Al: tamamlanan iyileştirme oranı.</p></section>
      <section className="activity-feed"><div className="panel-heading"><div><h2>Son hareketler</h2><p>Kayıtlarda yapılan son işlemler</p></div></div>
        {data?.recent.length ? <ol>{data.recent.map((item, index) => <li key={`${item.recordId}-${index}`}><span className="feed-icon blue"><FileText /></span><div><p><button className="cell-link" onClick={() => onOpenRecord(item.resourceKey, item.recordId)}>{item.summary}</button></p><small>{item.userName ?? 'Sistem'}{item.unitName ? ` · ${item.unitName}` : ''} · {new Date(item.at).toLocaleString('tr-TR', { dateStyle: 'short', timeStyle: 'short' })}</small></div></li>)}</ol>
          : <p className="muted">Henüz işlem yapılmadı.</p>}</section>
      <section className="guide-note"><BookOpen /><div><strong>BKYS kullanım kılavuzu</strong><p>Modül adımları, rol açıklamaları ve örnek ekranlar.</p><a href={MANUAL_URL} target="_blank" rel="noreferrer">Kılavuzu aç <ExternalLink /></a></div></section>
    </aside></div>
  </>
}

function ModulePage({ module, initialTab, recordId, user, onToast, onDataChanged }: { module: ModuleDefinition; initialTab: number; recordId?: string; user: AuthUser; onToast: (message: string) => void; onDataChanged: () => void }) {
  const [tabIndex, setTabIndex] = useState(Math.min(initialTab, module.tabs.length - 1))
  const tab = module.tabs[tabIndex]
  const Icon = module.icon
  const view = tab.view

  return <>
    <section className="module-header"><div className="module-title"><span><Icon /></span><div><h1>{module.title}</h1><p>{module.description}</p></div></div><div className="module-actions"><a className="secondary-button" href={MANUAL_URL} target="_blank" rel="noreferrer"><BookOpen />Kılavuz <ExternalLink /></a></div></section>
    {module.tabs.length > 1 && <div className="module-tabs" role="tablist" aria-label={`${module.title} alt bölümleri`}>{module.tabs.map((item, index) => <button role="tab" aria-selected={tabIndex === index} className={tabIndex === index ? 'active' : ''} key={item.title} onClick={() => setTabIndex(index)}>{item.title}</button>)}</div>}
    <div className="module-layout">
      <div>
        {view.kind === 'resource' && <ResourceView key={`${view.resource}-${tabIndex}`} resource={view.resource} filters={view.filters} user={user} onToast={onToast} onDataChanged={onDataChanged} openRecordId={tabIndex === initialTab ? recordId : undefined} />}
        {view.kind === 'report' && <ReportView key={view.report} report={view.report} onToast={onToast} />}
        {view.kind === 'riskMatrix' && <RiskMatrix />}
        {view.kind === 'myPermissions' && <MyPermissions user={user} />}
      </div>
      <aside className="guide-panel"><div><BookOpen /><span><strong>Kılavuz akışı</strong><small>{tab.title}</small></span></div><ol>{module.steps.map((step) => <li key={step}>{step}</li>)}</ol></aside>
    </div>
  </>
}
