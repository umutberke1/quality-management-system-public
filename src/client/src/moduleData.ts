import {
  CalendarRange,
  ChartNoAxesCombined,
  FileCheck2,
  FileText,
  FolderKanban,
  GitBranch,
  Megaphone,
  RefreshCw,
  Settings2,
  ShieldAlert,
  ShieldCheck,
  Target,
  UsersRound,
  type LucideIcon,
} from 'lucide-react'

export type ModuleKey =
  | 'policy'
  | 'strategy'
  | 'control'
  | 'process'
  | 'activity'
  | 'risk'
  | 'stakeholder'
  | 'performance'
  | 'improvement'
  | 'documents'
  | 'reports'
  | 'system'
  | 'announcements'

/**
 * Kılavuzdaki bir sekmenin içeriği:
 * - resource: /api/v1/resources/{resource} kayıtları (filters listeyi süzer, yeni kayıtta da varsayılan olur)
 * - report: /api/v1/reports/{report} tablosu
 * - riskMatrix: risk kütüğünden 5x5 matris
 * - myPermissions: oturumdaki kullanıcının izinleri
 */
export type TabView =
  | { kind: 'resource'; resource: string; filters?: Record<string, string> }
  | { kind: 'report'; report: string }
  | { kind: 'riskMatrix' }
  | { kind: 'myPermissions' }

export type ModuleTab = { title: string; view: TabView }

export type ModuleDefinition = {
  key: ModuleKey
  title: string
  shortTitle: string
  description: string
  icon: LucideIcon
  tabs: ModuleTab[]
  steps: string[]
}

/** Veritabanında tohumlanan doküman türleri (QualityModelConfiguration). */
export const DOCUMENT_TYPE_POLICY = '00000000-0000-0000-0001-000000000204'
export const DOCUMENT_TYPE_QUALITY_MANUAL = '00000000-0000-0000-0001-000000000208'

const resource = (title: string, key: string, filters?: Record<string, string>): ModuleTab =>
  ({ title, view: { kind: 'resource', resource: key, filters } })
const report = (title: string, name: string): ModuleTab => ({ title, view: { kind: 'report', report: name } })
const survey = (title: string, surveyType: string) => resource(title, 'survey_results', { surveyType })

export const modules: ModuleDefinition[] = [
  {
    key: 'policy', title: 'Politika', shortTitle: 'Politika', icon: FileText,
    description: 'Politika belgelerini tür, kalite belge kodu, birim ve gizlilik derecesiyle yönetin.',
    tabs: [resource('Dokümantasyon', 'quality_documents', { documentTypeId: DOCUMENT_TYPE_POLICY })],
    steps: ['Kalite belge kodu, birim ve gizlilik derecesini seçin.', 'Doküman adı ve kodunu girip kaydedin.', 'Kaydı açıp dosyayı ekleyin ve onaya gönderin; onaylanan politika yayına alınır.'],
  },
  {
    key: 'strategy', title: 'Stratejik Plan Yönetimi', shortTitle: 'Stratejik Plan', icon: Target,
    description: 'Misyon ve vizyondan performans göstergelerine uzanan stratejik plan hiyerarşisini yönetin.',
    tabs: [
      resource('Misyon-Vizyon', 'strategic_plans'), resource('Amaçlar', 'strategic_aims'),
      resource('Hedefler', 'strategic_goals'), resource('Performans Göstergeleri', 'strategic_indicators'),
    ],
    steps: ['Plan dönemini, misyon ve vizyonu tanımlayın.', 'Amaç ve hedef kodlarını planla aynı yapıda girin.', 'Göstergeyi, sorumlu birimleri ve sıklıkları kaydedin; yıl değerlerini gösterge kaydının içinden ekleyin.'],
  },
  {
    key: 'control', title: 'İç Kontrol Yönetimi', shortTitle: 'İç Kontrol', icon: ShieldCheck,
    description: 'İç kontrol standartlarını, alt standartları, uyum eylemlerini ve değerlendirme raporunu izleyin.',
    tabs: [
      resource('İç Kontrol Standartları', 'internal_control_standards'),
      resource('İç Kontrol Alt Standartları', 'internal_control_sub_standards'),
      resource('KİS Uyum Eylem Planı', 'internal_control_actions'),
      report('Değerlendirme Raporu Excel', 'internal-control'),
    ],
    steps: ['İç kontrol unsurunu seçip standardı tanımlayın.', 'Alt standart şartını ve mevcut durumu girin.', 'Eylemleri sorumlu birim ve tarihle planlayın; raporu Excel olarak indirin.'],
  },
  {
    key: 'process', title: 'Süreç Yönetimi', shortTitle: 'Süreç Yönetimi', icon: GitBranch,
    description: 'Üst, ana ve alt süreçleri; ilişkiler, iş akışları ve performans parametreleriyle birlikte yönetin.',
    tabs: [
      resource('Süreç İlişkiler Şeması', 'process_relations'),
      resource('Üst Süreç', 'processes', { level: 'top' }),
      resource('Ana Süreç', 'processes', { level: 'main' }),
      resource('Alt Süreç', 'processes', { level: 'sub' }),
      resource('Süreç Kütüğü', 'processes'),
      resource('Süreç Performans Tanımlama', 'performance_parameters'),
    ],
    steps: ['Süreç düzeyini ve bağlı olduğu üst süreci seçin.', 'Künye bilgilerini ve sorumlu birimi girin; iş akışlarını süreç kaydının içinden ekleyin.', 'Onaya gönderin; onaylı süreçte yapılan değişiklik revizyon olarak saklanır.'],
  },
  {
    key: 'activity', title: 'Faaliyet Planlarının Yönetimi', shortTitle: 'Faaliyet Planları', icon: CalendarRange,
    description: 'Birim faaliyetlerini stratejik hedef, süreç, kaynak, takvim ve risklerle planlayın.',
    tabs: [resource('Birim Faaliyet Planı', 'unit_activities')],
    steps: ['Birim, faaliyet planı, üst süreç ve stratejik hedefi seçin.', 'Faaliyeti, sorumluyu, kaynakları ve tarihleri girip onaya gönderin.', 'Kaydın içinden aylık gerçekleşmeyi, kanıtları ve faaliyet risklerini ekleyin.'],
  },
  {
    key: 'risk', title: 'Risk Yönetimi', shortTitle: 'Risk Yönetimi', icon: ShieldAlert,
    description: 'Risk şeması, matrisi, kütüğü ve izleme/revizyon kayıtlarını tek akışta yönetin.',
    tabs: [
      report('Risk Şeması', 'risk-status'),
      { title: 'Risk Matrisi', view: { kind: 'riskMatrix' } },
      resource('Risk Kütüğü', 'risks'),
      resource('Risk İzleme / Revizyon Tablosu', 'risk_revisions'),
    ],
    steps: ['Risk türünü ve ilgili süreç, faaliyet veya göstergeyi seçin.', 'Tanım, neden, olası sonuç, sorumlu ve tarihleri girip etki ve olasılığı puanlayın.', 'Yapılacak faaliyetleri ve dönemsel değerlendirmeleri risk kaydının içinden ekleyin.'],
  },
  {
    key: 'stakeholder', title: 'Paydaş İlişkilerinin Yönetimi', shortTitle: 'Paydaş İlişkileri', icon: UsersRound,
    description: 'Paydaşları önceliklendirin; birim ve yıla göre paydaş ilişkileri tablolarını yükleyin.',
    tabs: [resource('Paydaş Önceliklendirme Tablosu', 'stakeholders'), resource('Paydaş İlişkileri Tablosu', 'stakeholder_relation_tables')],
    steps: ['Birim ve yılı seçin.', 'Açıklamayı girip kaydedin.', 'Kaydı açıp paydaş ilişkileri tablosunu dosya olarak ekleyin.'],
  },
  {
    key: 'performance', title: 'Performans Yönetimi', shortTitle: 'Performans', icon: ChartNoAxesCombined,
    description: 'Stratejik plan, süreç ve faaliyet performansını hedeflerle karşılaştırarak izleyin.',
    tabs: [
      report('Stratejik Plan İzleme', 'strategic-plan'),
      resource('Birim Stratejik Plan Performans Durumu', 'strategic_indicator_values'),
      report('Süreç Performans İzleme', 'process-performance'),
      report('Birim Süreç Performans Raporu', 'unit-process-performance'),
      resource('Süreç Performans Veri Tanımlama', 'performance_parameter_values'),
      report('Birim Faaliyet Planı Raporu', 'activity-plans'),
      resource('İdari Performans Hedefleri', 'administrative_target_values'),
      report('İKS Uyum Eylem Planı Gerçekleşme', 'internal-control'),
      survey('Memnuniyet Anket Sonuçları', 'satisfaction'),
      survey('Öğrenci Memnuniyet Anket Sonuçları', 'student'),
      survey('Çalışan Memnuniyet Anket Sonuçları', 'employee'),
      survey('Paydaş Memnuniyet Anket Sonuçları', 'stakeholder'),
      survey('Tedarikçi Anket Sonuçları', 'supplier'),
      survey('Etkinlik Değerlendirme Sonuçları', 'event'),
      survey('Çalışan Performans Değerlendirme', 'employee_performance'),
      survey('Liderlik Performans Değerlendirme', 'leadership'),
      report('Anket Sonuçları Özeti', 'surveys'),
      resource('Genel Rapor Kontrol Listesi', 'report_checklist_items'),
      report('Genel Performans Raporu', 'checklist'),
    ],
    steps: ['İzleme ekranını, yılı ve gerekirse birimi seçin.', 'Hedef ve gerçekleşme değerlerini ilgili veri ekranından girin.', 'Raporları inceleyip Excel olarak indirin.'],
  },
  {
    key: 'improvement', title: 'İyileştirme Faaliyetlerinin Yönetimi', shortTitle: 'İyileştirme Planları', icon: RefreshCw,
    description: 'Tespitlerden doğan iyileştirme planlarını sorumlu, süre, kanıt ve onay adımlarıyla yönetin.',
    tabs: [resource('İyileştirme Planları', 'improvement_plans')],
    steps: ['Birim, yıl, iyileştirme alanı ve üst süreci seçin.', 'Gerekçeyi, yapılacak iyileştirmeyi, sorumluyu ve tarihleri girin.', 'Kanıtı ekleyip onaya gönderin; reddedilen plan düzeltilmek üzere taslağa döner.'],
  },
  {
    key: 'documents', title: 'Belge Yönetimi', shortTitle: 'Belge Yönetimi', icon: FolderKanban,
    description: 'Dokümantasyon, talepler, revizyonlar, kalite el kitabı ve hizmet standardı envanterini yönetin.',
    tabs: [
      resource('Dokümantasyon', 'quality_documents'),
      resource('Doküman Talebi', 'document_requests'),
      resource('Doküman Revizyonları', 'quality_document_versions'),
      resource('Kalite El Kitabı', 'quality_documents', { documentTypeId: DOCUMENT_TYPE_QUALITY_MANUAL }),
      resource('Hizmet Standardı Envanteri', 'service_standards'),
    ],
    steps: ['Doküman türü, kalite belge kodu, birim ve gizlilik derecesini seçin.', 'Doküman adı ve kodunu girip kaydedin; dosyayı kaydın içinden ekleyin.', 'Onaya gönderin; onaylanan doküman yayımlanır ve revizyon numarası artar.'],
  },
  {
    key: 'reports', title: 'Raporlar', shortTitle: 'Raporlar', icon: FileCheck2,
    description: 'İç değerlendirme, birim değerlendirmesi, YGG ve KİDR raporlarını yönetin.',
    tabs: [
      resource('Değerlendirme Raporları', 'evaluation_reports'),
      resource('İç Değerlendirme Komisyonu', 'evaluation_committee_members'),
      resource('Yönetimin Gözden Geçirmesi (YGG)', 'report_calls', { reportKind: 'ygg' }),
      resource('Kurum İç Değerlendirme (KİDR)', 'report_calls', { reportKind: 'kidr' }),
    ],
    steps: ['Belge türünü, dönemi ve birimi seçin.', 'Belge adını ve açıklamayı girip kaydedin; dosyayı kaydın içinden ekleyin.', 'Onaya gönderin ve onay durumunu izleyin.'],
  },
  {
    key: 'system', title: 'Sistem Yönetimi', shortTitle: 'Sistem Yönetimi', icon: Settings2,
    description: 'BKYS tanımlarını, dönemleri, yetkileri ve havuzları merkezi olarak yönetin.',
    tabs: [
      resource('Birim Ekle - Düzenle', 'units'),
      resource('Kullanıcılar', 'users'),
      resource('Personel Yetkilendirme Yönetimi', 'user_roles'),
      resource('Kısıtlama Zamanları', 'edit_restriction_windows'),
      resource('Kaynak', 'activity_resources'),
      resource('Unvan', 'titles'),
      resource('Ölçü Birimi', 'measurement_units'),
      resource('Tespit Türü', 'finding_types'),
      resource('YGG/KİDR Dönem', 'periods', { periodType: 'ygg_kidr' }),
      resource('İç Değerlendirme Dönem', 'periods', { periodType: 'internal_evaluation' }),
      resource('İç Kontrol Dönem', 'periods', { periodType: 'internal_control' }),
      resource('İç Değerlendirme Komisyonu Yetkilendirme', 'evaluation_committee_members'),
      resource('Kalite Belge Kodu', 'quality_document_codes'),
      resource('Doküman Türleri', 'document_types'),
      resource('Roller', 'roles'),
      resource('İzinler', 'permissions'),
      resource('İyileştirme Alanı', 'improvement_areas'),
      resource('Birim Faaliyet Planı Havuzu', 'activity_plan_definitions'),
      resource('Performans Parametresi Havuzu', 'performance_parameters'),
      resource('İdari Performans Hedefleri', 'administrative_targets'),
      resource('İdari Performans Hedefi Riskleri', 'risks', { riskType: 'administrative_target' }),
      resource('Değerlendirme Türleri', 'evaluation_types'),
      resource('İç Kontrol Unsurları', 'internal_control_components'),
      resource('Giriş Kayıtları', 'login_records'),
      { title: 'Uygulama İzinlerim', view: { kind: 'myPermissions' } },
    ],
    steps: ['Yönetilecek tanım, dönem veya yetki alanını seçin.', 'Kişi, birim, kod ve tarih bilgilerini girin.', 'Aktiflik durumunu doğrulayıp kaydı tamamlayın; pasif kayıtlar seçim listelerinde görünmez.'],
  },
  {
    key: 'announcements', title: 'Duyurular', shortTitle: 'Duyurular', icon: Megaphone,
    description: 'Duyuruları önem derecesi, yayın dönemi, hedef roller ve eklerle yayımlayın.',
    tabs: [resource('Tüm Duyurular', 'announcements')],
    steps: ['Önem derecesi ile yayın başlangıç ve bitiş tarihlerini seçin.', 'Başlık, içerik ve hedef rolleri girin.', 'Varsa dosyayı duyuru kaydının içinden ekleyin.'],
  },
]

/** Durum değerinin rozet sınıfı (styles.css: .status-badge.*). */
export function statusClass(value: string) {
  if (['approved', 'published', 'completed', 'mitigated'].includes(value)) return 'aktif'
  if (value === 'pending') return 'onay-bekliyor'
  if (['in_progress', 'planned', 'not_evaluated'].includes(value)) return 'izlemede'
  if (['rejected', 'not_mitigated'].includes(value)) return 'reddedildi'
  return 'taslak'
}

/** Bir kaynağın hangi modül ve sekmede açıldığı (genel bakıştaki bağlantılar için). */
export function locateResource(resourceKey: string): { module: ModuleKey; tab: number } | null {
  for (const module of modules) {
    const tab = module.tabs.findIndex((item) => item.view.kind === 'resource' && item.view.resource === resourceKey && !item.view.filters)
    if (tab >= 0) return { module: module.key, tab }
  }
  for (const module of modules) {
    const tab = module.tabs.findIndex((item) => item.view.kind === 'resource' && item.view.resource === resourceKey)
    if (tab >= 0) return { module: module.key, tab }
  }
  return null
}

export const todayLabel = new Intl.DateTimeFormat('tr-TR', { day: 'numeric', month: 'long', year: 'numeric', weekday: 'long' }).format(new Date())
