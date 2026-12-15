// Modülleri denemek için sahte test verisi yükler. Kayıtlar API üzerinden eklenir; doğrulama, yetki ve onay akışı gerçek kullanımdaki gibi çalışır.
// Kullanım (PowerShell):
//   $env:KYS_TEST_PASSWORD = '<yerel yönetici parolası>'
//   node ops/test-data/seed-test-data.mjs [http://localhost:8090]
// Tüm veriler uydurmadır (KVKK). Yerel olmayan bir adrese yalnız --allow-remote ile yüklenir.
const args = process.argv.slice(2)
const base = (args.find((arg) => !arg.startsWith('--')) ?? 'http://localhost:8090').replace(/\/$/, '')
const username = process.env.KYS_TEST_USERNAME ?? 'kalite.admin'
const password = process.env.KYS_TEST_PASSWORD
const force = args.includes('--force')

if (!password) fail('KYS_TEST_PASSWORD ortam değişkeni tanımlı değil.')
if (!['localhost', '127.0.0.1', '[::1]'].includes(new URL(base).hostname) && !args.includes('--allow-remote')) {
  fail(`${base} yerel bir adres değil. Bilerek yüklemek için --allow-remote ekleyin.`)
}

process.on('uncaughtException', (error) => {
  console.error(`HATA: ${error.message}\nVeri yarım kalmış olabilir; yeniden yüklemek için --force kullanın.`)
  process.exit(1)
})

function fail(message) {
  console.error(`HATA: ${message}`)
  process.exit(1)
}

let token = null
async function call(method, path, body) {
  const response = await fetch(base + path, {
    method,
    headers: { 'Content-Type': 'application/json', ...(token ? { Authorization: `Bearer ${token}` } : {}) },
    body: body === undefined ? undefined : JSON.stringify(body),
  })
  const text = await response.text()
  const data = text ? JSON.parse(text) : null
  if (!response.ok) throw new Error(`${method} ${path} → ${response.status} ${data?.detail ?? data?.title ?? text.slice(0, 200)}`)
  return data
}

const counts = {}
async function create(key, body) {
  const record = await call('POST', `/api/v1/resources/${key}`, body)
  counts[key] = (counts[key] ?? 0) + 1
  return record
}
const options = (key) => call('GET', `/api/v1/resources/${key}/options`)
const transition = (key, id, action, note = null) => call('POST', `/api/v1/resources/${key}/${id}/${action}`, { note })
/** Onay akışını kayda göre farklı bir noktada bırakır: taslak, onay bekliyor, onaylandı veya reddedildi. */
async function flow(key, id, step) {
  if (step === 'draft') return
  await transition(key, id, 'submit')
  if (step === 'approved') await transition(key, id, 'approve')
  if (step === 'rejected') await transition(key, id, 'reject', 'Test verisi: gerekçe eksik, yeniden düzenlenmeli.')
}
/** Ada göre var olanı kullanır, yoksa oluşturur (seçenek listeleri ilk kurulumda dolu gelebilir). */
async function ensure(key, names, build) {
  const existing = await options(key)
  const result = []
  for (const name of names) {
    const found = existing.find((option) => option.label.includes(name))
    result.push(found ? found.id : (await create(key, build(name))).id)
  }
  return result
}

const year = new Date().getFullYear()
const day = (month, dayOfMonth, y = year) => `${y}-${String(month).padStart(2, '0')}-${String(dayOfMonth).padStart(2, '0')}`
const pick = (list, index) => list[index % list.length]

const login = await call('POST', '/api/v1/auth/login', { identifier: username, password, remember: false })
token = login.token

const marker = 'Test Stratejik Planı'
const existingPlans = await call('GET', `/api/v1/resources/strategic_plans?search=${encodeURIComponent(marker)}&pageSize=1`)
if (existingPlans.total > 0 && !force) {
  console.log('Test verisi zaten yüklü. Yine de eklemek için --force kullanın.')
  process.exit(0)
}
const run = force ? `-${Date.now().toString(36).slice(-4).toUpperCase()}` : ''

// ── Birimler ve sistem tanımları ─────────────────────────────────────────────
const unitNames = [
  ['TEST-MÜH', 'Mühendislik Fakültesi (Test)', 'academic'],
  ['TEST-SAĞ', 'Sağlık Bilimleri Fakültesi (Test)', 'academic'],
  ['TEST-BİDB', 'Bilgi İşlem Daire Başkanlığı (Test)', 'administrative'],
  ['TEST-PDB', 'Personel Daire Başkanlığı (Test)', 'administrative'],
]
const units = []
for (const [code, name, category] of unitNames) units.push((await create('units', { code: code + run, name: name + run, category, isActive: true })).id)

const titles = await ensure('titles', ['Prof. Dr.', 'Doç. Dr.', 'Dr. Öğr. Üyesi', 'Öğr. Gör.', 'Uzman'], (name) => ({ name, isActive: true }))
const measures = await ensure('measurement_units', ['Yüzde', 'Adet', 'Gün', 'Puan'], (name) => ({ name, isActive: true }))
const resources = await ensure('activity_resources', ['İnsan kaynağı', 'Bütçe', 'Fiziki alan', 'Bilişim altyapısı'],
  (name) => ({ shortName: name.slice(0, 3).toLocaleUpperCase('tr'), name, isActive: true }))
const findingTypes = await ensure('finding_types', ['İç değerlendirme bulgusu', 'Dış değerlendirme bulgusu', 'Paydaş geri bildirimi'], (name) => ({ name, isActive: true }))
const areas = await ensure('improvement_areas', ['Eğitim-öğretim', 'Araştırma-geliştirme', 'Toplumsal katkı', 'Yönetim sistemi'], (name) => ({ name, isActive: true }))
const evaluationTypes = await ensure('evaluation_types', ['Birim öz değerlendirme raporu', 'YGG toplantı tutanağı', 'KİDR birim girdisi'],
  (name) => ({ name, description: 'Test verisi', isActive: true }))
const documentCodes = await ensure('quality_document_codes', ['PR', 'TL', 'FR'],
  (code) => ({ code, name: { PR: 'Prosedür', TL: 'Talimat', FR: 'Form' }[code], isActive: true }))
const documentTypes = await options('document_types')
const periods = []
for (const [periodType, name] of [['ygg_kidr', `${year} YGG / KİDR dönemi`], ['internal_evaluation', `${year} iç değerlendirme dönemi`], ['internal_control', `${year} iç kontrol dönemi`]]) {
  periods.push((await create('periods', { periodType, name: name + run, year, description: 'Test verisi', isActive: true })).id)
}
// Kısıtlama penceresi geçmişte kalır; düzenlemeyi engellemez ama ekranda görünür.
await create('edit_restriction_windows', { scope: 'process', startsOn: day(1, 1), endsOn: day(1, 15) })
await create('edit_restriction_windows', { scope: 'performance_parameter', startsOn: day(2, 1), endsOn: day(2, 10) })

const adminTop = await create('administrative_targets', { code: `İPH-1${run}`, name: 'Hizmet kalitesinin artırılması', isActive: true })
const adminTargets = [adminTop.id]
for (const [code, name] of [['İPH-1.1', 'Başvuruların zamanında sonuçlandırılması'], ['İPH-1.2', 'Personel memnuniyetinin artırılması']]) {
  adminTargets.push((await create('administrative_targets', { parentId: adminTop.id, code: code + run, name, isActive: true })).id)
}

// ── Kullanıcılar ve yetkiler (sahte kişiler) ─────────────────────────────────────────────
const roles = await options('roles')
const people = [['ayse.test', 'Ayşe Yılmaz (Test)'], ['mehmet.test', 'Mehmet Demir (Test)'], ['zeynep.test', 'Zeynep Kaya (Test)']]
const users = []
for (const [index, [loginName, fullName]] of people.entries()) {
  const name = loginName + run.toLowerCase()
  const user = await create('users', {
    username: name, email: `${name}@test.belek.edu.tr`, fullName, titleId: pick(titles, index), isActive: true,
    password: process.env.KYS_TEST_USER_PASSWORD ?? `Test-${crypto.randomUUID()}`,
  })
  users.push(user.id)
  if (roles.length) await create('user_roles', { userId: user.id, unitId: units[index], roleId: pick(roles, index + 1).id })
}

// ── Stratejik plan ─────────────────────────────────────────────
const plan = await create('strategic_plans', {
  name: `${marker} ${year - 1}-${year + 3}${run}`, startYear: year - 1, endYear: year + 3, isActive: true,
  mission: 'Nitelikli eğitim, araştırma ve toplumsal katkı ile bölgesinin gelişimine öncülük etmek. (Test verisi)',
  vision: 'Uluslararası düzeyde tanınan, öğrenci odaklı bir üniversite olmak. (Test verisi)',
})
const aimSpecs = [
  ['A1', 'Eğitim-öğretimin niteliğini artırmak', [['H1.1', 'Programların akreditasyonunu sağlamak'], ['H1.2', 'Öğrenci memnuniyetini yükseltmek']]],
  ['A2', 'Araştırma kapasitesini güçlendirmek', [['H2.1', 'Dış destekli proje sayısını artırmak']]],
  ['A3', 'Kurumsal kapasiteyi geliştirmek', [['H3.1', 'Süreçleri dijitalleştirmek']]],
]
const goals = []
const indicators = []
for (const [aimCode, aimName, goalSpecs] of aimSpecs) {
  const aim = await create('strategic_aims', { strategicPlanId: plan.id, code: aimCode + run, name: aimName, isActive: true })
  for (const [goalCode, goalName] of goalSpecs) {
    const goal = await create('strategic_goals', { aimId: aim.id, code: goalCode + run, name: goalName, isActive: true })
    goals.push(goal.id)
    for (const n of [1, 2]) {
      const indicator = await create('strategic_indicators', {
        goalId: goal.id, code: `PG${goalCode.slice(1)}.${n}${run}`, name: `${goalName} - gösterge ${n}`,
        unitIds: [pick(units, goals.length + n)], impactOnGoal: 50, monitoringFrequency: 'semiannual', reportingFrequency: 'annual',
        baselineValue: 40 + n * 5, isActive: true,
      })
      indicators.push(indicator.id)
      for (const [offset, y] of [year - 1, year].entries()) {
        const target = 50 + n * 10 + offset * 5
        await create('strategic_indicator_values', {
          indicatorId: indicator.id, unitId: pick(units, goals.length + n), year: y, targetValue: target,
          actualValue: target + ((indicators.length + offset) % 3 === 0 ? -12 : 4),
        })
      }
    }
  }
}

// ── İç kontrol ─────────────────────────────────────────────
// İç kontrol unsurları ilk kurulumda gelir (KOS, RDS...); varsa kullanılır.
const component = (await options('internal_control_components')).find((option) => /KOS|Kontrol Ortamı/i.test(option.label))
  ?? await create('internal_control_components', { code: `KOS${run}`, name: 'Kontrol Ortamı' })
const standard = await create('internal_control_standards', {
  componentId: component.id, code: `KOS.1${run}`, name: 'Etik değerler ve dürüstlük', description: 'Test verisi', isActive: true,
})
const subStandards = []
for (const n of [1, 2]) {
  subStandards.push((await create('internal_control_sub_standards', {
    standardId: standard.id, code: `KOS.1.${n}${run}`, requirement: `Etik kurallar personele duyurulmalı ve uygulanmalıdır (${n}).`,
    currentStatus: 'Kısmen sağlanıyor.', isActive: true,
  })).id)
}
for (const [index, status] of ['planned', 'in_progress', 'completed'].entries()) {
  await create('internal_control_actions', {
    subStandardId: pick(subStandards, index), periodId: periods[2], code: `KOS.1.E${index + 1}${run}`,
    plannedAction: `Etik eğitimi düzenlenmesi (${index + 1}. eylem)`, responsibleUnitId: pick(units, index), collaboratingUnits: 'Personel Daire Başkanlığı',
    expectedOutput: 'Eğitim katılım listesi', dueDate: day(6 + index, 30), status,
    realizationNote: status === 'completed' ? 'Eğitim tamamlandı.' : null, completedOn: status === 'completed' ? day(9, 15) : null,
  })
}

// ── Süreçler ─────────────────────────────────────────────
const top = await create('processes', { level: 'top', code: `ÜS-01${run}`, name: 'Eğitim-öğretim yönetimi', ownerUnitId: units[0], isActive: true })
await flow('processes', top.id, 'approved')
const processSpecs = [
  ['AS-01', 'Ders planlama süreci', 'approved'], ['AS-02', 'Sınav yönetimi süreci', 'pending'], ['AS-03', 'Öğrenci danışmanlığı süreci', 'draft'],
]
const processes = []
for (const [index, [code, name, step]] of processSpecs.entries()) {
  const proc = await create('processes', {
    level: 'main', parentId: top.id, code: code + run, name, ownerUnitId: pick(units, index), isActive: true,
    purpose: `${name} için sorumlulukları ve adımları tanımlamak.`, scope: 'Tüm akademik birimler', inputs: 'Akademik takvim', outputs: 'Onaylı plan',
  })
  processes.push(proc.id)
  const sub = await create('processes', { level: 'sub', parentId: proc.id, code: `${code}.1${run}`, name: `${name} - alt süreç`, ownerUnitId: pick(units, index), isActive: true })
  const workflow = await create('workflows', { processId: sub.id, name: `${name} iş akışı`, isActive: true })
  for (const [stepNo, text] of ['Talep alınır', 'Birim değerlendirir', 'Sonuç bildirilir'].entries()) {
    await create('workflow_steps', { workflowId: workflow.id, stepNo: stepNo + 1, description: text, responsible: 'Bölüm sekreteri' })
  }
  await flow('processes', proc.id, step)
}
await create('process_relations', { sourceProcessId: processes[0], targetProcessId: processes[1], description: 'Ders planı sınav takvimine girdi sağlar.' })

const parameters = []
for (const [index, processId] of processes.entries()) {
  const parameter = await create('performance_parameters', {
    processId, unitId: pick(units, index), strategicIndicatorId: pick(indicators, index), name: `Zamanında tamamlanma oranı (${index + 1})`,
    measurementUnitId: measures[0], weight: 30, measurementMethod: 'Tamamlanan / planlanan', measurementFrequency: 'quarterly',
    targetFrequency: 'annual', reportingUnitId: pick(units, index), reportingUserId: pick(users, index), evaluationMethod: 'Birim kalite kurulu toplantısı',
    isActive: true,
  })
  parameters.push(parameter.id)
  for (const periodNo of [1, 2, 3, 4]) {
    await create('performance_parameter_values', {
      parameterId: parameter.id, year, periodNo, targetValue: 80, actualValue: 70 + ((periodNo * 7 + index * 3) % 20), note: 'Test verisi',
    })
  }
  await flow('performance_parameters', parameter.id, index === 0 ? 'approved' : 'pending')
}

// ── Faaliyet planları ─────────────────────────────────────────────
const definitions = []
for (const name of ['Eğitim faaliyetleri', 'Araştırma faaliyetleri', 'Kalite güvencesi faaliyetleri']) {
  definitions.push((await create('activity_plan_definitions', {
    name: name + run, processId: processes[0], internalControlStandardId: standard.id, actionPlanCode: 'EP-1', isActive: true,
  })).id)
}
const activities = []
const activitySteps = ['approved', 'approved', 'pending', 'rejected', 'draft', 'approved']
for (const [index, step] of activitySteps.entries()) {
  const activity = await create('unit_activities', {
    unitId: pick(units, index), definitionId: pick(definitions, index), processId: pick(processes, index), year,
    description: pick(['Öz değerlendirme çalıştayı düzenlenmesi', 'Mezun anketi uygulanması', 'Ders izlencelerinin güncellenmesi',
      'Laboratuvar güvenliği eğitimi', 'Paydaş toplantısı yapılması', 'Akreditasyon hazırlık toplantısı'], index),
    responsiblePerson: pick(['Ayşe Yılmaz', 'Mehmet Demir', 'Zeynep Kaya'], index), strategicGoalId: pick(goals, index),
    resourceIds: [pick(resources, index), pick(resources, index + 1)], startsOn: day(2 + index, 1), endsOn: day(3 + index, 28),
  })
  activities.push(activity.id)
  for (const month of [2 + index, 3 + index]) {
    await create('unit_activity_months', {
      activityId: activity.id, month, isPlanned: true, isRealized: month < 8, realizationNote: month < 8 ? 'Gerçekleştirildi.' : null,
    })
  }
  await flow('unit_activities', activity.id, step)
}

// ── Riskler (matriste farklı hücrelere düşer) ─────────────────────────────────────────────
const riskSpecs = [
  ['process', 'Sınav takviminin gecikmesi', 5, 4, 'not_mitigated'], ['process', 'Ders planlamada veri hatası', 3, 3, 'not_evaluated'],
  ['activity_plan', 'Çalıştaya katılımın düşük kalması', 2, 4, 'mitigated'], ['strategic_plan', 'Akreditasyon başvurusunun ertelenmesi', 4, 2, 'not_mitigated'],
  ['administrative_target', 'Başvuruların geç sonuçlanması', 3, 5, 'not_evaluated'], ['performance_parameter', 'Ölçüm verisinin eksik toplanması', 1, 2, 'mitigated'],
  ['process', 'Bilgi sistemlerinde kesinti', 5, 5, 'not_mitigated'], ['activity_plan', 'Bütçenin yetersiz kalması', 4, 4, 'not_evaluated'],
]
for (const [index, [riskType, description, impact, probability, status]] of riskSpecs.entries()) {
  const risk = await create('risks', {
    unitId: pick(units, index), riskType, description, causes: 'Test verisi: iş yükü ve planlama eksikliği', consequences: 'Hizmet kalitesinde düşüş',
    processId: riskType === 'process' ? pick(processes, index) : null, activityId: riskType === 'activity_plan' ? pick(activities, index) : null,
    strategicIndicatorId: riskType === 'strategic_plan' ? pick(indicators, index) : null,
    administrativeTargetId: riskType === 'administrative_target' ? adminTargets[1] : null,
    performanceParameterId: riskType === 'performance_parameter' ? pick(parameters, index) : null,
    evaluationResponsible: 'Birim kalite sorumlusu', startsOn: day(1, 15), endsOn: day(12, 31),
    impact: String(impact), probability: String(probability), status, isActive: true,
  })
  await create('risk_actions', {
    riskId: risk.id, description: 'Önleyici faaliyet planlanması', responsible: 'Birim yöneticisi', dueDate: day(10, 30),
    status: pick(['planned', 'in_progress', 'completed'], index), startedOn: day(3, 1), finishedOn: index % 3 === 2 ? day(9, 30) : null,
  })
  await create('risk_revisions', {
    riskId: risk.id, revisedOn: day(6, 30), impact: String(Math.max(1, impact - 1)), probability: String(probability),
    description: 'Altı aylık izleme', status,
  })
}

// ── Paydaşlar, anketler, idari hedefler, kontrol listesi ─────────────────────────────────────────────
for (const [index, [name, category]] of [['Öğrenciler', 'internal'], ['Akademik personel', 'internal'], ['İşverenler', 'external'], ['Mezunlar', 'external']].entries()) {
  await create('stakeholders', { name: name + run, category, priority: String(5 - index), isActive: true })
}
for (const [index, unitId] of units.entries()) {
  await create('stakeholder_relation_tables', { unitId, year, description: `Birim paydaş ilişkileri tablosu (${index + 1})` })
  await create('administrative_target_values', { targetId: pick(adminTargets.slice(1), index), unitId, year, targetValue: 90, actualValue: 75 + index * 6 })
  for (const [itemIndex, item] of ['Faaliyet raporu yüklendi', 'Risk kütüğü güncellendi', 'Anket sonuçları girildi'].entries()) {
    await create('report_checklist_items', { unitId, year, item, isCompleted: (index + itemIndex) % 2 === 0, note: null })
  }
}
const surveyTypes = ['student', 'employee', 'stakeholder', 'event', 'employee_performance', 'leadership']
for (const [index, surveyType] of surveyTypes.entries()) {
  await create('survey_results', {
    surveyType, unitId: pick(units, index), year, title: `${year} ${surveyType === 'student' ? 'öğrenci' : 'birim'} anketi (${index + 1})`,
    participantCount: 40 + index * 25, score: 62 + index * 5, notes: 'Test verisi',
  })
}

// ── İyileştirme ─────────────────────────────────────────────
for (const [index, step] of ['approved', 'pending', 'draft', 'approved'].entries()) {
  const improvement = await create('improvement_plans', {
    unitId: pick(units, index), year, improvementAreaId: pick(areas, index), processId: pick(processes, index), findingTypeId: pick(findingTypes, index),
    finding: pick(['Ders izlenceleri güncel değil', 'Anket katılımı düşük', 'İş akışları tanımlı değil', 'Mezun takibi yapılmıyor'], index),
    plannedImprovement: pick(['İzlencelerin yıllık gözden geçirilmesi', 'Anketlerin çevrimiçi uygulanması', 'İş akışlarının yazılması', 'Mezun bilgi sistemi kurulması'], index),
    responsible: pick(['Prof. Dr. Ayşe Yılmaz', 'Doç. Dr. Mehmet Demir', 'Öğr. Gör. Zeynep Kaya'], index), startsOn: day(3, 1), endsOn: day(11, 30),
  })
  await flow('improvement_plans', improvement.id, step)
}

// ── Belgeler ─────────────────────────────────────────────
const documents = []
const documentSpecs = [
  ['Kalite Politikası', 'POL-01', 'Politika', 'approved'], ['Eğitim-Öğretim Politikası', 'POL-02', 'Politika', 'pending'],
  ['Kalite El Kitabı', 'KEK-01', 'El Kitabı', 'approved'], ['Doküman Kontrol Prosedürü', 'PR-01', 'Prosedür', 'draft'],
  ['Sınav Uygulama Talimatı', 'TL-01', 'Talimat', 'approved'], ['Ders Değerlendirme Formu', 'FR-01', 'Form', 'pending'],
]
for (const [index, [name, code, typeName, step]] of documentSpecs.entries()) {
  const type = documentTypes.find((option) => option.label.toLocaleLowerCase('tr').includes(typeName.toLocaleLowerCase('tr'))) ?? documentTypes[index % documentTypes.length]
  const document = await create('quality_documents', {
    documentTypeId: type.id, qualityDocumentCodeId: pick(documentCodes, index), unitId: pick(units, index),
    confidentiality: pick(['public', 'staff', 'unit', 'confidential'], index), name, code: code + run, isActive: true,
  })
  documents.push(document.id)
  await create('quality_document_versions', { documentId: document.id, versionNo: 1, revisionDate: day(2, 1), changeDescription: 'İlk yayın' })
  await flow('quality_documents', document.id, step)
}
for (const [index, [requestType, title, step]] of [['new', 'Staj prosedürü hazırlanması', 'pending'], ['revision', 'Kalite politikasının güncellenmesi', 'approved'], ['cancel', 'Eski formun kaldırılması', 'rejected']].entries()) {
  const request = await create('document_requests', {
    unitId: pick(units, index), year, requestType, documentId: requestType === 'new' ? null : pick(documents, index), title, description: 'Test verisi',
  })
  await flow('document_requests', request.id, step)
}
for (const [index, serviceName] of ['Öğrenci belgesi verilmesi', 'Transkript düzenlenmesi', 'Kayıt dondurma işlemi'].entries()) {
  await create('service_standards', {
    unitId: pick(units, index), serviceName, legalBasis: 'Önlisans ve Lisans Eğitim-Öğretim Yönetmeliği', requiredDocuments: 'Dilekçe, kimlik fotokopisi',
    completionTime: `${index + 1} iş günü`, isActive: true,
  })
}

// ── Raporlar ve komisyon ─────────────────────────────────────────────
const call1 = await create('report_calls', { reportKind: 'ygg', periodId: periods[0], description: `${year} Yönetimin Gözden Geçirmesi çağrısı`, unitIds: units.slice(0, 3) })
await create('report_calls', { reportKind: 'kidr', periodId: periods[0], description: `${year} Kurum İç Değerlendirme Raporu çağrısı`, unitIds: units })
for (const [index, step] of ['approved', 'pending', 'rejected'].entries()) {
  const report = await create('evaluation_reports', {
    evaluationTypeId: pick(evaluationTypes, index), periodId: periods[1], reportCallId: call1.id, unitId: units[index], year,
    title: `${year} birim öz değerlendirme raporu (${index + 1})`, description: 'Test verisi',
  })
  await flow('evaluation_reports', report.id, step)
}
for (const [index, userId] of users.entries()) {
  const member = await create('evaluation_committee_members', {
    unitId: pick(units, index), periodId: periods[1], userId, description: index === 0 ? 'Komisyon başkanı' : 'Üye', isActive: true,
  })
  await flow('evaluation_committee_members', member.id, index === 2 ? 'pending' : 'approved')
}

// ── Duyurular ─────────────────────────────────────────────
for (const [index, [importance, title]] of [['very_important', 'Birim öz değerlendirme raporlarının son teslim tarihi'], ['important', 'Risk kütüklerinin güncellenmesi'], ['low', 'Kalite haftası etkinlikleri']].entries()) {
  await create('announcements', {
    importance, title: title + run, content: `${title} hakkında test duyurusu.`, publishFrom: day(1, 1), publishUntil: day(12, 31, year + 1),
    roleIds: [], isActive: index < 3,
  })
}

const total = Object.values(counts).reduce((sum, count) => sum + count, 0)
console.log(`Test verisi yüklendi: ${total} kayıt, ${Object.keys(counts).length} ekran.`)
for (const [key, count] of Object.entries(counts)) console.log(`  ${key}: ${count}`)
