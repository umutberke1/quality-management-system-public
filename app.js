const iconPaths = {
  grid: '<rect x="3" y="3" width="7" height="7" rx="1"/><rect x="14" y="3" width="7" height="7" rx="1"/><rect x="3" y="14" width="7" height="7" rx="1"/><rect x="14" y="14" width="7" height="7" rx="1"/>',
  file: '<path d="M6 2h8l4 4v16H6z"/><path d="M14 2v5h5M9 12h6M9 16h6"/>',
  target: '<circle cx="12" cy="12" r="9"/><circle cx="12" cy="12" r="5"/><circle cx="12" cy="12" r="1"/>',
  shield: '<path d="M12 2l8 3v6c0 5-3.4 9-8 11-4.6-2-8-6-8-11V5z"/><path d="M9 12l2 2 4-5"/>',
  flow: '<rect x="3" y="3" width="6" height="5" rx="1"/><rect x="15" y="16" width="6" height="5" rx="1"/><path d="M9 5.5h3a4 4 0 014 4V16M15 18.5h-3a4 4 0 01-4-4V8"/>',
  calendar: '<rect x="3" y="5" width="18" height="16" rx="2"/><path d="M8 3v4M16 3v4M3 10h18M8 14h.01M12 14h.01M16 14h.01"/>',
  warning: '<path d="M12 3L2.8 20h18.4z"/><path d="M12 9v5M12 18h.01"/>',
  chart: '<path d="M4 20V10M10 20V4M16 20v-7M22 20H2"/>',
  refresh: '<path d="M20 7v5h-5M4 17v-5h5"/><path d="M6.1 8a7 7 0 0111.6-2.2L20 8M4 16l2.3 2.2A7 7 0 0018 16"/>',
  folder: '<path d="M3 6h7l2 2h9v12H3z"/>',
  report: '<path d="M5 3h14v18H5zM9 17v-4M12 17V9M15 17v-6"/>',
  bell: '<path d="M18 8a6 6 0 00-12 0c0 7-3 7-3 9h18c0-2-3-2-3-9M10 21h4"/>',
  settings: '<circle cx="12" cy="12" r="3"/><path d="M19.4 15a1.7 1.7 0 00.3 1.9l.1.1-2.8 2.8-.1-.1a1.7 1.7 0 00-1.9-.3 1.7 1.7 0 00-1 1.6v.2h-4V21a1.7 1.7 0 00-1-1.6 1.7 1.7 0 00-1.9.3l-.1.1L4.2 17l.1-.1a1.7 1.7 0 00.3-1.9A1.7 1.7 0 003 14H2.8v-4H3a1.7 1.7 0 001.6-1 1.7 1.7 0 00-.3-1.9L4.2 7 7 4.2l.1.1A1.7 1.7 0 009 4.6 1.7 1.7 0 0010 3V2.8h4V3a1.7 1.7 0 001 1.6 1.7 1.7 0 001.9-.3l.1-.1L19.8 7l-.1.1a1.7 1.7 0 00-.3 1.9 1.7 1.7 0 001.6 1h.2v4H21a1.7 1.7 0 00-1.6 1z"/>',
  more: '<circle cx="5" cy="12" r="1"/><circle cx="12" cy="12" r="1"/><circle cx="19" cy="12" r="1"/>',
  search: '<circle cx="11" cy="11" r="7"/><path d="M20 20l-4-4"/>',
  external: '<path d="M14 4h6v6M20 4l-9 9"/><path d="M19 13v7H4V5h7"/>',
  menu: '<path d="M4 7h16M4 12h16M4 17h16"/>',
  clock: '<circle cx="12" cy="12" r="9"/><path d="M12 7v5l3 2"/>',
  check: '<path d="M4 12l5 5L20 6"/>',
  up: '<path d="M4 15l5-5 4 4 7-8M15 6h5v5"/>',
  arrow: '<path d="M5 12h14M14 7l5 5-5 5"/>',
  info: '<circle cx="12" cy="12" r="9"/><path d="M12 11v6M12 7h.01"/>',
  book: '<path d="M4 4h11a3 3 0 013 3v13H7a3 3 0 00-3 1z"/><path d="M4 4v17M18 7h2v13h-2"/>',
  plus: '<path d="M12 5v14M5 12h14"/>',
  back: '<path d="M19 12H5M10 7l-5 5 5 5"/>'
};

document.querySelectorAll('[data-icon]').forEach((node) => {
  const name = node.dataset.icon;
  if (!iconPaths[name]) return;
  node.innerHTML = `<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">${iconPaths[name]}</svg>`;
});

const modules = {
  policy: { title: 'Politika', icon: 'file', description: 'Politika belgelerini tür, kod, birim ve gizlilik derecesiyle yönetin.', steps: ['Doküman türü ve ilgili birimi seçin.', 'Kalite belge kodu ile doküman adını girin.', 'Dosyayı ekleyip kaydı tamamlayın.'], records: [['POL-001','Kalite Politikası','Rektörlük · Revizyon 02','Yayında'],['POL-007','Eğitim-Öğretim Politikası','Eğitim Komisyonu · Revizyon 01','Taslak']] },
  strategy: { title: 'Stratejik Plan Yönetimi', icon: 'target', description: 'Misyon, vizyon, amaç, hedef ve performans göstergelerini yönetin.', steps: ['Misyon ve vizyonu sistem yöneticisiyle doğrulayın.', 'Stratejik amaç ve hedef kodlarını tanımlayın.', 'Performans göstergesi, sorumlu birim ve dönem değerlerini ekleyin.'], records: [['A1','Eğitim kalitesinin geliştirilmesi','4 hedef · 18 gösterge','Aktif'],['A2','Araştırma kapasitesinin artırılması','3 hedef · 12 gösterge','Aktif'],['A3','Toplumsal katkının güçlendirilmesi','3 hedef · 9 gösterge','İzlemede']] },
  control: { title: 'İç Kontrol Yönetimi', icon: 'shield', description: 'İç kontrol standartlarını, alt standartları ve uyum eylemlerini izleyin.', steps: ['İç kontrol unsurunu seçin.', 'Standart ve alt standart kodlarını tanımlayın.', 'Mevcut durum ile uyum eylemini kaydedin.'], records: [['KOS-1','Etik değerler ve dürüstlük','6 alt standart','Aktif'],['KOS-2','Misyon, organizasyon yapısı ve görevler','8 alt standart','Gözden geçiriliyor']] },
  process: { title: 'Süreç Yönetimi', icon: 'flow', description: 'Üst, ana ve alt süreçleri; kütük, iş akışı ve performans ilişkileriyle izleyin.', steps: ['Üst süreç ve bağlı ana süreci görüntüleyin.', 'Alt süreç künyesi ve iş akışını doğrulayın.', 'Performans ölçütünü ve revizyon geçmişini izleyin.'], records: [['S-01','Eğitim-Öğretim Üst Süreci','12 ana süreç · 34 alt süreç','Aktif'],['S-02','Araştırma-Geliştirme Üst Süreci','6 ana süreç · 17 alt süreç','Aktif']] },
  activity: { title: 'Faaliyet Planlarının Yönetimi', icon: 'calendar', description: 'Birim faaliyetlerini, sorumluları, riskleri, takvimi ve kanıtları yönetin.', steps: ['Birim, faaliyet, üst süreç ve stratejik hedefi seçin.', 'Sorumlu kişi, kaynak ve zaman aralığını tanımlayın.', 'Risk değerlendirmesini ekleyip onaya gönderin.', 'Gerçekleşme bilgisi ve kanıt dosyasını yükleyin.'], records: [['FP-041','Laboratuvar altyapısının iyileştirilmesi','Mühendislik Mimarlık Fakültesi','Onay bekliyor'],['FP-038','Öğrenci geri bildirim çalıştayı','Öğrenci İşleri','Onaylandı']] },
  risk: { title: 'Risk Yönetimi', icon: 'warning', description: 'Risk şeması, matrisi, kütüğü ve revizyon kayıtlarını birlikte yönetin.', steps: ['Risk türünü ve ilgili birimi seçin.', 'Tanım, neden, olası sonuç, sorumlu ve termin bilgilerini girin.', 'Olasılık ile etkiyi puanlayın.', 'Faaliyetleri izleyip risk durumunu revize edin.'], records: [['RSK-024','Bilgi sistemlerinde hizmet kesintisi','Etki 5 · Olasılık 3','Yüksek'],['RSK-019','Planlanan paydaş etkinliğinin yapılamaması','Etki 3 · Olasılık 2','Orta'],['RSK-011','Kanıt belgelerinin gecikmesi','Etki 3 · Olasılık 4','Yüksek']] },
  performance: { title: 'Performans Yönetimi', icon: 'chart', description: 'Stratejik plan, süreç ve faaliyet performansını hedeflerle karşılaştırın.', steps: ['İzleme türü, birim ve yılı seçin.', 'Hedef, gerçekleşme ve başarı oranlarını inceleyin.', 'Kanıtları doğrulayıp performans raporunu alın.'], records: [['PG1.1.1','Program değerlendirme oranı','Hedef %90 · Gerçekleşme %86','İzlemede'],['SP-118','Öğrenci hizmetleri yanıt süresi','Hedef 2 gün · Gerçekleşme 1,8 gün','Başarılı']] },
  improvement: { title: 'İyileştirme Faaliyetleri', icon: 'refresh', description: 'Tespitlerden doğan iyileştirme planlarını oluşturun ve onay akışını yönetin.', steps: ['Tespit türü ve kaynağını seçin.', 'İyileştirme, sorumlu ve tarihleri tanımlayın.', 'Taslağı kontrol edip onaya gönderin.'], records: [['İYF-012','Atölye güvenlik işaretlerinin yenilenmesi','İç değerlendirme bulgusu','Devam ediyor'],['İYF-009','Ders geri bildirim döngüsünün kısaltılması','Öğrenci anketi','Tamamlandı']] },
  documents: { title: 'Belge Yönetimi', icon: 'folder', description: 'Dokümantasyon, talepler, revizyonlar, kalite el kitabı ve hizmet envanteri.', steps: ['Birim ve kalite belge koduyla dokümanı arayın.', 'Yeni doküman veya revizyon talebi oluşturun.', 'Onay durumunu ve sürüm geçmişini izleyin.'], records: [['KİT.BFR.001','Birim Faaliyet Raporu','Revizyon 00 · 23.06.2025','Yayında'],['OGR.FRM.009','Öğrenci Kimlik Kartı Talep Formu','Revizyon 02','Yayında'],['DRT-033','Kalite El Kitabı revizyon talebi','Kalite Koordinatörlüğü','Taslak']] },
  reports: { title: 'Raporlar', icon: 'report', description: 'İç değerlendirme, YGG, KİDR ve birim raporlarını filtreleyin.', steps: ['Rapor veya değerlendirme türünü seçin.', 'Yıl ve birim filtrelerini uygulayın.', 'Belgeyi inceleyin ya da yeni rapor ekleyin.'], records: [['KİDR-2025','2025 Kurum İç Değerlendirme Raporu','Rektörlük · PDF','Onaylandı'],['YGG-2026','2026 Yönetimin Gözden Geçirmesi','Tüm birimler','Hazırlanıyor']] },
  announcements: { title: 'Duyurular', icon: 'bell', description: 'Önem derecesi, yayın dönemi, roller ve eklerle kurum içi duyuruları yönetin.', steps: ['Önem derecesi ile yayın başlangıç/bitiş tarihini seçin.', 'Duyuru içeriğini ve hedef rolleri belirleyin.', 'Varsa dosyayı ekleyip yayımlayın.'], records: [['DUY-026','Kasım ayı kanıt girişleri','Tüm birim kullanıcıları','Yayında'],['DUY-025','2026 YGG hazırlık takvimi','Kalite yöneticileri','Yayında']] },
  system: { title: 'Sistem Yönetimi', icon: 'settings', description: 'Birimler, yetkiler, tanımlar, dönemler ve kısıtlama zamanlarını yönetin.', steps: ['Yönetilecek tanım veya dönemi seçin.', 'Birim, kişi, rol ya da parametre bilgilerini düzenleyin.', 'Aktiflik ve tarih kısıtlarını doğrulayıp kaydedin.'], records: [['SYS-BRM','Birim tanımları','31 aktif birim','Güncel'],['SYS-ROL','Rol ve yetki tanımları','8 rol · 114 kullanıcı','Gözden geçiriliyor'],['SYS-DNM','İç değerlendirme dönemleri','2026 dönemi','Aktif']] }
};

const dashboardView = document.getElementById('dashboard-view');
const moduleView = document.getElementById('module-view');
const breadcrumb = document.getElementById('breadcrumb-current');
const sidebar = document.getElementById('sidebar');
const scrim = document.getElementById('sidebar-scrim');
const menuButton = document.getElementById('mobile-menu');
const toast = document.getElementById('toast');
let toastTimer;

function showToast(message) {
  toast.querySelector('p').textContent = message;
  toast.hidden = false;
  clearTimeout(toastTimer);
  toastTimer = setTimeout(() => { toast.hidden = true; }, 3200);
}

function closeSidebar() {
  sidebar.classList.remove('open');
  scrim.hidden = true;
  menuButton.setAttribute('aria-expanded', 'false');
}

function showDashboard() {
  dashboardView.hidden = false;
  moduleView.hidden = true;
  breadcrumb.textContent = 'Genel Bakış';
  document.querySelectorAll('.nav-item').forEach((item) => {
    const active = item.dataset.module === 'dashboard';
    item.classList.toggle('active', active);
    if (active) item.setAttribute('aria-current', 'page'); else item.removeAttribute('aria-current');
  });
  window.scrollTo({ top: 0, behavior: 'smooth' });
  closeSidebar();
}

function showModule(key) {
  if (key === 'dashboard') return showDashboard();
  const data = modules[key];
  if (!data) return;
  dashboardView.hidden = true;
  moduleView.hidden = false;
  breadcrumb.textContent = data.title;
  document.getElementById('module-view-title').textContent = data.title;
  document.getElementById('module-view-description').textContent = data.description;
  const heroIcon = document.getElementById('module-hero-icon');
  heroIcon.innerHTML = `<span data-icon="${data.icon}"><svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round">${iconPaths[data.icon]}</svg></span>`;
  document.getElementById('guide-steps').innerHTML = data.steps.map((step) => `<li>${step}</li>`).join('');
  document.getElementById('record-list').innerHTML = data.records.map((record) => `<article class="record-item"><span class="record-code">${record[0].slice(0,6)}</span><div><strong>${record[1]}</strong><small>${record[2]}</small></div><div class="record-meta"><span class="badge ${record[3].match(/Onay|Yüksek|eksik/i) ? 'warning' : record[3].match(/Aktif|Yayında|Başarılı|Onaylandı|Tamamlandı|Güncel/i) ? 'info' : 'neutral'}">${record[3]}</span><button class="row-action" aria-label="${record[1]} kaydını aç"><span data-icon="arrow"><svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round">${iconPaths.arrow}</svg></span></button></div></article>`).join('');
  document.querySelectorAll('.nav-item').forEach((item) => {
    const active = item.dataset.module === key;
    item.classList.toggle('active', active);
    if (active) item.setAttribute('aria-current', 'page'); else item.removeAttribute('aria-current');
  });
  document.querySelector('.module-view').dataset.currentModule = key;
  window.scrollTo({ top: 0, behavior: 'smooth' });
  closeSidebar();
}

document.querySelectorAll('[data-module]').forEach((item) => item.addEventListener('click', () => showModule(item.dataset.module)));
document.getElementById('back-dashboard').addEventListener('click', showDashboard);
menuButton.addEventListener('click', () => {
  const open = !sidebar.classList.contains('open');
  sidebar.classList.toggle('open', open);
  scrim.hidden = !open;
  menuButton.setAttribute('aria-expanded', String(open));
});
scrim.addEventListener('click', closeSidebar);

document.querySelectorAll('[data-task-filter]').forEach((button) => {
  button.addEventListener('click', () => {
    document.querySelectorAll('[data-task-filter]').forEach((item) => item.classList.remove('active'));
    button.classList.add('active');
    const filter = button.dataset.taskFilter;
    document.querySelectorAll('#task-rows tr').forEach((row) => { row.hidden = filter !== 'all' && !row.dataset.kind.includes(filter); });
  });
});

const searchInput = document.getElementById('global-search');
const searchShell = searchInput.closest('.global-search');
searchShell.addEventListener('click', () => {
  if (window.innerWidth <= 700) {
    searchShell.classList.add('open');
    searchInput.focus();
  }
});
searchInput.addEventListener('input', () => {
  const query = searchInput.value.toLocaleLowerCase('tr-TR').trim();
  let visible = 0;
  document.querySelectorAll('#task-rows tr').forEach((row) => {
    row.hidden = query && !row.textContent.toLocaleLowerCase('tr-TR').includes(query);
    if (!row.hidden) visible += 1;
  });
  document.getElementById('task-empty').hidden = visible > 0;
});
searchInput.addEventListener('blur', () => {
  if (!searchInput.value) setTimeout(() => searchShell.classList.remove('open'), 120);
});
document.addEventListener('keydown', (event) => {
  if ((event.ctrlKey || event.metaKey) && event.key.toLowerCase() === 'k') {
    event.preventDefault(); searchInput.focus();
  }
  if (event.key === 'Escape') { searchInput.value = ''; searchInput.dispatchEvent(new Event('input')); searchShell.classList.remove('open'); searchInput.blur(); closeSidebar(); }
});

document.getElementById('year-filter').addEventListener('change', (event) => {
  const year = Number(event.target.value);
  const modifier = year === 2026 ? 1 : year === 2025 ? .88 : .73;
  document.querySelectorAll('.status-strip strong[data-base]').forEach((node, index) => {
    const base = Number(node.dataset.base);
    const value = index === 3 ? Math.round(base * (year === 2026 ? 1 : year === 2025 ? .94 : .88)) : Math.round(base * modifier);
    node.textContent = index === 3 ? `%${value}` : value;
  });
  showToast(`${year} dönemi için örnek gösterge verileri güncellendi.`);
});
document.getElementById('unit-filter').addEventListener('change', (event) => showToast(`${event.target.value} görünümü seçildi.`));
document.querySelectorAll('[data-cycle]').forEach((item) => item.addEventListener('click', () => showToast(`${item.dataset.cycle} aşamasının örnek kayıtları açıldı.`)));
document.querySelectorAll('.row-action').forEach((item) => item.addEventListener('click', () => showToast('Kayıt detay görünümü frontend taslağına hazır.')));
document.getElementById('new-record').addEventListener('click', () => {
  const key = document.querySelector('.module-view').dataset.currentModule;
  showToast(`${modules[key]?.title || 'Modül'} için yeni kayıt formu sonraki aşamada bağlanacak.`);
});

document.getElementById('record-list').addEventListener('click', (event) => {
  if (event.target.closest('.row-action')) showToast('Kayıt detay görünümü frontend taslağına hazır.');
});
const notificationButton = document.querySelector('.notification-button');
const notificationPanel = document.getElementById('notification-panel');
function setNotificationPanel(open) {
  notificationPanel.hidden = !open;
  notificationButton.setAttribute('aria-expanded', String(open));
}
function updateUnreadCount() {
  const count = notificationPanel.querySelectorAll('.notification-item.unread').length;
  document.getElementById('notification-unread').textContent = count;
  notificationButton.querySelector('i').hidden = count === 0;
  notificationPanel.querySelector('.notification-mark').disabled = count === 0;
}
notificationButton.addEventListener('click', (event) => {
  event.stopPropagation();
  setNotificationPanel(notificationPanel.hidden);
});
notificationPanel.addEventListener('click', (event) => {
  const item = event.target.closest('.notification-item');
  if (item) { item.classList.remove('unread'); updateUnreadCount(); }
});
notificationPanel.querySelector('.notification-mark').addEventListener('click', () => {
  notificationPanel.querySelectorAll('.notification-item.unread').forEach((item) => item.classList.remove('unread'));
  updateUnreadCount();
});
notificationPanel.querySelector('.notification-footer').addEventListener('click', () => {
  setNotificationPanel(false);
  document.querySelector('.nav-item[data-module="announcements"]').click();
});
document.addEventListener('click', (event) => {
  if (!notificationPanel.hidden && !event.target.closest('.notification-wrap')) setNotificationPanel(false);
});
document.addEventListener('keydown', (event) => {
  if (event.key === 'Escape' && !notificationPanel.hidden) { setNotificationPanel(false); notificationButton.focus(); }
});
document.querySelector('.cycle-panel .icon-button').addEventListener('click', () => showToast('PUKÖ ayrıntı görünümü sonraki aşamada bağlanacak.'));
document.querySelector('.sidebar-foot .icon-button').addEventListener('click', () => showToast('Hesap seçenekleri frontend taslağına hazır.'));
document.querySelectorAll('.text-button').forEach((button) => button.addEventListener('click', () => showToast('Liste görünümü frontend taslağına hazır.')));

const moduleSearch = document.querySelector('.inline-search input');
moduleSearch.addEventListener('input', () => {
  const query = moduleSearch.value.toLocaleLowerCase('tr-TR').trim();
  document.querySelectorAll('.record-item').forEach((item) => item.hidden = query && !item.textContent.toLocaleLowerCase('tr-TR').includes(query));
});

const dateFormatter = new Intl.DateTimeFormat('tr-TR', { day: 'numeric', month: 'long', year: 'numeric', weekday: 'long' });
document.getElementById('today').textContent = dateFormatter.format(new Date());
