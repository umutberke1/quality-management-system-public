using System.Linq.Expressions;
using Bu.Kys.Domain.Identity;
using Bu.Kys.Domain.Quality;
using Bu.Kys.Domain.Units;
using Microsoft.EntityFrameworkCore;

namespace Bu.Kys.Infrastructure.Persistence;

/// <summary>
/// BKYS kullanım kılavuzundaki modüllerin tabloları. Kolon adları snake_case kuralından gelir;
/// <c>create_date</c> / <c>update_date</c> gibi denetim kolonlarını DBA ekler, burada tanımlanmaz.
/// Bütün yabancı anahtarlar RESTRICT'tir: silme yerine <c>is_active = false</c> kullanılır.
/// </summary>
internal static class QualityModelConfiguration
{
    public static void Configure(ModelBuilder mb)
    {
        ConfigureLookups(mb);
        ConfigureStrategicPlan(mb);
        ConfigureInternalControl(mb);
        ConfigureProcesses(mb);
        ConfigureActivityPlans(mb);
        ConfigureRisks(mb);
        ConfigureDocuments(mb);
        ConfigureEvaluation(mb);

        ConfigureLogs(mb);

        // Kılavuz: unvan kullanıcıya bağlıdır.
        Fk<UserAccount, Title>(mb, x => x.TitleId);
        mb.Entity<Role>().Property(x => x.NameEn).HasMaxLength(120);

        // Sayısal değerler için ortak hassasiyet.
        foreach (var property in mb.Model.GetEntityTypes().SelectMany(t => t.GetProperties())
                     .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?)))
        {
            property.SetPrecision(18);
            property.SetScale(4);
        }
    }

    private static void ConfigureLookups(ModelBuilder mb)
    {
        mb.Entity<Title>().ToTable("titles").HasIndex(x => x.Name).IsUnique();
        mb.Entity<MeasurementUnit>().ToTable("measurement_units").HasIndex(x => x.Name).IsUnique();
        mb.Entity<ActivityResource>().ToTable("activity_resources").HasIndex(x => x.ShortName).IsUnique();
        mb.Entity<FindingType>().ToTable("finding_types").HasIndex(x => x.Name).IsUnique();
        mb.Entity<ImprovementArea>().ToTable("improvement_areas").HasIndex(x => x.Name).IsUnique();
        mb.Entity<EvaluationType>().ToTable("evaluation_types").HasIndex(x => x.Name).IsUnique();
        mb.Entity<QualityDocumentCode>().ToTable("quality_document_codes").HasIndex(x => x.Code).IsUnique();
        mb.Entity<DocumentType>().ToTable("document_types").HasIndex(x => x.Name).IsUnique();

        mb.Entity<Period>(e =>
        {
            e.ToTable("periods", t => t.HasCheckConstraint("ck_periods_period_type",
                "period_type IN ('ygg_kidr', 'internal_evaluation', 'internal_control')"));
            e.HasIndex(x => new { x.PeriodType, x.Name }).IsUnique();
        });

        mb.Entity<EditRestrictionWindow>().ToTable("edit_restriction_windows", t =>
        {
            t.HasCheckConstraint("ck_edit_restriction_windows_scope", "scope IN ('process', 'performance_parameter')");
            t.HasCheckConstraint("ck_edit_restriction_windows_dates", "ends_on >= starts_on");
        });

        mb.Entity<AdministrativeTarget>(e =>
        {
            e.ToTable("administrative_targets");
            e.HasIndex(x => x.Code).IsUnique();
        });
        Fk<AdministrativeTarget, AdministrativeTarget>(mb, x => x.ParentId);

        mb.Entity<Attachment>(e =>
        {
            e.ToTable("attachments");
            e.HasIndex(x => new { x.OwnerType, x.OwnerId });
        });
        Fk<Attachment, UserAccount>(mb, x => x.UploadedByUserId);

        mb.Entity<RecordRevision>(e =>
        {
            e.ToTable("record_revisions");
            e.Property(x => x.Snapshot).HasColumnType("jsonb");
            e.HasIndex(x => new { x.OwnerType, x.OwnerId, x.RevisionNo }).IsUnique();
        });
        Fk<RecordRevision, UserAccount>(mb, x => x.RevisedByUserId);

        mb.Entity<MeasurementUnit>().HasData(
            new MeasurementUnit { Id = SeedId(0x101), Name = "Adet" },
            new MeasurementUnit { Id = SeedId(0x102), Name = "Yüzde" },
            new MeasurementUnit { Id = SeedId(0x103), Name = "Gün" });

        mb.Entity<DocumentType>().HasData(
            new DocumentType { Id = SeedId(0x201), Name = "Yönetmelik" },
            new DocumentType { Id = SeedId(0x202), Name = "Yönerge" },
            new DocumentType { Id = SeedId(0x203), Name = "Prosedür" },
            new DocumentType { Id = SeedId(0x204), Name = "Politika" },
            new DocumentType { Id = SeedId(0x205), Name = "Görev Tanımı" },
            new DocumentType { Id = SeedId(0x206), Name = "Talimat" },
            new DocumentType { Id = SeedId(0x207), Name = "Form" },
            new DocumentType { Id = SeedId(0x208), Name = "Kalite El Kitabı" });

        mb.Entity<EvaluationType>().HasData(
            new EvaluationType { Id = SeedId(0x301), Name = "Öz Değerlendirme" },
            new EvaluationType { Id = SeedId(0x302), Name = "Birim İç Değerlendirme Raporu" },
            new EvaluationType { Id = SeedId(0x303), Name = "YGG Raporu" },
            new EvaluationType { Id = SeedId(0x304), Name = "Kurum İç Değerlendirme Raporu (KİDR)" });
    }

    private static void ConfigureStrategicPlan(ModelBuilder mb)
    {
        mb.Entity<StrategicPlan>().ToTable("strategic_plans", t =>
            t.HasCheckConstraint("ck_strategic_plans_years", "end_year >= start_year"));

        mb.Entity<StrategicAim>(e =>
        {
            e.ToTable("strategic_aims");
            e.HasIndex(x => new { x.StrategicPlanId, x.Code }).IsUnique();
        });
        Fk<StrategicAim, StrategicPlan>(mb, x => x.StrategicPlanId);

        mb.Entity<StrategicGoal>(e =>
        {
            e.ToTable("strategic_goals");
            e.HasIndex(x => new { x.AimId, x.Code }).IsUnique();
        });
        Fk<StrategicGoal, StrategicAim>(mb, x => x.AimId);

        mb.Entity<StrategicIndicator>(e =>
        {
            e.ToTable("strategic_indicators");
            e.HasIndex(x => new { x.GoalId, x.Code }).IsUnique();
        });
        Fk<StrategicIndicator, StrategicGoal>(mb, x => x.GoalId);

        mb.Entity<StrategicIndicatorUnit>(e =>
        {
            e.ToTable("strategic_indicator_units");
            e.HasKey(x => new { x.IndicatorId, x.UnitId });
        });
        Fk<StrategicIndicatorUnit, StrategicIndicator>(mb, x => x.IndicatorId);
        Fk<StrategicIndicatorUnit, OrganizationalUnit>(mb, x => x.UnitId);

        mb.Entity<StrategicIndicatorValue>(e =>
        {
            e.ToTable("strategic_indicator_values");
            e.HasIndex(x => new { x.IndicatorId, x.UnitId, x.Year }).IsUnique().AreNullsDistinct(false);
        });
        Fk<StrategicIndicatorValue, StrategicIndicator>(mb, x => x.IndicatorId);
        Fk<StrategicIndicatorValue, OrganizationalUnit>(mb, x => x.UnitId);
    }

    private static void ConfigureInternalControl(ModelBuilder mb)
    {
        mb.Entity<InternalControlComponent>(e =>
        {
            e.ToTable("internal_control_components");
            e.HasIndex(x => x.Code).IsUnique();
            e.HasData(
                new InternalControlComponent { Id = SeedId(0x401), Code = "KOS", Name = "Kontrol Ortamı" },
                new InternalControlComponent { Id = SeedId(0x402), Code = "RDS", Name = "Risk Değerlendirme" },
                new InternalControlComponent { Id = SeedId(0x403), Code = "KFS", Name = "Kontrol Faaliyetleri" },
                new InternalControlComponent { Id = SeedId(0x404), Code = "BİS", Name = "Bilgi ve İletişim" },
                new InternalControlComponent { Id = SeedId(0x405), Code = "İS", Name = "İzleme" });
        });

        mb.Entity<InternalControlStandard>(e =>
        {
            e.ToTable("internal_control_standards");
            e.HasIndex(x => x.Code).IsUnique();
        });
        Fk<InternalControlStandard, InternalControlComponent>(mb, x => x.ComponentId);

        mb.Entity<InternalControlSubStandard>(e =>
        {
            e.ToTable("internal_control_sub_standards");
            e.HasIndex(x => x.Code).IsUnique();
        });
        Fk<InternalControlSubStandard, InternalControlStandard>(mb, x => x.StandardId);

        mb.Entity<InternalControlAction>(e =>
        {
            e.ToTable("internal_control_actions", t => t.HasCheckConstraint("ck_internal_control_actions_status",
                "status IN ('planned', 'in_progress', 'completed')"));
            e.HasIndex(x => new { x.PeriodId, x.Code }).IsUnique().AreNullsDistinct(false);
        });
        Fk<InternalControlAction, InternalControlSubStandard>(mb, x => x.SubStandardId);
        Fk<InternalControlAction, Period>(mb, x => x.PeriodId);
        Fk<InternalControlAction, OrganizationalUnit>(mb, x => x.ResponsibleUnitId);
    }

    private static void ConfigureProcesses(ModelBuilder mb)
    {
        mb.Entity<Process>(e =>
        {
            e.ToTable("processes", t =>
            {
                t.HasCheckConstraint("ck_processes_level", "level IN ('top', 'main', 'sub')");
                t.HasCheckConstraint("ck_processes_status", "status IN ('draft', 'pending', 'approved')");
            });
            e.HasIndex(x => x.Code).IsUnique();
            e.HasIndex(x => x.ParentId);
        });
        Fk<Process, Process>(mb, x => x.ParentId);
        Fk<Process, OrganizationalUnit>(mb, x => x.OwnerUnitId);

        mb.Entity<ProcessRelation>(e =>
        {
            e.ToTable("process_relations", t => t.HasCheckConstraint("ck_process_relations_not_self",
                "source_process_id <> target_process_id"));
            e.HasIndex(x => new { x.SourceProcessId, x.TargetProcessId }).IsUnique();
        });
        Fk<ProcessRelation, Process>(mb, x => x.SourceProcessId);
        Fk<ProcessRelation, Process>(mb, x => x.TargetProcessId);

        mb.Entity<Workflow>().ToTable("workflows");
        Fk<Workflow, Process>(mb, x => x.ProcessId);

        mb.Entity<WorkflowStep>(e =>
        {
            e.ToTable("workflow_steps");
            e.HasIndex(x => new { x.WorkflowId, x.StepNo }).IsUnique();
        });
        Fk<WorkflowStep, Workflow>(mb, x => x.WorkflowId);

        mb.Entity<PerformanceParameter>(e =>
        {
            e.ToTable("performance_parameters", t => t.HasCheckConstraint("ck_performance_parameters_status",
                "status IN ('draft', 'pending', 'approved')"));
            e.HasIndex(x => new { x.ProcessId, x.UnitId });
        });
        Fk<PerformanceParameter, Process>(mb, x => x.ProcessId);
        Fk<PerformanceParameter, OrganizationalUnit>(mb, x => x.UnitId);
        Fk<PerformanceParameter, StrategicIndicator>(mb, x => x.StrategicIndicatorId);
        Fk<PerformanceParameter, MeasurementUnit>(mb, x => x.MeasurementUnitId);
        Fk<PerformanceParameter, OrganizationalUnit>(mb, x => x.ReportingUnitId);
        Fk<PerformanceParameter, UserAccount>(mb, x => x.ReportingUserId);

        mb.Entity<PerformanceParameterValue>(e =>
        {
            e.ToTable("performance_parameter_values", t => t.HasCheckConstraint("ck_performance_parameter_values_period_no",
                "period_no BETWEEN 1 AND 12"));
            e.HasIndex(x => new { x.ParameterId, x.Year, x.PeriodNo }).IsUnique();
        });
        Fk<PerformanceParameterValue, PerformanceParameter>(mb, x => x.ParameterId);
    }

    private static void ConfigureActivityPlans(ModelBuilder mb)
    {
        mb.Entity<ActivityPlanDefinition>().ToTable("activity_plan_definitions");
        Fk<ActivityPlanDefinition, Process>(mb, x => x.ProcessId);
        Fk<ActivityPlanDefinition, InternalControlStandard>(mb, x => x.InternalControlStandardId);

        mb.Entity<UnitActivity>(e =>
        {
            e.ToTable("unit_activities", t =>
            {
                t.HasCheckConstraint("ck_unit_activities_status", "status IN ('draft', 'pending', 'approved', 'rejected')");
                t.HasCheckConstraint("ck_unit_activities_dates", "ends_on IS NULL OR starts_on IS NULL OR ends_on >= starts_on");
            });
            e.HasIndex(x => new { x.UnitId, x.Year });
        });
        Fk<UnitActivity, OrganizationalUnit>(mb, x => x.UnitId);
        Fk<UnitActivity, ActivityPlanDefinition>(mb, x => x.DefinitionId);
        Fk<UnitActivity, Process>(mb, x => x.ProcessId);
        Fk<UnitActivity, StrategicGoal>(mb, x => x.StrategicGoalId);
        Fk<UnitActivity, UserAccount>(mb, x => x.ApprovedByUserId);

        mb.Entity<UnitActivityResource>(e =>
        {
            e.ToTable("unit_activity_resources");
            e.HasKey(x => new { x.ActivityId, x.ResourceId });
        });
        Fk<UnitActivityResource, UnitActivity>(mb, x => x.ActivityId);
        Fk<UnitActivityResource, ActivityResource>(mb, x => x.ResourceId);

        mb.Entity<UnitActivityMonth>(e =>
        {
            e.ToTable("unit_activity_months", t => t.HasCheckConstraint("ck_unit_activity_months_month", "month BETWEEN 1 AND 12"));
            e.HasIndex(x => new { x.ActivityId, x.Month }).IsUnique();
        });
        Fk<UnitActivityMonth, UnitActivity>(mb, x => x.ActivityId);
    }

    private static void ConfigureRisks(ModelBuilder mb)
    {
        mb.Entity<Risk>(e =>
        {
            e.ToTable("risks", t =>
            {
                t.HasCheckConstraint("ck_risks_risk_type",
                    "risk_type IN ('process', 'activity_plan', 'strategic_plan', 'administrative_target', 'performance_parameter')");
                t.HasCheckConstraint("ck_risks_status", "status IN ('not_evaluated', 'mitigated', 'not_mitigated')");
                t.HasCheckConstraint("ck_risks_impact", "impact BETWEEN 1 AND 5");
                t.HasCheckConstraint("ck_risks_probability", "probability BETWEEN 1 AND 5");
            });
            e.HasIndex(x => new { x.RiskType, x.UnitId });
        });
        Fk<Risk, OrganizationalUnit>(mb, x => x.UnitId);
        Fk<Risk, Process>(mb, x => x.ProcessId);
        Fk<Risk, UnitActivity>(mb, x => x.ActivityId);
        Fk<Risk, StrategicIndicator>(mb, x => x.StrategicIndicatorId);
        Fk<Risk, AdministrativeTarget>(mb, x => x.AdministrativeTargetId);
        Fk<Risk, PerformanceParameter>(mb, x => x.PerformanceParameterId);

        mb.Entity<RiskAction>().ToTable("risk_actions", t => t.HasCheckConstraint("ck_risk_actions_status",
            "status IN ('planned', 'in_progress', 'completed')"));
        Fk<RiskAction, Risk>(mb, x => x.RiskId);

        mb.Entity<RiskRevision>(e =>
        {
            e.ToTable("risk_revisions", t =>
            {
                t.HasCheckConstraint("ck_risk_revisions_impact", "impact BETWEEN 1 AND 5");
                t.HasCheckConstraint("ck_risk_revisions_probability", "probability BETWEEN 1 AND 5");
            });
            e.HasIndex(x => new { x.RiskId, x.RevisedOn });
        });
        Fk<RiskRevision, Risk>(mb, x => x.RiskId);
        Fk<RiskRevision, UserAccount>(mb, x => x.RevisedByUserId);
    }

    private static void ConfigureDocuments(ModelBuilder mb)
    {
        mb.Entity<QualityDocument>(e =>
        {
            e.ToTable("quality_documents", t =>
            {
                t.HasCheckConstraint("ck_quality_documents_confidentiality", "confidentiality IN ('public', 'staff', 'unit', 'confidential')");
                t.HasCheckConstraint("ck_quality_documents_status", "status IN ('draft', 'pending', 'published', 'archived')");
            });
            e.HasIndex(x => new { x.UnitId, x.Code }).IsUnique();
        });
        Fk<QualityDocument, DocumentType>(mb, x => x.DocumentTypeId);
        Fk<QualityDocument, QualityDocumentCode>(mb, x => x.QualityDocumentCodeId);
        Fk<QualityDocument, OrganizationalUnit>(mb, x => x.UnitId);

        mb.Entity<QualityDocumentVersion>(e =>
        {
            e.ToTable("quality_document_versions");
            e.HasIndex(x => new { x.DocumentId, x.VersionNo }).IsUnique();
        });
        Fk<QualityDocumentVersion, QualityDocument>(mb, x => x.DocumentId);
        Fk<QualityDocumentVersion, UserAccount>(mb, x => x.CreatedByUserId);

        mb.Entity<DocumentRequest>(e =>
        {
            e.ToTable("document_requests", t =>
            {
                t.HasCheckConstraint("ck_document_requests_request_type", "request_type IN ('new', 'revision', 'cancel')");
                t.HasCheckConstraint("ck_document_requests_status", "status IN ('draft', 'pending', 'approved', 'rejected')");
            });
            e.HasIndex(x => new { x.UnitId, x.Year });
        });
        Fk<DocumentRequest, OrganizationalUnit>(mb, x => x.UnitId);
        Fk<DocumentRequest, QualityDocument>(mb, x => x.DocumentId);
        Fk<DocumentRequest, UserAccount>(mb, x => x.RequestedByUserId);

        mb.Entity<ServiceStandard>().ToTable("service_standards");
        Fk<ServiceStandard, OrganizationalUnit>(mb, x => x.UnitId);
    }

    private static void ConfigureEvaluation(ModelBuilder mb)
    {
        mb.Entity<Stakeholder>(e =>
        {
            e.ToTable("stakeholders", t =>
            {
                t.HasCheckConstraint("ck_stakeholders_category", "category IN ('internal', 'external')");
                t.HasCheckConstraint("ck_stakeholders_priority", "priority IS NULL OR priority BETWEEN 1 AND 5");
            });
            e.HasIndex(x => x.Name).IsUnique();
        });

        mb.Entity<StakeholderRelationTable>(e =>
        {
            e.ToTable("stakeholder_relation_tables");
            e.HasIndex(x => new { x.UnitId, x.Year }).IsUnique();
        });
        Fk<StakeholderRelationTable, OrganizationalUnit>(mb, x => x.UnitId);

        mb.Entity<SurveyResult>(e =>
        {
            e.ToTable("survey_results", t => t.HasCheckConstraint("ck_survey_results_survey_type",
                "survey_type IN ('satisfaction', 'student', 'employee', 'stakeholder', 'supplier', 'event', 'employee_performance', 'leadership')"));
            e.HasIndex(x => new { x.SurveyType, x.Year });
        });
        Fk<SurveyResult, OrganizationalUnit>(mb, x => x.UnitId);

        mb.Entity<ImprovementPlan>(e =>
        {
            e.ToTable("improvement_plans", t => t.HasCheckConstraint("ck_improvement_plans_status",
                "status IN ('draft', 'pending', 'approved', 'completed')"));
            e.HasIndex(x => new { x.UnitId, x.Year });
        });
        Fk<ImprovementPlan, OrganizationalUnit>(mb, x => x.UnitId);
        Fk<ImprovementPlan, ImprovementArea>(mb, x => x.ImprovementAreaId);
        Fk<ImprovementPlan, FindingType>(mb, x => x.FindingTypeId);
        Fk<ImprovementPlan, Process>(mb, x => x.ProcessId);

        mb.Entity<ReportCall>(e =>
        {
            e.ToTable("report_calls", t => t.HasCheckConstraint("ck_report_calls_report_kind", "report_kind IN ('ygg', 'kidr')"));
            e.HasIndex(x => new { x.PeriodId, x.ReportKind }).IsUnique();
        });
        Fk<ReportCall, Period>(mb, x => x.PeriodId);

        mb.Entity<ReportCallUnit>(e =>
        {
            e.ToTable("report_call_units");
            e.HasKey(x => new { x.ReportCallId, x.UnitId });
        });
        Fk<ReportCallUnit, ReportCall>(mb, x => x.ReportCallId);
        Fk<ReportCallUnit, OrganizationalUnit>(mb, x => x.UnitId);

        mb.Entity<EvaluationReport>(e =>
        {
            e.ToTable("evaluation_reports", t => t.HasCheckConstraint("ck_evaluation_reports_approval_status",
                "approval_status IN ('draft', 'pending', 'approved', 'rejected')"));
            e.HasIndex(x => new { x.UnitId, x.Year });
        });
        Fk<EvaluationReport, EvaluationType>(mb, x => x.EvaluationTypeId);
        Fk<EvaluationReport, Period>(mb, x => x.PeriodId);
        Fk<EvaluationReport, ReportCall>(mb, x => x.ReportCallId);
        Fk<EvaluationReport, OrganizationalUnit>(mb, x => x.UnitId);
        Fk<EvaluationReport, UserAccount>(mb, x => x.UploadedByUserId);

        mb.Entity<EvaluationCommitteeMember>(e =>
        {
            e.ToTable("evaluation_committee_members", t => t.HasCheckConstraint("ck_evaluation_committee_members_approval_status",
                "approval_status IN ('draft', 'pending', 'approved', 'rejected')"));
            e.HasIndex(x => new { x.UnitId, x.PeriodId, x.UserId }).IsUnique();
        });
        Fk<EvaluationCommitteeMember, OrganizationalUnit>(mb, x => x.UnitId);
        Fk<EvaluationCommitteeMember, Period>(mb, x => x.PeriodId);
        Fk<EvaluationCommitteeMember, UserAccount>(mb, x => x.UserId);

        mb.Entity<Announcement>(e =>
        {
            e.ToTable("announcements", t =>
            {
                t.HasCheckConstraint("ck_announcements_importance", "importance IN ('low', 'important', 'very_important')");
                t.HasCheckConstraint("ck_announcements_dates", "publish_until IS NULL OR publish_until >= publish_from");
            });
            e.HasIndex(x => x.PublishFrom);
        });
        Fk<Announcement, UserAccount>(mb, x => x.CreatedByUserId);

        mb.Entity<AnnouncementRole>(e =>
        {
            e.ToTable("announcement_roles");
            e.HasKey(x => new { x.AnnouncementId, x.RoleId });
        });
        Fk<AnnouncementRole, Announcement>(mb, x => x.AnnouncementId);
        Fk<AnnouncementRole, Role>(mb, x => x.RoleId);
    }

    private static void ConfigureLogs(ModelBuilder mb)
    {
        mb.Entity<ApprovalLog>(e =>
        {
            e.ToTable("approval_logs", t => t.HasCheckConstraint("ck_approval_logs_action", "action IN ('submit', 'approve', 'reject')"));
            e.HasIndex(x => new { x.ResourceKey, x.RecordId });
        });
        Fk<ApprovalLog, UserAccount>(mb, x => x.UserId);

        mb.Entity<ActivityLog>(e =>
        {
            e.ToTable("activity_logs");
            e.HasIndex(x => x.CreatedAtUtc);
            e.HasIndex(x => new { x.ResourceKey, x.RecordId });
        });
        Fk<ActivityLog, UserAccount>(mb, x => x.UserId);
        Fk<ActivityLog, OrganizationalUnit>(mb, x => x.UnitId);

        mb.Entity<LoginRecord>(e =>
        {
            e.ToTable("login_records");
            e.HasIndex(x => x.CreatedAtUtc);
            e.HasIndex(x => x.UserId);
        });
        Fk<LoginRecord, UserAccount>(mb, x => x.UserId);

        mb.Entity<ReportChecklistItem>(e =>
        {
            e.ToTable("report_checklist_items");
            e.HasIndex(x => new { x.UnitId, x.Year });
        });
        Fk<ReportChecklistItem, OrganizationalUnit>(mb, x => x.UnitId);

        mb.Entity<AdministrativeTargetValue>(e =>
        {
            e.ToTable("administrative_target_values");
            e.HasIndex(x => new { x.TargetId, x.UnitId, x.Year }).IsUnique();
        });
        Fk<AdministrativeTargetValue, AdministrativeTarget>(mb, x => x.TargetId);
        Fk<AdministrativeTargetValue, OrganizationalUnit>(mb, x => x.UnitId);

        mb.Entity<AnnouncementRead>(e =>
        {
            e.ToTable("announcement_reads");
            e.HasKey(x => new { x.AnnouncementId, x.UserId });
        });
        Fk<AnnouncementRead, Announcement>(mb, x => x.AnnouncementId);
        Fk<AnnouncementRead, UserAccount>(mb, x => x.UserId);
    }

    /// <summary>Gezinme özelliği olmadan, RESTRICT davranışlı yabancı anahtar.</summary>
    private static void Fk<TDependent, TPrincipal>(ModelBuilder mb, Expression<Func<TDependent, object?>> foreignKey)
        where TDependent : class
        where TPrincipal : class
        => mb.Entity<TDependent>().HasOne<TPrincipal>().WithMany().HasForeignKey(foreignKey).OnDelete(DeleteBehavior.Restrict);

    /// <summary>Başlangıç verileri için sabit kimlik (migration'lar arasında değişmemesi için).</summary>
    private static Guid SeedId(int n) => Guid.Parse($"00000000-0000-0000-0001-{n:x12}");
}
