using Bu.Kys.Domain.Identity;
using Bu.Kys.Domain.Quality;
using Bu.Kys.Domain.Units;
using P = Bu.Kys.Domain.Identity.Permissions;

namespace Bu.Kys.Application.Resources;

/// <summary>
/// BKYS 1.5 kullanım kılavuzundaki ekranların dayandığı kaynaklar. Arayüz formları ve tabloları bu tanımlardan çizer.
/// Yeni bir ekran eklemek için buraya tanım eklemek yeterlidir.
/// </summary>
public static class ResourceCatalog
{
    // Ortak seçenek listeleri
    private static readonly FieldOption[] ApprovalStatuses =
        [new("draft", "Taslak"), new("pending", "Onay bekliyor"), new("approved", "Onaylandı"), new("rejected", "Reddedildi")];
    private static readonly FieldOption[] ProcessStatuses = [new("draft", "Taslak"), new("pending", "Onay bekliyor"), new("approved", "Onaylandı")];
    private static readonly FieldOption[] ImprovementStatuses =
        [new("draft", "Taslak"), new("pending", "Onay bekliyor"), new("approved", "Onaylandı"), new("completed", "Tamamlandı")];
    private static readonly FieldOption[] DocumentStatuses =
        [new("draft", "Taslak"), new("pending", "Onay bekliyor"), new("published", "Yayında"), new("archived", "Arşivde")];
    private static readonly FieldOption[] ActionStatuses = [new("planned", "Planlandı"), new("in_progress", "Devam ediyor"), new("completed", "Tamamlandı")];
    private static readonly FieldOption[] RiskStatuses =
        [new("not_evaluated", "Değerlendirilmedi"), new("mitigated", "Risk giderildi"), new("not_mitigated", "Risk giderilmedi")];
    private static readonly FieldOption[] FiveScale =
        [new("1", "1 - Çok düşük"), new("2", "2 - Düşük"), new("3", "3 - Orta"), new("4", "4 - Yüksek"), new("5", "5 - Çok yüksek")];
    private static readonly FieldOption[] Frequencies =
        [new("monthly", "Aylık"), new("quarterly", "3 aylık"), new("semiannual", "6 aylık"), new("annual", "Yıllık")];

    public static readonly FieldOption[] RiskTypes =
    [
        new("process", "Süreç riski"),
        new("activity_plan", "Faaliyet planı riski"),
        new("strategic_plan", "Stratejik plan riski"),
        new("administrative_target", "İdari performans hedefi riski"),
        new("performance_parameter", "Süreç performans parametresi riski"),
    ];

    public static readonly FieldOption[] SurveyTypes =
    [
        new("satisfaction", "Memnuniyet anketi"),
        new("student", "Öğrenci memnuniyet anketi"),
        new("employee", "Çalışan memnuniyet anketi"),
        new("stakeholder", "Paydaş memnuniyet anketi"),
        new("supplier", "Tedarikçi anketi"),
        new("event", "Etkinlik değerlendirme"),
        new("employee_performance", "Çalışan performans değerlendirme"),
        new("leadership", "Liderlik performans değerlendirme"),
    ];

    private static readonly ApprovalFlow StandardFlow = new("draft", "pending", "approved", "rejected");
    private static readonly ApprovalFlow BackToDraftFlow = new("draft", "pending", "approved", "draft");
    private static readonly ApprovalFlow DocumentFlow = new("draft", "pending", "published", "draft");

    // Alan kısayolları
    private static ResourceField Text(string name, string label, bool required = false, bool inList = true) =>
        new(name, label, FieldKind.Text, required, InList: inList);
    private static ResourceField Long(string name, string label, bool required = false, bool inList = false) =>
        new(name, label, FieldKind.LongText, required, InList: inList);
    private static ResourceField Num(string name, string label, bool required = false, bool inList = true) =>
        new(name, label, FieldKind.Number, required, InList: inList);
    private static ResourceField Int(string name, string label, bool required = false, bool inList = true) =>
        new(name, label, FieldKind.Integer, required, InList: inList);
    private static ResourceField Year(string name = "Year", string label = "Yıl") => new(name, label, FieldKind.Year, true);
    private static ResourceField Date(string name, string label, bool required = false, bool inList = true) =>
        new(name, label, FieldKind.Date, required, InList: inList);
    private static ResourceField Bool(string name, string label, bool inList = true) => new(name, label, FieldKind.Boolean, InList: inList);
    private static ResourceField Active() => Bool("IsActive", "Aktif");
    private static ResourceField Ref(string name, string label, string lookup, bool required = false, bool inList = true) =>
        new(name, label, FieldKind.Lookup, required, lookup, InList: inList);
    private static ResourceField Unit(string name = "UnitId", string label = "Birim", bool required = true) => Ref(name, label, "units", required);
    private static ResourceField Pick(string name, string label, FieldOption[] options, bool required = true, bool inList = true, bool readOnly = false) =>
        new(name, label, FieldKind.Choice, required, Options: options, InList: inList, ReadOnly: readOnly);
    private static ResourceField Many<TJoin>(string name, string label, string lookup, string owner, string target) =>
        new(name, label, FieldKind.MultiLookup, Lookup: lookup, InList: false, Link: new MultiLink(typeof(TJoin), owner, target));

    public static readonly IReadOnlyList<ResourceDefinition> All = Build();

    private static readonly Dictionary<string, ResourceDefinition> ByKey = All.ToDictionary(x => x.Key);

    public static ResourceDefinition? Find(string key) => ByKey.GetValueOrDefault(key);

    private static List<ResourceDefinition> Build() =>
    [
        // ── Sistem Yönetimi ─────────────────────────────────────────────
        new("units", "Birimler", typeof(OrganizationalUnit), P.UnitsManage,
            [Text("Code", "Kısa kod", true), Text("Name", "Ad", true), Ref("ParentId", "Üst birim", "units"),
             Pick("Category", "Akademik / İdari", [new("academic", "Akademik"), new("administrative", "İdari")], required: false), Active()])
            { DefaultSort = "Name" },
        new("titles", "Unvanlar", typeof(Title), P.SystemManage, [Text("Name", "Ad", true), Active()]) { DefaultSort = "Name" },
        new("measurement_units", "Ölçü birimleri", typeof(MeasurementUnit), P.SystemManage, [Text("Name", "Ad", true), Active()])
            { DefaultSort = "Name" },
        new("activity_resources", "Kaynaklar", typeof(ActivityResource), P.SystemManage,
            [Text("ShortName", "Kısa ad", true), Text("Name", "Ad", true), Active()]) { DefaultSort = "Name" },
        new("finding_types", "Tespit türleri", typeof(FindingType), P.SystemManage, [Text("Name", "Ad", true), Active()]) { DefaultSort = "Name" },
        new("improvement_areas", "İyileştirme alanları", typeof(ImprovementArea), P.SystemManage, [Text("Name", "Ad", true), Active()])
            { DefaultSort = "Name" },
        new("evaluation_types", "Değerlendirme türleri", typeof(EvaluationType), P.SystemManage,
            [Text("Name", "Ad", true), Long("Description", "Açıklama", inList: true), Active()]) { DefaultSort = "Name" },
        new("quality_document_codes", "Kalite belge kodları", typeof(QualityDocumentCode), P.SystemManage,
            [Text("Code", "Kod", true), Text("Name", "Ad", true), Active()]) { LabelFields = ["Code", "Name"] },
        new("document_types", "Doküman türleri", typeof(DocumentType), P.SystemManage, [Text("Name", "Ad", true), Active()])
            { DefaultSort = "Name" },
        new("periods", "Dönemler", typeof(Period), P.SystemManage,
            [Pick("PeriodType", "Dönem türü",
                [new("ygg_kidr", "YGG / KİDR dönemi"), new("internal_evaluation", "İç değerlendirme dönemi"), new("internal_control", "İç kontrol dönemi")]),
             Text("Name", "Ad", true), Int("Year", "Yıl"), Long("Description", "Açıklama", inList: true), Active()])
            { DefaultSort = "Name" },
        new("edit_restriction_windows", "Süreç / performans parametresi kısıtlama zamanları", typeof(EditRestrictionWindow), P.SystemManage,
            [Pick("Scope", "Kapsam", [new("process", "Süreç"), new("performance_parameter", "Performans parametresi")]),
             Date("StartsOn", "Başlangıç tarihi", true), Date("EndsOn", "Bitiş tarihi", true)])
            { LabelFields = ["Scope"], DefaultSort = "StartsOn" },
        new("administrative_targets", "İdari performans hedefleri", typeof(AdministrativeTarget), P.SystemManage,
            [Ref("ParentId", "Ana başlık (alt başlıksa)", "administrative_targets"), Text("Code", "Kod", true), Text("Name", "Ad", true), Active()])
            { LabelFields = ["Code", "Name"] },
        new("activity_plan_definitions", "Birim faaliyet planları", typeof(ActivityPlanDefinition), P.SystemManage,
            [Text("Name", "Birim faaliyet planı adı", true), Ref("ProcessId", "Üst süreç", "processes"),
             Ref("InternalControlStandardId", "İç kontrol standardı", "internal_control_standards"), Text("ActionPlanCode", "Eylem planı kodu"), Active()])
            { DefaultSort = "Name" },
        new("internal_control_components", "İç kontrol unsurları", typeof(InternalControlComponent), P.SystemManage,
            [Text("Code", "Kod", true), Text("Name", "Ad", true)]),
        new("roles", "Roller", typeof(Role), P.UsersManage,
            [Text("Code", "Rol tanımı", true), Text("Name", "Türkçe adı", true), Text("NameEn", "İngilizce adı"), Active(),
             Many<RolePermission>("PermissionIds", "İzinler", "permissions", nameof(RolePermission.RoleId), nameof(RolePermission.PermissionId))])
            { DefaultSort = "Name" },
        new("permissions", "İzinler", typeof(Permission), P.UsersManage, [Text("Code", "Kod", true), Text("Name", "Ad", true)])
            { ReadOnly = true, DefaultSort = "Name" },
        new("users", "Kullanıcılar", typeof(UserAccount), P.UsersManage,
            [Text("Username", "Kullanıcı adı", true), Text("Email", "E-posta", true), Text("FullName", "Ad soyad", true),
             Ref("TitleId", "Unvan", "titles"), Active(), Date("LastLoginAtUtc", "Son giriş") with { ReadOnly = true }])
            { LabelFields = ["FullName"], DefaultSort = "FullName" },
        new("user_roles", "Personel yetkilendirme", typeof(UserRole), P.UsersManage,
            [Ref("UserId", "Kişi", "users", true), Ref("UnitId", "Birim (boşsa kurum geneli)", "units"), Ref("RoleId", "Yetki", "roles", true)])
            { LabelFields = ["UserId"], DefaultSort = "UserId" },
        new("login_records", "Kullanıcı giriş kayıtları", typeof(LoginRecord), P.UsersManage,
            [Ref("UserId", "Kullanıcı", "users"), Bool("IsSucceeded", "Başarılı"), Date("CreatedAtUtc", "Zaman")])
            { ReadOnly = true, LabelFields = ["UserId"], DefaultSort = "-CreatedAtUtc" },

        // ── Stratejik Plan ─────────────────────────────────────────────
        new("strategic_plans", "Misyon-Vizyon", typeof(StrategicPlan), P.SystemManage,
            [Text("Name", "Plan adı", true), Int("StartYear", "Başlangıç yılı", true), Int("EndYear", "Bitiş yılı", true),
             Long("Mission", "Misyon", inList: true), Long("Vision", "Vizyon", inList: true), Active()])
            { DefaultSort = "-StartYear" },
        new("strategic_aims", "Amaçlar", typeof(StrategicAim), P.SystemManage,
            [Ref("StrategicPlanId", "Stratejik plan", "strategic_plans", true), Text("Code", "Amaç kodu (A1...)", true),
             Text("Name", "Amaç adı", true), Active()])
            { LabelFields = ["Code", "Name"] },
        new("strategic_goals", "Hedefler", typeof(StrategicGoal), P.SystemManage,
            [Ref("AimId", "Amaç", "strategic_aims", true), Text("Code", "Hedef kodu (H1...)", true), Text("Name", "Hedef adı", true), Active()])
            { LabelFields = ["Code", "Name"] },
        new("strategic_indicators", "Performans göstergeleri", typeof(StrategicIndicator), P.SystemManage,
            [Ref("GoalId", "Hedef", "strategic_goals", true), Text("Code", "Gösterge kodu (PG1.1.1...)", true), Text("Name", "Gösterge adı", true),
             Many<StrategicIndicatorUnit>("UnitIds", "Sorumlu birimler", "units",
                 nameof(StrategicIndicatorUnit.IndicatorId), nameof(StrategicIndicatorUnit.UnitId)),
             Num("ImpactOnGoal", "Hedefe etkisi (%)"), Pick("MonitoringFrequency", "İzleme sıklığı", Frequencies, required: false),
             Pick("ReportingFrequency", "Raporlama sıklığı", Frequencies, required: false),
             Num("BaselineValue", "Plan dönemi başlangıç değeri"), Active()])
            {
                LabelFields = ["Code", "Name"],
                Children = [new("strategic_indicator_values", "IndicatorId", "Yıl değerleri")],
            },
        new("strategic_indicator_values", "Gösterge yıl değerleri", typeof(StrategicIndicatorValue), P.RecordsManage,
            [Ref("IndicatorId", "Performans göstergesi", "strategic_indicators", true), Unit(required: false), Year(),
             Num("TargetValue", "Hedef"), Num("ActualValue", "Gerçekleşme")])
            { UnitField = "UnitId", YearField = "Year", LabelFields = ["Year"], DefaultSort = "-Year" },

        // ── İç Kontrol ─────────────────────────────────────────────
        new("internal_control_standards", "İç kontrol standartları", typeof(InternalControlStandard), P.SystemManage,
            [Ref("ComponentId", "İç kontrol unsuru", "internal_control_components", true), Text("Code", "Standart kodu", true),
             Text("Name", "Standart tanımı", true), Long("Description", "Açıklama"), Active()])
            { LabelFields = ["Code", "Name"] },
        new("internal_control_sub_standards", "İç kontrol alt standartları", typeof(InternalControlSubStandard), P.SystemManage,
            [Ref("StandardId", "İç kontrol standardı", "internal_control_standards", true), Text("Code", "Alt standart kodu", true),
             Long("Requirement", "Alt standart şartı", true, inList: true), Long("CurrentStatus", "Mevcut durum"), Active()])
            { LabelFields = ["Code"] },
        new("internal_control_actions", "KİS uyum eylem planı", typeof(InternalControlAction), P.RecordsManage,
            [Ref("SubStandardId", "Alt standart", "internal_control_sub_standards", true), Ref("PeriodId", "İç kontrol dönemi", "periods"),
             Text("Code", "Eylem kodu", true), Long("PlannedAction", "Öngörülen eylem", true, inList: true),
             Unit("ResponsibleUnitId", "Sorumlu birim", false), Long("CollaboratingUnits", "İşbirliği yapılacak birimler"),
             Long("ExpectedOutput", "Çıktı / sonuç"), Date("DueDate", "Tamamlanma tarihi"), Pick("Status", "Durum", ActionStatuses),
             Long("RealizationNote", "Gerçekleşme açıklaması"), Date("CompletedOn", "Tamamlandığı tarih", inList: false)])
            { UnitField = "ResponsibleUnitId", StatusField = "Status", Files = true },

        // ── Süreç Yönetimi ─────────────────────────────────────────────
        new("processes", "Süreçler", typeof(Process), P.RecordsManage,
            [Pick("Level", "Süreç düzeyi", [new("top", "Üst süreç"), new("main", "Ana süreç"), new("sub", "Alt süreç")]),
             Ref("ParentId", "Bağlı olduğu süreç", "processes"), Text("Code", "Süreç kodu", true), Text("Name", "Süreç adı", true),
             Unit("OwnerUnitId", "Sorumlu birim", false), Long("Purpose", "Amaç"), Long("Scope", "Kapsam"), Long("Inputs", "Girdiler"),
             Long("Outputs", "Çıktılar"), Int("RevisionNo", "Revizyon no") with { ReadOnly = true },
             Pick("Status", "Onay durumu", ProcessStatuses, readOnly: true), Active()])
            {
                LabelFields = ["Code", "Name"], UnitField = "OwnerUnitId", StatusField = "Status", Approval = BackToDraftFlow,
                RestrictionScope = "process", TracksRevisions = true, Files = true,
                Children = [new("workflows", "ProcessId", "İş akışları"), new("performance_parameters", "ProcessId", "Performans parametreleri")],
            },
        new("process_relations", "Süreç ilişkileri", typeof(ProcessRelation), P.RecordsManage,
            [Ref("SourceProcessId", "Süreç", "processes", true), Ref("TargetProcessId", "İlişkili süreç", "processes", true),
             Text("Description", "İlişki açıklaması")])
            { LabelFields = ["Description"], DefaultSort = "SourceProcessId" },
        new("workflows", "İş akışları", typeof(Workflow), P.RecordsManage,
            [Ref("ProcessId", "Alt süreç", "processes", true), Text("Name", "İş akışı adı", true), Active()])
            {
                UnitFromParent = new("ProcessId", "processes"), DefaultSort = "Name", Files = true,
                Children = [new("workflow_steps", "WorkflowId", "Adımlar")],
            },
        new("workflow_steps", "İş akışı adımları", typeof(WorkflowStep), P.RecordsManage,
            [Ref("WorkflowId", "İş akışı", "workflows", true), Int("StepNo", "Sıra", true), Long("Description", "Adım", true, inList: true),
             Text("Responsible", "Sorumlu")])
            { UnitFromParent = new("WorkflowId", "workflows"), LabelFields = ["StepNo"], DefaultSort = "StepNo" },
        new("performance_parameters", "Süreç performans parametreleri", typeof(PerformanceParameter), P.RecordsManage,
            [Ref("ProcessId", "Ana süreç", "processes", true), Unit(),
             Ref("StrategicIndicatorId", "Stratejik plan performans göstergesi", "strategic_indicators"), Text("Name", "Ad", true),
             Ref("MeasurementUnitId", "Ölçü birimi", "measurement_units"), Num("Weight", "Ağırlık puanı"),
             Long("MeasurementMethod", "Ölçme yöntemi"), Pick("MeasurementFrequency", "Ölçme sıklığı", Frequencies, required: false),
             Pick("TargetFrequency", "Hedef belirleme sıklığı", Frequencies, required: false, inList: false),
             Unit("ReportingUnitId", "Raporlayacak birim", false) with { InList = false },
             Ref("ReportingUserId", "Raporlayacak kişi", "users", inList: false), Long("EvaluationMethod", "Değerlendirme yöntemi ve ortamı"),
             Pick("Status", "Onay durumu", ProcessStatuses, readOnly: true), Active()])
            {
                UnitField = "UnitId", StatusField = "Status", Approval = BackToDraftFlow, RestrictionScope = "performance_parameter",
                DefaultSort = "Name",
                Children = [new("performance_parameter_values", "ParameterId", "Hedef ve gerçekleşme değerleri")],
            },
        new("performance_parameter_values", "Süreç performans verileri", typeof(PerformanceParameterValue), P.RecordsManage,
            [Ref("ParameterId", "Performans parametresi", "performance_parameters", true), Year(), Int("PeriodNo", "Dönem (1-12)", true),
             Num("TargetValue", "Hedef"), Num("ActualValue", "Gerçekleşme"), Long("Note", "Açıklama")])
            {
                UnitFromParent = new("ParameterId", "performance_parameters"), YearField = "Year", LabelFields = ["Year"],
                DefaultSort = "-Year", Files = true,
            },

        // ── Faaliyet Planları ─────────────────────────────────────────────
        new("unit_activities", "Birim faaliyet planı", typeof(UnitActivity), P.RecordsManage,
            [Unit(), Ref("DefinitionId", "Birim faaliyet planı", "activity_plan_definitions", true), Ref("ProcessId", "Üst süreç", "processes"),
             Year(), Long("Description", "Gerçekleştirilecek faaliyet", true, inList: true), Text("ResponsiblePerson", "Sorumlu kişi"),
             Ref("StrategicGoalId", "Stratejik plan hedefi", "strategic_goals"),
             Many<UnitActivityResource>("ResourceIds", "Kaynaklar", "activity_resources",
                 nameof(UnitActivityResource.ActivityId), nameof(UnitActivityResource.ResourceId)),
             Date("StartsOn", "Başlangıç"), Date("EndsOn", "Bitiş"), Pick("Status", "Onay durumu", ApprovalStatuses, readOnly: true)])
            {
                UnitField = "UnitId", YearField = "Year", StatusField = "Status", Approval = StandardFlow, LabelFields = ["Description"],
                DefaultSort = "-Year",
                Children = [new("unit_activity_months", "ActivityId", "Gerçekleşme bilgisi (aylar)"), new("risks", "ActivityId", "Faaliyet planı riskleri")],
            },
        new("unit_activity_months", "Faaliyet gerçekleşme bilgisi", typeof(UnitActivityMonth), P.RecordsManage,
            [Ref("ActivityId", "Faaliyet", "unit_activities", true), new("Month", "Ay", FieldKind.Month, true),
             Bool("IsPlanned", "Planlandı"), Bool("IsRealized", "Gerçekleşti"), Long("RealizationNote", "Açıklama")])
            { UnitFromParent = new("ActivityId", "unit_activities"), LabelFields = ["Month"], DefaultSort = "Month", Files = true },

        // ── Risk Yönetimi ─────────────────────────────────────────────
        new("risks", "Risk kütüğü", typeof(Risk), P.RecordsManage,
            [Unit(), Pick("RiskType", "Risk türü", RiskTypes), Ref("ProcessId", "Ana süreç", "processes"),
             Ref("ActivityId", "Faaliyet planı", "unit_activities"), Ref("StrategicIndicatorId", "Performans göstergesi", "strategic_indicators"),
             Ref("AdministrativeTargetId", "İdari performans hedefi", "administrative_targets"),
             Ref("PerformanceParameterId", "Performans parametresi", "performance_parameters"),
             Long("Description", "Risk tanımı", true, inList: true), Long("Causes", "Risk nedenleri"), Long("Consequences", "Risk olası sonuçları"),
             Text("EvaluationResponsible", "Risk değerlendirme sorumlusu", inList: false), Date("StartsOn", "Başlangıç tarihi", inList: false),
             Date("EndsOn", "Bitiş tarihi", inList: false), Pick("Impact", "Etkisi", FiveScale), Pick("Probability", "Olasılığı", FiveScale),
             Pick("Status", "Risk durumu", RiskStatuses), Active()])
            {
                UnitField = "UnitId", StatusField = "Status", LabelFields = ["Description"], DefaultSort = "RiskType", Files = true,
                Children = [new("risk_actions", "RiskId", "Yapılacak faaliyetler"), new("risk_revisions", "RiskId", "Değerlendirme / revizyonlar")],
            },
        new("risk_actions", "Risk faaliyetleri", typeof(RiskAction), P.RecordsManage,
            [Ref("RiskId", "Risk", "risks", true), Long("Description", "Faaliyet tanımı", true, inList: true), Text("Responsible", "Sorumlu"),
             Date("DueDate", "Termin"), Pick("Status", "Durum", ActionStatuses), Date("StartedOn", "Başladı"), Date("FinishedOn", "Bitti")])
            { UnitFromParent = new("RiskId", "risks"), StatusField = "Status", LabelFields = ["Description"], DefaultSort = "DueDate" },
        new("risk_revisions", "Risk izleme / revizyon tablosu", typeof(RiskRevision), P.RecordsManage,
            [Ref("RiskId", "Risk", "risks", true), Date("RevisedOn", "Revizyon tarihi", true), Pick("Impact", "Etkisi", FiveScale),
             Pick("Probability", "Olasılığı", FiveScale), Long("Description", "Açıklama", inList: true), Pick("Status", "Risk durumu", RiskStatuses)])
            { UnitFromParent = new("RiskId", "risks"), LabelFields = ["RevisedOn"], DefaultSort = "-RevisedOn" },

        // ── Paydaş ve Performans ─────────────────────────────────────────────
        new("stakeholders", "Paydaş önceliklendirme tablosu", typeof(Stakeholder), P.SystemManage,
            [Text("Name", "Paydaş", true), Pick("Category", "İç / dış", [new("internal", "İç paydaş"), new("external", "Dış paydaş")]),
             Pick("Priority", "Öncelik", FiveScale, required: false), Active()])
            { DefaultSort = "Name" },
        new("stakeholder_relation_tables", "Paydaş ilişkileri tablosu", typeof(StakeholderRelationTable), P.RecordsManage,
            [Unit(), Year(), Long("Description", "Açıklama", inList: true)])
            { UnitField = "UnitId", YearField = "Year", LabelFields = ["Year"], DefaultSort = "-Year", Files = true },
        new("survey_results", "Anket sonuçları", typeof(SurveyResult), P.RecordsManage,
            [Pick("SurveyType", "Anket türü", SurveyTypes), Unit(required: false), Year(), Text("Title", "Başlık", true),
             Int("ParticipantCount", "Katılımcı sayısı"), Num("Score", "Ortalama puan / memnuniyet (%)"), Long("Notes", "Açıklama")])
            { UnitField = "UnitId", YearField = "Year", LabelFields = ["Title"], DefaultSort = "-Year", Files = true },
        new("administrative_target_values", "İdari performans hedefi değerleri", typeof(AdministrativeTargetValue), P.RecordsManage,
            [Ref("TargetId", "İdari performans hedefi", "administrative_targets", true), Unit(), Year(),
             Num("TargetValue", "Hedef"), Num("ActualValue", "Gerçekleşme")])
            { UnitField = "UnitId", YearField = "Year", LabelFields = ["Year"], DefaultSort = "-Year" },
        new("report_checklist_items", "Genel rapor kontrol listesi", typeof(ReportChecklistItem), P.RecordsManage,
            [Unit(), Year(), Text("Item", "Kontrol maddesi", true), Bool("IsCompleted", "Tamamlandı"), Long("Note", "Açıklama")])
            { UnitField = "UnitId", YearField = "Year", LabelFields = ["Item"], DefaultSort = "Item" },

        // ── İyileştirme ─────────────────────────────────────────────
        new("improvement_plans", "İyileştirme planları", typeof(ImprovementPlan), P.RecordsManage,
            [Unit(), Year(), Ref("ImprovementAreaId", "İyileştirme alanı / kaynağı", "improvement_areas"),
             Ref("ProcessId", "Üst süreç", "processes"), Ref("FindingTypeId", "Tespit türü", "finding_types", inList: false),
             Long("Finding", "İyileştirme gerekçesi (tespit)", true, inList: true), Long("PlannedImprovement", "Yapılacak iyileştirme", true, inList: true),
             Text("Responsible", "Sorumlu kişi (Unvan-Ad Soyad)"), Date("StartsOn", "Başlangıç"), Date("EndsOn", "Bitiş"),
             Pick("Status", "Durum", ImprovementStatuses, readOnly: true)])
            {
                UnitField = "UnitId", YearField = "Year", StatusField = "Status", Approval = BackToDraftFlow, LabelFields = ["PlannedImprovement"],
                DefaultSort = "-Year", Files = true,
            },

        // ── Belge Yönetimi ve Politika ─────────────────────────────────────────────
        new("quality_documents", "Dokümantasyon", typeof(QualityDocument), P.RecordsManage,
            [Ref("DocumentTypeId", "Doküman türü", "document_types", true), Ref("QualityDocumentCodeId", "Kalite belge kodu", "quality_document_codes"),
             Unit(), Pick("Confidentiality", "Gizlilik derecesi",
                 [new("public", "Herkese açık"), new("staff", "Personele açık"), new("unit", "Birime özel"), new("confidential", "Gizli")]),
             Text("Name", "Doküman adı", true), Text("Code", "Kod", true), Int("CurrentVersionNo", "Revizyon no") with { ReadOnly = true },
             Pick("Status", "Durum", DocumentStatuses, readOnly: true), Active()])
            {
                UnitField = "UnitId", StatusField = "Status", Approval = DocumentFlow, LabelFields = ["Code", "Name"], Files = true,
                Children = [new("quality_document_versions", "DocumentId", "Doküman revizyonları")],
            },
        new("quality_document_versions", "Doküman revizyonları", typeof(QualityDocumentVersion), P.RecordsManage,
            [Ref("DocumentId", "Doküman", "quality_documents", true), Int("VersionNo", "Revizyon no", true), Date("RevisionDate", "Revizyon tarihi", true),
             Long("ChangeDescription", "Değişiklik açıklaması", inList: true)])
            { UnitFromParent = new("DocumentId", "quality_documents"), LabelFields = ["VersionNo"], DefaultSort = "-VersionNo", Files = true },
        new("document_requests", "Doküman talebi", typeof(DocumentRequest), P.RecordsManage,
            [Unit(), Year(), Pick("RequestType", "Talep türü", [new("new", "Yeni doküman"), new("revision", "Revizyon"), new("cancel", "İptal")]),
             Ref("DocumentId", "İlgili doküman", "quality_documents"), Text("Title", "Talep başlığı", true), Long("Description", "Açıklama"),
             Pick("Status", "Durum", ApprovalStatuses, readOnly: true)])
            {
                UnitField = "UnitId", YearField = "Year", StatusField = "Status", Approval = StandardFlow, LabelFields = ["Title"],
                DefaultSort = "-Year", Files = true,
            },
        new("service_standards", "Hizmet standardı envanteri", typeof(ServiceStandard), P.RecordsManage,
            [Unit(), Text("ServiceName", "Hizmetin adı", true), Long("LegalBasis", "Yasal dayanak"), Long("RequiredDocuments", "İstenen belgeler"),
             Text("CompletionTime", "Tamamlanma süresi"), Active()])
            { UnitField = "UnitId", LabelFields = ["ServiceName"], DefaultSort = "ServiceName" },

        // ── Raporlar ─────────────────────────────────────────────
        new("evaluation_reports", "Değerlendirme raporları", typeof(EvaluationReport), P.RecordsManage,
            [Ref("EvaluationTypeId", "Belge / değerlendirme türü", "evaluation_types", true), Ref("PeriodId", "Dönem", "periods"),
             Ref("ReportCallId", "YGG / KİDR çağrısı", "report_calls", inList: false), Unit(), Year(), Text("Title", "Belge adı", true),
             Long("Description", "Açıklama", inList: true), Ref("UploadedByUserId", "Yükleyen", "users") with { ReadOnly = true },
             Pick("ApprovalStatus", "Onay durumu", ApprovalStatuses, readOnly: true)])
            {
                UnitField = "UnitId", YearField = "Year", StatusField = "ApprovalStatus", Approval = StandardFlow, LabelFields = ["Title"],
                DefaultSort = "-Year", Files = true,
            },
        new("report_calls", "YGG / KİDR raporları", typeof(ReportCall), P.SystemManage,
            [Pick("ReportKind", "Rapor türü", [new("ygg", "Yönetimin Gözden Geçirmesi (YGG)"), new("kidr", "Kurum İç Değerlendirme (KİDR)")]),
             Ref("PeriodId", "Dönem", "periods", true), Long("Description", "Açıklama", inList: true),
             Many<ReportCallUnit>("UnitIds", "Sorumlu birimler", "units", nameof(ReportCallUnit.ReportCallId), nameof(ReportCallUnit.UnitId))])
            {
                LabelFields = ["Description"], DefaultSort = "PeriodId", Files = true,
                Children = [new("evaluation_reports", "ReportCallId", "Birim raporları")],
            },
        new("evaluation_committee_members", "İç değerlendirme komisyonu", typeof(EvaluationCommitteeMember), P.RecordsManage,
            [Unit(), Ref("PeriodId", "Dönem", "periods", true), Ref("UserId", "Kişi", "users", true), Long("Description", "Açıklama", inList: true),
             Pick("ApprovalStatus", "Onay durumu", ApprovalStatuses, readOnly: true), Active()])
            {
                UnitField = "UnitId", StatusField = "ApprovalStatus", Approval = StandardFlow, LabelFields = ["UserId"], DefaultSort = "PeriodId",
                Files = true,
            },

        // ── Duyurular ─────────────────────────────────────────────
        new("announcements", "Duyurular", typeof(Announcement), P.RecordsApprove,
            [Pick("Importance", "Önem derecesi", [new("low", "Az önemli"), new("important", "Önemli"), new("very_important", "Çok önemli")]),
             Text("Title", "Başlık", true), Long("Content", "İçerik", true), Date("PublishFrom", "Yayınlanma tarihi", true),
             Date("PublishUntil", "Yayından kalkma tarihi"),
             Many<AnnouncementRole>("RoleIds", "Yayınlanacak roller", "roles", nameof(AnnouncementRole.AnnouncementId), nameof(AnnouncementRole.RoleId)),
             Active()])
            { LabelFields = ["Title"], DefaultSort = "-PublishFrom", Files = true },
    ];
}
