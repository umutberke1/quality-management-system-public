using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Bu.Kys.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddIdentityAndQualityModules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "category",
                schema: "belek_quality_assurance",
                table: "units",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "activity_resources",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    short_name = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_activity_resources", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "administrative_targets",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    parent_id = table.Column<Guid>(type: "uuid", nullable: true),
                    code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    name = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_administrative_targets", x => x.id);
                    table.ForeignKey(
                        name: "fk_administrative_targets_administrative_targets_parent_id",
                        column: x => x.parent_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "administrative_targets",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "document_types",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_document_types", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "edit_restriction_windows",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    scope = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    starts_on = table.Column<DateOnly>(type: "date", nullable: false),
                    ends_on = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_edit_restriction_windows", x => x.id);
                    table.CheckConstraint("ck_edit_restriction_windows_dates", "ends_on >= starts_on");
                    table.CheckConstraint("ck_edit_restriction_windows_scope", "scope IN ('process', 'performance_parameter')");
                });

            migrationBuilder.CreateTable(
                name: "evaluation_types",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_evaluation_types", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "finding_types",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_finding_types", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "improvement_areas",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_improvement_areas", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "internal_control_components",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_internal_control_components", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "measurement_units",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_measurement_units", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "periods",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    period_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    year = table.Column<int>(type: "integer", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_periods", x => x.id);
                    table.CheckConstraint("ck_periods_period_type", "period_type IN ('ygg_kidr', 'internal_evaluation', 'internal_control')");
                });

            migrationBuilder.CreateTable(
                name: "permissions",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_permissions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "processes",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    parent_id = table.Column<Guid>(type: "uuid", nullable: true),
                    level = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    name = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    purpose = table.Column<string>(type: "text", nullable: true),
                    scope = table.Column<string>(type: "text", nullable: true),
                    inputs = table.Column<string>(type: "text", nullable: true),
                    outputs = table.Column<string>(type: "text", nullable: true),
                    owner_unit_id = table.Column<Guid>(type: "uuid", nullable: true),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_processes", x => x.id);
                    table.CheckConstraint("ck_processes_level", "level IN ('top', 'main', 'sub')");
                    table.CheckConstraint("ck_processes_status", "status IN ('draft', 'pending', 'approved')");
                    table.ForeignKey(
                        name: "fk_processes_processes_parent_id",
                        column: x => x.parent_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "processes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_processes_units_owner_unit_id",
                        column: x => x.owner_unit_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "units",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "quality_document_codes",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_quality_document_codes", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "report_checklist_items",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    unit_id = table.Column<Guid>(type: "uuid", nullable: false),
                    year = table.Column<int>(type: "integer", nullable: false),
                    item = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    is_completed = table.Column<bool>(type: "boolean", nullable: false),
                    note = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_report_checklist_items", x => x.id);
                    table.ForeignKey(
                        name: "fk_report_checklist_items_units_unit_id",
                        column: x => x.unit_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "units",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "roles",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    name_en = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_roles", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "service_standards",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    unit_id = table.Column<Guid>(type: "uuid", nullable: false),
                    service_name = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    legal_basis = table.Column<string>(type: "text", nullable: true),
                    required_documents = table.Column<string>(type: "text", nullable: true),
                    completion_time = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_service_standards", x => x.id);
                    table.ForeignKey(
                        name: "fk_service_standards_units_unit_id",
                        column: x => x.unit_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "units",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "stakeholder_relation_tables",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    unit_id = table.Column<Guid>(type: "uuid", nullable: false),
                    year = table.Column<int>(type: "integer", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_stakeholder_relation_tables", x => x.id);
                    table.ForeignKey(
                        name: "fk_stakeholder_relation_tables_units_unit_id",
                        column: x => x.unit_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "units",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "stakeholders",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    category = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    priority = table.Column<short>(type: "smallint", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_stakeholders", x => x.id);
                    table.CheckConstraint("ck_stakeholders_category", "category IN ('internal', 'external')");
                    table.CheckConstraint("ck_stakeholders_priority", "priority IS NULL OR priority BETWEEN 1 AND 5");
                });

            migrationBuilder.CreateTable(
                name: "strategic_plans",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    start_year = table.Column<int>(type: "integer", nullable: false),
                    end_year = table.Column<int>(type: "integer", nullable: false),
                    mission = table.Column<string>(type: "text", nullable: true),
                    vision = table.Column<string>(type: "text", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_strategic_plans", x => x.id);
                    table.CheckConstraint("ck_strategic_plans_years", "end_year >= start_year");
                });

            migrationBuilder.CreateTable(
                name: "survey_results",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    survey_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    unit_id = table.Column<Guid>(type: "uuid", nullable: true),
                    year = table.Column<int>(type: "integer", nullable: false),
                    title = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    participant_count = table.Column<int>(type: "integer", nullable: true),
                    score = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: true),
                    notes = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_survey_results", x => x.id);
                    table.CheckConstraint("ck_survey_results_survey_type", "survey_type IN ('satisfaction', 'student', 'employee', 'stakeholder', 'supplier', 'event', 'employee_performance', 'leadership')");
                    table.ForeignKey(
                        name: "fk_survey_results_units_unit_id",
                        column: x => x.unit_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "units",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "titles",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_titles", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "administrative_target_values",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    target_id = table.Column<Guid>(type: "uuid", nullable: false),
                    unit_id = table.Column<Guid>(type: "uuid", nullable: false),
                    year = table.Column<int>(type: "integer", nullable: false),
                    target_value = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: true),
                    actual_value = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_administrative_target_values", x => x.id);
                    table.ForeignKey(
                        name: "fk_administrative_target_values_administrative_targets_target_",
                        column: x => x.target_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "administrative_targets",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_administrative_target_values_units_unit_id",
                        column: x => x.unit_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "units",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "internal_control_standards",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    component_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    name = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_internal_control_standards", x => x.id);
                    table.ForeignKey(
                        name: "fk_internal_control_standards_internal_control_components_comp",
                        column: x => x.component_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "internal_control_components",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "report_calls",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    period_id = table.Column<Guid>(type: "uuid", nullable: false),
                    report_kind = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_report_calls", x => x.id);
                    table.CheckConstraint("ck_report_calls_report_kind", "report_kind IN ('ygg', 'kidr')");
                    table.ForeignKey(
                        name: "fk_report_calls_periods_period_id",
                        column: x => x.period_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "periods",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "improvement_plans",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    unit_id = table.Column<Guid>(type: "uuid", nullable: false),
                    improvement_area_id = table.Column<Guid>(type: "uuid", nullable: true),
                    finding_type_id = table.Column<Guid>(type: "uuid", nullable: true),
                    process_id = table.Column<Guid>(type: "uuid", nullable: true),
                    year = table.Column<int>(type: "integer", nullable: false),
                    finding = table.Column<string>(type: "text", nullable: false),
                    planned_improvement = table.Column<string>(type: "text", nullable: false),
                    responsible = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: true),
                    starts_on = table.Column<DateOnly>(type: "date", nullable: true),
                    ends_on = table.Column<DateOnly>(type: "date", nullable: true),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_improvement_plans", x => x.id);
                    table.CheckConstraint("ck_improvement_plans_status", "status IN ('draft', 'pending', 'approved', 'completed')");
                    table.ForeignKey(
                        name: "fk_improvement_plans_finding_types_finding_type_id",
                        column: x => x.finding_type_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "finding_types",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_improvement_plans_improvement_areas_improvement_area_id",
                        column: x => x.improvement_area_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "improvement_areas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_improvement_plans_processes_process_id",
                        column: x => x.process_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "processes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_improvement_plans_units_unit_id",
                        column: x => x.unit_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "units",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "process_relations",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    source_process_id = table.Column<Guid>(type: "uuid", nullable: false),
                    target_process_id = table.Column<Guid>(type: "uuid", nullable: false),
                    description = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_process_relations", x => x.id);
                    table.CheckConstraint("ck_process_relations_not_self", "source_process_id <> target_process_id");
                    table.ForeignKey(
                        name: "fk_process_relations_processes_source_process_id",
                        column: x => x.source_process_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "processes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_process_relations_processes_target_process_id",
                        column: x => x.target_process_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "processes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "workflows",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    process_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_workflows", x => x.id);
                    table.ForeignKey(
                        name: "fk_workflows_processes_process_id",
                        column: x => x.process_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "processes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "quality_documents",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    document_type_id = table.Column<Guid>(type: "uuid", nullable: false),
                    quality_document_code_id = table.Column<Guid>(type: "uuid", nullable: true),
                    unit_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    name = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    confidentiality = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    current_version_no = table.Column<int>(type: "integer", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_quality_documents", x => x.id);
                    table.CheckConstraint("ck_quality_documents_confidentiality", "confidentiality IN ('public', 'staff', 'unit', 'confidential')");
                    table.CheckConstraint("ck_quality_documents_status", "status IN ('draft', 'pending', 'published', 'archived')");
                    table.ForeignKey(
                        name: "fk_quality_documents_document_types_document_type_id",
                        column: x => x.document_type_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "document_types",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_quality_documents_quality_document_codes_quality_document_c",
                        column: x => x.quality_document_code_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "quality_document_codes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_quality_documents_units_unit_id",
                        column: x => x.unit_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "units",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "role_permissions",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    role_id = table.Column<Guid>(type: "uuid", nullable: false),
                    permission_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_role_permissions", x => new { x.role_id, x.permission_id });
                    table.ForeignKey(
                        name: "fk_role_permissions_permissions_permission_id",
                        column: x => x.permission_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "permissions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_role_permissions_roles_role_id",
                        column: x => x.role_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "roles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "strategic_aims",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    strategic_plan_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    name = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_strategic_aims", x => x.id);
                    table.ForeignKey(
                        name: "fk_strategic_aims_strategic_plans_strategic_plan_id",
                        column: x => x.strategic_plan_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "strategic_plans",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "users",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    username = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    email = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    full_name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    password_hash = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    title_id = table.Column<Guid>(type: "uuid", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    last_login_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_users", x => x.id);
                    table.ForeignKey(
                        name: "fk_users_titles_title_id",
                        column: x => x.title_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "titles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "activity_plan_definitions",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    process_id = table.Column<Guid>(type: "uuid", nullable: true),
                    internal_control_standard_id = table.Column<Guid>(type: "uuid", nullable: true),
                    action_plan_code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_activity_plan_definitions", x => x.id);
                    table.ForeignKey(
                        name: "fk_activity_plan_definitions_internal_control_standards_intern",
                        column: x => x.internal_control_standard_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "internal_control_standards",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_activity_plan_definitions_processes_process_id",
                        column: x => x.process_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "processes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "internal_control_sub_standards",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    standard_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    requirement = table.Column<string>(type: "text", nullable: false),
                    current_status = table.Column<string>(type: "text", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_internal_control_sub_standards", x => x.id);
                    table.ForeignKey(
                        name: "fk_internal_control_sub_standards_internal_control_standards_s",
                        column: x => x.standard_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "internal_control_standards",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "report_call_units",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    report_call_id = table.Column<Guid>(type: "uuid", nullable: false),
                    unit_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_report_call_units", x => new { x.report_call_id, x.unit_id });
                    table.ForeignKey(
                        name: "fk_report_call_units_report_calls_report_call_id",
                        column: x => x.report_call_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "report_calls",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_report_call_units_units_unit_id",
                        column: x => x.unit_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "units",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "workflow_steps",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    workflow_id = table.Column<Guid>(type: "uuid", nullable: false),
                    step_no = table.Column<int>(type: "integer", nullable: false),
                    description = table.Column<string>(type: "text", nullable: false),
                    responsible = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_workflow_steps", x => x.id);
                    table.ForeignKey(
                        name: "fk_workflow_steps_workflows_workflow_id",
                        column: x => x.workflow_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "workflows",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "strategic_goals",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    aim_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    name = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_strategic_goals", x => x.id);
                    table.ForeignKey(
                        name: "fk_strategic_goals_strategic_aims_aim_id",
                        column: x => x.aim_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "strategic_aims",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "activity_logs",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    resource_key = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    record_id = table.Column<Guid>(type: "uuid", nullable: false),
                    action = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    summary = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    unit_id = table.Column<Guid>(type: "uuid", nullable: true),
                    user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_activity_logs", x => x.id);
                    table.ForeignKey(
                        name: "fk_activity_logs_units_unit_id",
                        column: x => x.unit_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "units",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_activity_logs_users_user_id",
                        column: x => x.user_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "announcements",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    title = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    content = table.Column<string>(type: "text", nullable: false),
                    importance = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    publish_from = table.Column<DateOnly>(type: "date", nullable: false),
                    publish_until = table.Column<DateOnly>(type: "date", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_announcements", x => x.id);
                    table.CheckConstraint("ck_announcements_dates", "publish_until IS NULL OR publish_until >= publish_from");
                    table.CheckConstraint("ck_announcements_importance", "importance IN ('low', 'important', 'very_important')");
                    table.ForeignKey(
                        name: "fk_announcements_users_created_by_user_id",
                        column: x => x.created_by_user_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "approval_logs",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    resource_key = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    record_id = table.Column<Guid>(type: "uuid", nullable: false),
                    action = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    note = table.Column<string>(type: "text", nullable: true),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_approval_logs", x => x.id);
                    table.CheckConstraint("ck_approval_logs_action", "action IN ('submit', 'approve', 'reject')");
                    table.ForeignKey(
                        name: "fk_approval_logs_users_user_id",
                        column: x => x.user_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "attachments",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    owner_type = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    owner_id = table.Column<Guid>(type: "uuid", nullable: false),
                    file_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    storage_path = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    content_type = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    size_bytes = table.Column<long>(type: "bigint", nullable: false),
                    uploaded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    uploaded_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_attachments", x => x.id);
                    table.ForeignKey(
                        name: "fk_attachments_users_uploaded_by_user_id",
                        column: x => x.uploaded_by_user_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "document_requests",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    unit_id = table.Column<Guid>(type: "uuid", nullable: false),
                    year = table.Column<int>(type: "integer", nullable: false),
                    request_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    document_id = table.Column<Guid>(type: "uuid", nullable: true),
                    title = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    requested_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_document_requests", x => x.id);
                    table.CheckConstraint("ck_document_requests_request_type", "request_type IN ('new', 'revision', 'cancel')");
                    table.CheckConstraint("ck_document_requests_status", "status IN ('draft', 'pending', 'approved', 'rejected')");
                    table.ForeignKey(
                        name: "fk_document_requests_quality_documents_document_id",
                        column: x => x.document_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "quality_documents",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_document_requests_units_unit_id",
                        column: x => x.unit_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "units",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_document_requests_users_requested_by_user_id",
                        column: x => x.requested_by_user_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "evaluation_committee_members",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    unit_id = table.Column<Guid>(type: "uuid", nullable: false),
                    period_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    approval_status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_evaluation_committee_members", x => x.id);
                    table.CheckConstraint("ck_evaluation_committee_members_approval_status", "approval_status IN ('draft', 'pending', 'approved', 'rejected')");
                    table.ForeignKey(
                        name: "fk_evaluation_committee_members_periods_period_id",
                        column: x => x.period_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "periods",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_evaluation_committee_members_units_unit_id",
                        column: x => x.unit_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "units",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_evaluation_committee_members_users_user_id",
                        column: x => x.user_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "evaluation_reports",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    evaluation_type_id = table.Column<Guid>(type: "uuid", nullable: false),
                    period_id = table.Column<Guid>(type: "uuid", nullable: true),
                    report_call_id = table.Column<Guid>(type: "uuid", nullable: true),
                    unit_id = table.Column<Guid>(type: "uuid", nullable: false),
                    year = table.Column<int>(type: "integer", nullable: false),
                    title = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    approval_status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    uploaded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_evaluation_reports", x => x.id);
                    table.CheckConstraint("ck_evaluation_reports_approval_status", "approval_status IN ('draft', 'pending', 'approved', 'rejected')");
                    table.ForeignKey(
                        name: "fk_evaluation_reports_evaluation_types_evaluation_type_id",
                        column: x => x.evaluation_type_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "evaluation_types",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_evaluation_reports_periods_period_id",
                        column: x => x.period_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "periods",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_evaluation_reports_report_calls_report_call_id",
                        column: x => x.report_call_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "report_calls",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_evaluation_reports_units_unit_id",
                        column: x => x.unit_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "units",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_evaluation_reports_users_uploaded_by_user_id",
                        column: x => x.uploaded_by_user_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "login_records",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    is_succeeded = table.Column<bool>(type: "boolean", nullable: false),
                    created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_login_records", x => x.id);
                    table.ForeignKey(
                        name: "fk_login_records_users_user_id",
                        column: x => x.user_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "quality_document_versions",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    document_id = table.Column<Guid>(type: "uuid", nullable: false),
                    version_no = table.Column<int>(type: "integer", nullable: false),
                    revision_date = table.Column<DateOnly>(type: "date", nullable: false),
                    change_description = table.Column<string>(type: "text", nullable: true),
                    storage_path = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_quality_document_versions", x => x.id);
                    table.ForeignKey(
                        name: "fk_quality_document_versions_quality_documents_document_id",
                        column: x => x.document_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "quality_documents",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_quality_document_versions_users_created_by_user_id",
                        column: x => x.created_by_user_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "record_revisions",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    owner_type = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    owner_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revision_no = table.Column<int>(type: "integer", nullable: false),
                    summary = table.Column<string>(type: "text", nullable: true),
                    snapshot = table.Column<string>(type: "jsonb", nullable: true),
                    revised_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    revised_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_record_revisions", x => x.id);
                    table.ForeignKey(
                        name: "fk_record_revisions_users_revised_by_user_id",
                        column: x => x.revised_by_user_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "user_roles",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    role_id = table.Column<Guid>(type: "uuid", nullable: false),
                    unit_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_roles", x => x.id);
                    table.ForeignKey(
                        name: "fk_user_roles_roles_role_id",
                        column: x => x.role_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "roles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_user_roles_units_unit_id",
                        column: x => x.unit_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "units",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_user_roles_users_user_id",
                        column: x => x.user_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "user_sessions",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    token_hash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    expires_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    revoked_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_sessions", x => x.id);
                    table.ForeignKey(
                        name: "fk_user_sessions_users_user_id",
                        column: x => x.user_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "internal_control_actions",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    sub_standard_id = table.Column<Guid>(type: "uuid", nullable: false),
                    period_id = table.Column<Guid>(type: "uuid", nullable: true),
                    code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    planned_action = table.Column<string>(type: "text", nullable: false),
                    responsible_unit_id = table.Column<Guid>(type: "uuid", nullable: true),
                    collaborating_units = table.Column<string>(type: "text", nullable: true),
                    expected_output = table.Column<string>(type: "text", nullable: true),
                    due_date = table.Column<DateOnly>(type: "date", nullable: true),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    realization_note = table.Column<string>(type: "text", nullable: true),
                    completed_on = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_internal_control_actions", x => x.id);
                    table.CheckConstraint("ck_internal_control_actions_status", "status IN ('planned', 'in_progress', 'completed')");
                    table.ForeignKey(
                        name: "fk_internal_control_actions_internal_control_sub_standards_sub",
                        column: x => x.sub_standard_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "internal_control_sub_standards",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_internal_control_actions_periods_period_id",
                        column: x => x.period_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "periods",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_internal_control_actions_units_responsible_unit_id",
                        column: x => x.responsible_unit_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "units",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "strategic_indicators",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    goal_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    name = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    impact_on_goal = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: true),
                    monitoring_frequency = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    reporting_frequency = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    baseline_value = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_strategic_indicators", x => x.id);
                    table.ForeignKey(
                        name: "fk_strategic_indicators_strategic_goals_goal_id",
                        column: x => x.goal_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "strategic_goals",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "unit_activities",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    unit_id = table.Column<Guid>(type: "uuid", nullable: false),
                    definition_id = table.Column<Guid>(type: "uuid", nullable: false),
                    process_id = table.Column<Guid>(type: "uuid", nullable: true),
                    strategic_goal_id = table.Column<Guid>(type: "uuid", nullable: true),
                    year = table.Column<int>(type: "integer", nullable: false),
                    description = table.Column<string>(type: "text", nullable: false),
                    responsible_person = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: true),
                    starts_on = table.Column<DateOnly>(type: "date", nullable: true),
                    ends_on = table.Column<DateOnly>(type: "date", nullable: true),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    approved_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    approved_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_unit_activities", x => x.id);
                    table.CheckConstraint("ck_unit_activities_dates", "ends_on IS NULL OR starts_on IS NULL OR ends_on >= starts_on");
                    table.CheckConstraint("ck_unit_activities_status", "status IN ('draft', 'pending', 'approved', 'rejected')");
                    table.ForeignKey(
                        name: "fk_unit_activities_activity_plan_definitions_definition_id",
                        column: x => x.definition_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "activity_plan_definitions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_unit_activities_processes_process_id",
                        column: x => x.process_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "processes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_unit_activities_strategic_goals_strategic_goal_id",
                        column: x => x.strategic_goal_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "strategic_goals",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_unit_activities_units_unit_id",
                        column: x => x.unit_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "units",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_unit_activities_users_approved_by_user_id",
                        column: x => x.approved_by_user_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "announcement_reads",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    announcement_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    read_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_announcement_reads", x => new { x.announcement_id, x.user_id });
                    table.ForeignKey(
                        name: "fk_announcement_reads_announcements_announcement_id",
                        column: x => x.announcement_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "announcements",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_announcement_reads_users_user_id",
                        column: x => x.user_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "announcement_roles",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    announcement_id = table.Column<Guid>(type: "uuid", nullable: false),
                    role_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_announcement_roles", x => new { x.announcement_id, x.role_id });
                    table.ForeignKey(
                        name: "fk_announcement_roles_announcements_announcement_id",
                        column: x => x.announcement_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "announcements",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_announcement_roles_roles_role_id",
                        column: x => x.role_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "roles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "performance_parameters",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    process_id = table.Column<Guid>(type: "uuid", nullable: false),
                    unit_id = table.Column<Guid>(type: "uuid", nullable: false),
                    strategic_indicator_id = table.Column<Guid>(type: "uuid", nullable: true),
                    name = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    measurement_unit_id = table.Column<Guid>(type: "uuid", nullable: true),
                    weight = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: true),
                    measurement_method = table.Column<string>(type: "text", nullable: true),
                    measurement_frequency = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    target_frequency = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    reporting_unit_id = table.Column<Guid>(type: "uuid", nullable: true),
                    reporting_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    evaluation_method = table.Column<string>(type: "text", nullable: true),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_performance_parameters", x => x.id);
                    table.CheckConstraint("ck_performance_parameters_status", "status IN ('draft', 'pending', 'approved')");
                    table.ForeignKey(
                        name: "fk_performance_parameters_measurement_units_measurement_unit_id",
                        column: x => x.measurement_unit_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "measurement_units",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_performance_parameters_processes_process_id",
                        column: x => x.process_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "processes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_performance_parameters_strategic_indicators_strategic_indic",
                        column: x => x.strategic_indicator_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "strategic_indicators",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_performance_parameters_units_reporting_unit_id",
                        column: x => x.reporting_unit_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "units",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_performance_parameters_units_unit_id",
                        column: x => x.unit_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "units",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_performance_parameters_users_reporting_user_id",
                        column: x => x.reporting_user_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "strategic_indicator_units",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    indicator_id = table.Column<Guid>(type: "uuid", nullable: false),
                    unit_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_strategic_indicator_units", x => new { x.indicator_id, x.unit_id });
                    table.ForeignKey(
                        name: "fk_strategic_indicator_units_strategic_indicators_indicator_id",
                        column: x => x.indicator_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "strategic_indicators",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_strategic_indicator_units_units_unit_id",
                        column: x => x.unit_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "units",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "strategic_indicator_values",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    indicator_id = table.Column<Guid>(type: "uuid", nullable: false),
                    unit_id = table.Column<Guid>(type: "uuid", nullable: true),
                    year = table.Column<int>(type: "integer", nullable: false),
                    target_value = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: true),
                    actual_value = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_strategic_indicator_values", x => x.id);
                    table.ForeignKey(
                        name: "fk_strategic_indicator_values_strategic_indicators_indicator_id",
                        column: x => x.indicator_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "strategic_indicators",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_strategic_indicator_values_units_unit_id",
                        column: x => x.unit_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "units",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "unit_activity_months",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    activity_id = table.Column<Guid>(type: "uuid", nullable: false),
                    month = table.Column<int>(type: "integer", nullable: false),
                    is_planned = table.Column<bool>(type: "boolean", nullable: false),
                    is_realized = table.Column<bool>(type: "boolean", nullable: false),
                    realization_note = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_unit_activity_months", x => x.id);
                    table.CheckConstraint("ck_unit_activity_months_month", "month BETWEEN 1 AND 12");
                    table.ForeignKey(
                        name: "fk_unit_activity_months_unit_activities_activity_id",
                        column: x => x.activity_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "unit_activities",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "unit_activity_resources",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    activity_id = table.Column<Guid>(type: "uuid", nullable: false),
                    resource_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_unit_activity_resources", x => new { x.activity_id, x.resource_id });
                    table.ForeignKey(
                        name: "fk_unit_activity_resources_activity_resources_resource_id",
                        column: x => x.resource_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "activity_resources",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_unit_activity_resources_unit_activities_activity_id",
                        column: x => x.activity_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "unit_activities",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "performance_parameter_values",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    parameter_id = table.Column<Guid>(type: "uuid", nullable: false),
                    year = table.Column<int>(type: "integer", nullable: false),
                    period_no = table.Column<int>(type: "integer", nullable: false),
                    target_value = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: true),
                    actual_value = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: true),
                    note = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_performance_parameter_values", x => x.id);
                    table.CheckConstraint("ck_performance_parameter_values_period_no", "period_no BETWEEN 1 AND 12");
                    table.ForeignKey(
                        name: "fk_performance_parameter_values_performance_parameters_paramet",
                        column: x => x.parameter_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "performance_parameters",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "risks",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    risk_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    unit_id = table.Column<Guid>(type: "uuid", nullable: false),
                    process_id = table.Column<Guid>(type: "uuid", nullable: true),
                    activity_id = table.Column<Guid>(type: "uuid", nullable: true),
                    strategic_indicator_id = table.Column<Guid>(type: "uuid", nullable: true),
                    administrative_target_id = table.Column<Guid>(type: "uuid", nullable: true),
                    performance_parameter_id = table.Column<Guid>(type: "uuid", nullable: true),
                    description = table.Column<string>(type: "text", nullable: false),
                    causes = table.Column<string>(type: "text", nullable: true),
                    consequences = table.Column<string>(type: "text", nullable: true),
                    evaluation_responsible = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: true),
                    starts_on = table.Column<DateOnly>(type: "date", nullable: true),
                    ends_on = table.Column<DateOnly>(type: "date", nullable: true),
                    impact = table.Column<short>(type: "smallint", nullable: false),
                    probability = table.Column<short>(type: "smallint", nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_risks", x => x.id);
                    table.CheckConstraint("ck_risks_impact", "impact BETWEEN 1 AND 5");
                    table.CheckConstraint("ck_risks_probability", "probability BETWEEN 1 AND 5");
                    table.CheckConstraint("ck_risks_risk_type", "risk_type IN ('process', 'activity_plan', 'strategic_plan', 'administrative_target', 'performance_parameter')");
                    table.CheckConstraint("ck_risks_status", "status IN ('not_evaluated', 'mitigated', 'not_mitigated')");
                    table.ForeignKey(
                        name: "fk_risks_administrative_targets_administrative_target_id",
                        column: x => x.administrative_target_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "administrative_targets",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_risks_performance_parameters_performance_parameter_id",
                        column: x => x.performance_parameter_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "performance_parameters",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_risks_processes_process_id",
                        column: x => x.process_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "processes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_risks_strategic_indicators_strategic_indicator_id",
                        column: x => x.strategic_indicator_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "strategic_indicators",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_risks_unit_activities_activity_id",
                        column: x => x.activity_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "unit_activities",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_risks_units_unit_id",
                        column: x => x.unit_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "units",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "risk_actions",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    risk_id = table.Column<Guid>(type: "uuid", nullable: false),
                    description = table.Column<string>(type: "text", nullable: false),
                    responsible = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: true),
                    due_date = table.Column<DateOnly>(type: "date", nullable: true),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    started_on = table.Column<DateOnly>(type: "date", nullable: true),
                    finished_on = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_risk_actions", x => x.id);
                    table.CheckConstraint("ck_risk_actions_status", "status IN ('planned', 'in_progress', 'completed')");
                    table.ForeignKey(
                        name: "fk_risk_actions_risks_risk_id",
                        column: x => x.risk_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "risks",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "risk_revisions",
                schema: "belek_quality_assurance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    risk_id = table.Column<Guid>(type: "uuid", nullable: false),
                    revised_on = table.Column<DateOnly>(type: "date", nullable: false),
                    impact = table.Column<short>(type: "smallint", nullable: false),
                    probability = table.Column<short>(type: "smallint", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    revised_by_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_risk_revisions", x => x.id);
                    table.CheckConstraint("ck_risk_revisions_impact", "impact BETWEEN 1 AND 5");
                    table.CheckConstraint("ck_risk_revisions_probability", "probability BETWEEN 1 AND 5");
                    table.ForeignKey(
                        name: "fk_risk_revisions_risks_risk_id",
                        column: x => x.risk_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "risks",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_risk_revisions_users_revised_by_user_id",
                        column: x => x.revised_by_user_id,
                        principalSchema: "belek_quality_assurance",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                schema: "belek_quality_assurance",
                table: "document_types",
                columns: new[] { "id", "is_active", "name" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0001-000000000201"), true, "Yönetmelik" },
                    { new Guid("00000000-0000-0000-0001-000000000202"), true, "Yönerge" },
                    { new Guid("00000000-0000-0000-0001-000000000203"), true, "Prosedür" },
                    { new Guid("00000000-0000-0000-0001-000000000204"), true, "Politika" },
                    { new Guid("00000000-0000-0000-0001-000000000205"), true, "Görev Tanımı" },
                    { new Guid("00000000-0000-0000-0001-000000000206"), true, "Talimat" },
                    { new Guid("00000000-0000-0000-0001-000000000207"), true, "Form" },
                    { new Guid("00000000-0000-0000-0001-000000000208"), true, "Kalite El Kitabı" }
                });

            migrationBuilder.InsertData(
                schema: "belek_quality_assurance",
                table: "evaluation_types",
                columns: new[] { "id", "description", "is_active", "name" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0001-000000000301"), null, true, "Öz Değerlendirme" },
                    { new Guid("00000000-0000-0000-0001-000000000302"), null, true, "Birim İç Değerlendirme Raporu" },
                    { new Guid("00000000-0000-0000-0001-000000000303"), null, true, "YGG Raporu" },
                    { new Guid("00000000-0000-0000-0001-000000000304"), null, true, "Kurum İç Değerlendirme Raporu (KİDR)" }
                });

            migrationBuilder.InsertData(
                schema: "belek_quality_assurance",
                table: "internal_control_components",
                columns: new[] { "id", "code", "name" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0001-000000000401"), "KOS", "Kontrol Ortamı" },
                    { new Guid("00000000-0000-0000-0001-000000000402"), "RDS", "Risk Değerlendirme" },
                    { new Guid("00000000-0000-0000-0001-000000000403"), "KFS", "Kontrol Faaliyetleri" },
                    { new Guid("00000000-0000-0000-0001-000000000404"), "BİS", "Bilgi ve İletişim" },
                    { new Guid("00000000-0000-0000-0001-000000000405"), "İS", "İzleme" }
                });

            migrationBuilder.InsertData(
                schema: "belek_quality_assurance",
                table: "measurement_units",
                columns: new[] { "id", "is_active", "name" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0001-000000000101"), true, "Adet" },
                    { new Guid("00000000-0000-0000-0001-000000000102"), true, "Yüzde" },
                    { new Guid("00000000-0000-0000-0001-000000000103"), true, "Gün" }
                });

            migrationBuilder.InsertData(
                schema: "belek_quality_assurance",
                table: "permissions",
                columns: new[] { "id", "code", "name" },
                values: new object[,]
                {
                    { new Guid("20000000-0000-0000-0000-000000000001"), "units.manage", "Birim yönetimi" },
                    { new Guid("20000000-0000-0000-0000-000000000002"), "users.manage", "Kullanıcı ve yetki yönetimi" },
                    { new Guid("20000000-0000-0000-0000-000000000003"), "records.approve", "Kayıt onaylama" },
                    { new Guid("20000000-0000-0000-0000-000000000004"), "records.manage", "Kalite kaydı ekleme ve düzenleme" },
                    { new Guid("20000000-0000-0000-0000-000000000005"), "system.manage", "Sistem tanımlarını yönetme" }
                });

            migrationBuilder.InsertData(
                schema: "belek_quality_assurance",
                table: "roles",
                columns: new[] { "id", "code", "is_active", "name", "name_en" },
                values: new object[,]
                {
                    { new Guid("10000000-0000-0000-0000-000000000001"), "sistem_yoneticisi", true, "Sistem Yöneticisi", null },
                    { new Guid("10000000-0000-0000-0000-000000000002"), "kalite_yoneticisi", true, "Kalite Yöneticisi", null },
                    { new Guid("10000000-0000-0000-0000-000000000003"), "birim_kullanicisi", true, "Birim Kullanıcısı", null }
                });

            migrationBuilder.UpdateData(
                schema: "belek_quality_assurance",
                table: "units",
                keyColumn: "id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000001"),
                column: "category",
                value: null);

            migrationBuilder.UpdateData(
                schema: "belek_quality_assurance",
                table: "units",
                keyColumn: "id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000002"),
                column: "category",
                value: null);

            migrationBuilder.UpdateData(
                schema: "belek_quality_assurance",
                table: "units",
                keyColumn: "id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000003"),
                column: "category",
                value: null);

            migrationBuilder.InsertData(
                schema: "belek_quality_assurance",
                table: "role_permissions",
                columns: new[] { "permission_id", "role_id" },
                values: new object[,]
                {
                    { new Guid("20000000-0000-0000-0000-000000000001"), new Guid("10000000-0000-0000-0000-000000000001") },
                    { new Guid("20000000-0000-0000-0000-000000000002"), new Guid("10000000-0000-0000-0000-000000000001") },
                    { new Guid("20000000-0000-0000-0000-000000000003"), new Guid("10000000-0000-0000-0000-000000000001") },
                    { new Guid("20000000-0000-0000-0000-000000000004"), new Guid("10000000-0000-0000-0000-000000000001") },
                    { new Guid("20000000-0000-0000-0000-000000000005"), new Guid("10000000-0000-0000-0000-000000000001") },
                    { new Guid("20000000-0000-0000-0000-000000000001"), new Guid("10000000-0000-0000-0000-000000000002") },
                    { new Guid("20000000-0000-0000-0000-000000000003"), new Guid("10000000-0000-0000-0000-000000000002") },
                    { new Guid("20000000-0000-0000-0000-000000000004"), new Guid("10000000-0000-0000-0000-000000000002") },
                    { new Guid("20000000-0000-0000-0000-000000000004"), new Guid("10000000-0000-0000-0000-000000000003") }
                });

            migrationBuilder.AddCheckConstraint(
                name: "ck_units_category",
                schema: "belek_quality_assurance",
                table: "units",
                sql: "category IS NULL OR category IN ('academic', 'administrative')");

            migrationBuilder.CreateIndex(
                name: "ix_activity_logs_created_at_utc",
                schema: "belek_quality_assurance",
                table: "activity_logs",
                column: "created_at_utc");

            migrationBuilder.CreateIndex(
                name: "ix_activity_logs_resource_key_record_id",
                schema: "belek_quality_assurance",
                table: "activity_logs",
                columns: new[] { "resource_key", "record_id" });

            migrationBuilder.CreateIndex(
                name: "ix_activity_logs_unit_id",
                schema: "belek_quality_assurance",
                table: "activity_logs",
                column: "unit_id");

            migrationBuilder.CreateIndex(
                name: "ix_activity_logs_user_id",
                schema: "belek_quality_assurance",
                table: "activity_logs",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_activity_plan_definitions_internal_control_standard_id",
                schema: "belek_quality_assurance",
                table: "activity_plan_definitions",
                column: "internal_control_standard_id");

            migrationBuilder.CreateIndex(
                name: "ix_activity_plan_definitions_process_id",
                schema: "belek_quality_assurance",
                table: "activity_plan_definitions",
                column: "process_id");

            migrationBuilder.CreateIndex(
                name: "ix_activity_resources_short_name",
                schema: "belek_quality_assurance",
                table: "activity_resources",
                column: "short_name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_administrative_target_values_target_id_unit_id_year",
                schema: "belek_quality_assurance",
                table: "administrative_target_values",
                columns: new[] { "target_id", "unit_id", "year" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_administrative_target_values_unit_id",
                schema: "belek_quality_assurance",
                table: "administrative_target_values",
                column: "unit_id");

            migrationBuilder.CreateIndex(
                name: "ix_administrative_targets_code",
                schema: "belek_quality_assurance",
                table: "administrative_targets",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_administrative_targets_parent_id",
                schema: "belek_quality_assurance",
                table: "administrative_targets",
                column: "parent_id");

            migrationBuilder.CreateIndex(
                name: "ix_announcement_reads_user_id",
                schema: "belek_quality_assurance",
                table: "announcement_reads",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_announcement_roles_role_id",
                schema: "belek_quality_assurance",
                table: "announcement_roles",
                column: "role_id");

            migrationBuilder.CreateIndex(
                name: "ix_announcements_created_by_user_id",
                schema: "belek_quality_assurance",
                table: "announcements",
                column: "created_by_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_announcements_publish_from",
                schema: "belek_quality_assurance",
                table: "announcements",
                column: "publish_from");

            migrationBuilder.CreateIndex(
                name: "ix_approval_logs_resource_key_record_id",
                schema: "belek_quality_assurance",
                table: "approval_logs",
                columns: new[] { "resource_key", "record_id" });

            migrationBuilder.CreateIndex(
                name: "ix_approval_logs_user_id",
                schema: "belek_quality_assurance",
                table: "approval_logs",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_attachments_owner_type_owner_id",
                schema: "belek_quality_assurance",
                table: "attachments",
                columns: new[] { "owner_type", "owner_id" });

            migrationBuilder.CreateIndex(
                name: "ix_attachments_uploaded_by_user_id",
                schema: "belek_quality_assurance",
                table: "attachments",
                column: "uploaded_by_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_document_requests_document_id",
                schema: "belek_quality_assurance",
                table: "document_requests",
                column: "document_id");

            migrationBuilder.CreateIndex(
                name: "ix_document_requests_requested_by_user_id",
                schema: "belek_quality_assurance",
                table: "document_requests",
                column: "requested_by_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_document_requests_unit_id_year",
                schema: "belek_quality_assurance",
                table: "document_requests",
                columns: new[] { "unit_id", "year" });

            migrationBuilder.CreateIndex(
                name: "ix_document_types_name",
                schema: "belek_quality_assurance",
                table: "document_types",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_evaluation_committee_members_period_id",
                schema: "belek_quality_assurance",
                table: "evaluation_committee_members",
                column: "period_id");

            migrationBuilder.CreateIndex(
                name: "ix_evaluation_committee_members_unit_id_period_id_user_id",
                schema: "belek_quality_assurance",
                table: "evaluation_committee_members",
                columns: new[] { "unit_id", "period_id", "user_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_evaluation_committee_members_user_id",
                schema: "belek_quality_assurance",
                table: "evaluation_committee_members",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_evaluation_reports_evaluation_type_id",
                schema: "belek_quality_assurance",
                table: "evaluation_reports",
                column: "evaluation_type_id");

            migrationBuilder.CreateIndex(
                name: "ix_evaluation_reports_period_id",
                schema: "belek_quality_assurance",
                table: "evaluation_reports",
                column: "period_id");

            migrationBuilder.CreateIndex(
                name: "ix_evaluation_reports_report_call_id",
                schema: "belek_quality_assurance",
                table: "evaluation_reports",
                column: "report_call_id");

            migrationBuilder.CreateIndex(
                name: "ix_evaluation_reports_unit_id_year",
                schema: "belek_quality_assurance",
                table: "evaluation_reports",
                columns: new[] { "unit_id", "year" });

            migrationBuilder.CreateIndex(
                name: "ix_evaluation_reports_uploaded_by_user_id",
                schema: "belek_quality_assurance",
                table: "evaluation_reports",
                column: "uploaded_by_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_evaluation_types_name",
                schema: "belek_quality_assurance",
                table: "evaluation_types",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_finding_types_name",
                schema: "belek_quality_assurance",
                table: "finding_types",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_improvement_areas_name",
                schema: "belek_quality_assurance",
                table: "improvement_areas",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_improvement_plans_finding_type_id",
                schema: "belek_quality_assurance",
                table: "improvement_plans",
                column: "finding_type_id");

            migrationBuilder.CreateIndex(
                name: "ix_improvement_plans_improvement_area_id",
                schema: "belek_quality_assurance",
                table: "improvement_plans",
                column: "improvement_area_id");

            migrationBuilder.CreateIndex(
                name: "ix_improvement_plans_process_id",
                schema: "belek_quality_assurance",
                table: "improvement_plans",
                column: "process_id");

            migrationBuilder.CreateIndex(
                name: "ix_improvement_plans_unit_id_year",
                schema: "belek_quality_assurance",
                table: "improvement_plans",
                columns: new[] { "unit_id", "year" });

            migrationBuilder.CreateIndex(
                name: "ix_internal_control_actions_period_id_code",
                schema: "belek_quality_assurance",
                table: "internal_control_actions",
                columns: new[] { "period_id", "code" },
                unique: true)
                .Annotation("Npgsql:NullsDistinct", false);

            migrationBuilder.CreateIndex(
                name: "ix_internal_control_actions_responsible_unit_id",
                schema: "belek_quality_assurance",
                table: "internal_control_actions",
                column: "responsible_unit_id");

            migrationBuilder.CreateIndex(
                name: "ix_internal_control_actions_sub_standard_id",
                schema: "belek_quality_assurance",
                table: "internal_control_actions",
                column: "sub_standard_id");

            migrationBuilder.CreateIndex(
                name: "ix_internal_control_components_code",
                schema: "belek_quality_assurance",
                table: "internal_control_components",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_internal_control_standards_code",
                schema: "belek_quality_assurance",
                table: "internal_control_standards",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_internal_control_standards_component_id",
                schema: "belek_quality_assurance",
                table: "internal_control_standards",
                column: "component_id");

            migrationBuilder.CreateIndex(
                name: "ix_internal_control_sub_standards_code",
                schema: "belek_quality_assurance",
                table: "internal_control_sub_standards",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_internal_control_sub_standards_standard_id",
                schema: "belek_quality_assurance",
                table: "internal_control_sub_standards",
                column: "standard_id");

            migrationBuilder.CreateIndex(
                name: "ix_login_records_created_at_utc",
                schema: "belek_quality_assurance",
                table: "login_records",
                column: "created_at_utc");

            migrationBuilder.CreateIndex(
                name: "ix_login_records_user_id",
                schema: "belek_quality_assurance",
                table: "login_records",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_measurement_units_name",
                schema: "belek_quality_assurance",
                table: "measurement_units",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_performance_parameter_values_parameter_id_year_period_no",
                schema: "belek_quality_assurance",
                table: "performance_parameter_values",
                columns: new[] { "parameter_id", "year", "period_no" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_performance_parameters_measurement_unit_id",
                schema: "belek_quality_assurance",
                table: "performance_parameters",
                column: "measurement_unit_id");

            migrationBuilder.CreateIndex(
                name: "ix_performance_parameters_process_id_unit_id",
                schema: "belek_quality_assurance",
                table: "performance_parameters",
                columns: new[] { "process_id", "unit_id" });

            migrationBuilder.CreateIndex(
                name: "ix_performance_parameters_reporting_unit_id",
                schema: "belek_quality_assurance",
                table: "performance_parameters",
                column: "reporting_unit_id");

            migrationBuilder.CreateIndex(
                name: "ix_performance_parameters_reporting_user_id",
                schema: "belek_quality_assurance",
                table: "performance_parameters",
                column: "reporting_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_performance_parameters_strategic_indicator_id",
                schema: "belek_quality_assurance",
                table: "performance_parameters",
                column: "strategic_indicator_id");

            migrationBuilder.CreateIndex(
                name: "ix_performance_parameters_unit_id",
                schema: "belek_quality_assurance",
                table: "performance_parameters",
                column: "unit_id");

            migrationBuilder.CreateIndex(
                name: "ix_periods_period_type_name",
                schema: "belek_quality_assurance",
                table: "periods",
                columns: new[] { "period_type", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_permissions_code",
                schema: "belek_quality_assurance",
                table: "permissions",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_process_relations_source_process_id_target_process_id",
                schema: "belek_quality_assurance",
                table: "process_relations",
                columns: new[] { "source_process_id", "target_process_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_process_relations_target_process_id",
                schema: "belek_quality_assurance",
                table: "process_relations",
                column: "target_process_id");

            migrationBuilder.CreateIndex(
                name: "ix_processes_code",
                schema: "belek_quality_assurance",
                table: "processes",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_processes_owner_unit_id",
                schema: "belek_quality_assurance",
                table: "processes",
                column: "owner_unit_id");

            migrationBuilder.CreateIndex(
                name: "ix_processes_parent_id",
                schema: "belek_quality_assurance",
                table: "processes",
                column: "parent_id");

            migrationBuilder.CreateIndex(
                name: "ix_quality_document_codes_code",
                schema: "belek_quality_assurance",
                table: "quality_document_codes",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_quality_document_versions_created_by_user_id",
                schema: "belek_quality_assurance",
                table: "quality_document_versions",
                column: "created_by_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_quality_document_versions_document_id_version_no",
                schema: "belek_quality_assurance",
                table: "quality_document_versions",
                columns: new[] { "document_id", "version_no" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_quality_documents_document_type_id",
                schema: "belek_quality_assurance",
                table: "quality_documents",
                column: "document_type_id");

            migrationBuilder.CreateIndex(
                name: "ix_quality_documents_quality_document_code_id",
                schema: "belek_quality_assurance",
                table: "quality_documents",
                column: "quality_document_code_id");

            migrationBuilder.CreateIndex(
                name: "ix_quality_documents_unit_id_code",
                schema: "belek_quality_assurance",
                table: "quality_documents",
                columns: new[] { "unit_id", "code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_record_revisions_owner_type_owner_id_revision_no",
                schema: "belek_quality_assurance",
                table: "record_revisions",
                columns: new[] { "owner_type", "owner_id", "revision_no" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_record_revisions_revised_by_user_id",
                schema: "belek_quality_assurance",
                table: "record_revisions",
                column: "revised_by_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_report_call_units_unit_id",
                schema: "belek_quality_assurance",
                table: "report_call_units",
                column: "unit_id");

            migrationBuilder.CreateIndex(
                name: "ix_report_calls_period_id_report_kind",
                schema: "belek_quality_assurance",
                table: "report_calls",
                columns: new[] { "period_id", "report_kind" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_report_checklist_items_unit_id_year",
                schema: "belek_quality_assurance",
                table: "report_checklist_items",
                columns: new[] { "unit_id", "year" });

            migrationBuilder.CreateIndex(
                name: "ix_risk_actions_risk_id",
                schema: "belek_quality_assurance",
                table: "risk_actions",
                column: "risk_id");

            migrationBuilder.CreateIndex(
                name: "ix_risk_revisions_revised_by_user_id",
                schema: "belek_quality_assurance",
                table: "risk_revisions",
                column: "revised_by_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_risk_revisions_risk_id_revised_on",
                schema: "belek_quality_assurance",
                table: "risk_revisions",
                columns: new[] { "risk_id", "revised_on" });

            migrationBuilder.CreateIndex(
                name: "ix_risks_activity_id",
                schema: "belek_quality_assurance",
                table: "risks",
                column: "activity_id");

            migrationBuilder.CreateIndex(
                name: "ix_risks_administrative_target_id",
                schema: "belek_quality_assurance",
                table: "risks",
                column: "administrative_target_id");

            migrationBuilder.CreateIndex(
                name: "ix_risks_performance_parameter_id",
                schema: "belek_quality_assurance",
                table: "risks",
                column: "performance_parameter_id");

            migrationBuilder.CreateIndex(
                name: "ix_risks_process_id",
                schema: "belek_quality_assurance",
                table: "risks",
                column: "process_id");

            migrationBuilder.CreateIndex(
                name: "ix_risks_risk_type_unit_id",
                schema: "belek_quality_assurance",
                table: "risks",
                columns: new[] { "risk_type", "unit_id" });

            migrationBuilder.CreateIndex(
                name: "ix_risks_strategic_indicator_id",
                schema: "belek_quality_assurance",
                table: "risks",
                column: "strategic_indicator_id");

            migrationBuilder.CreateIndex(
                name: "ix_risks_unit_id",
                schema: "belek_quality_assurance",
                table: "risks",
                column: "unit_id");

            migrationBuilder.CreateIndex(
                name: "ix_role_permissions_permission_id",
                schema: "belek_quality_assurance",
                table: "role_permissions",
                column: "permission_id");

            migrationBuilder.CreateIndex(
                name: "ux_roles_code",
                schema: "belek_quality_assurance",
                table: "roles",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_service_standards_unit_id",
                schema: "belek_quality_assurance",
                table: "service_standards",
                column: "unit_id");

            migrationBuilder.CreateIndex(
                name: "ix_stakeholder_relation_tables_unit_id_year",
                schema: "belek_quality_assurance",
                table: "stakeholder_relation_tables",
                columns: new[] { "unit_id", "year" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_stakeholders_name",
                schema: "belek_quality_assurance",
                table: "stakeholders",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_strategic_aims_strategic_plan_id_code",
                schema: "belek_quality_assurance",
                table: "strategic_aims",
                columns: new[] { "strategic_plan_id", "code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_strategic_goals_aim_id_code",
                schema: "belek_quality_assurance",
                table: "strategic_goals",
                columns: new[] { "aim_id", "code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_strategic_indicator_units_unit_id",
                schema: "belek_quality_assurance",
                table: "strategic_indicator_units",
                column: "unit_id");

            migrationBuilder.CreateIndex(
                name: "ix_strategic_indicator_values_indicator_id_unit_id_year",
                schema: "belek_quality_assurance",
                table: "strategic_indicator_values",
                columns: new[] { "indicator_id", "unit_id", "year" },
                unique: true)
                .Annotation("Npgsql:NullsDistinct", false);

            migrationBuilder.CreateIndex(
                name: "ix_strategic_indicator_values_unit_id",
                schema: "belek_quality_assurance",
                table: "strategic_indicator_values",
                column: "unit_id");

            migrationBuilder.CreateIndex(
                name: "ix_strategic_indicators_goal_id_code",
                schema: "belek_quality_assurance",
                table: "strategic_indicators",
                columns: new[] { "goal_id", "code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_survey_results_survey_type_year",
                schema: "belek_quality_assurance",
                table: "survey_results",
                columns: new[] { "survey_type", "year" });

            migrationBuilder.CreateIndex(
                name: "ix_survey_results_unit_id",
                schema: "belek_quality_assurance",
                table: "survey_results",
                column: "unit_id");

            migrationBuilder.CreateIndex(
                name: "ix_titles_name",
                schema: "belek_quality_assurance",
                table: "titles",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_unit_activities_approved_by_user_id",
                schema: "belek_quality_assurance",
                table: "unit_activities",
                column: "approved_by_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_unit_activities_definition_id",
                schema: "belek_quality_assurance",
                table: "unit_activities",
                column: "definition_id");

            migrationBuilder.CreateIndex(
                name: "ix_unit_activities_process_id",
                schema: "belek_quality_assurance",
                table: "unit_activities",
                column: "process_id");

            migrationBuilder.CreateIndex(
                name: "ix_unit_activities_strategic_goal_id",
                schema: "belek_quality_assurance",
                table: "unit_activities",
                column: "strategic_goal_id");

            migrationBuilder.CreateIndex(
                name: "ix_unit_activities_unit_id_year",
                schema: "belek_quality_assurance",
                table: "unit_activities",
                columns: new[] { "unit_id", "year" });

            migrationBuilder.CreateIndex(
                name: "ix_unit_activity_months_activity_id_month",
                schema: "belek_quality_assurance",
                table: "unit_activity_months",
                columns: new[] { "activity_id", "month" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_unit_activity_resources_resource_id",
                schema: "belek_quality_assurance",
                table: "unit_activity_resources",
                column: "resource_id");

            migrationBuilder.CreateIndex(
                name: "ix_user_roles_role_id",
                schema: "belek_quality_assurance",
                table: "user_roles",
                column: "role_id");

            migrationBuilder.CreateIndex(
                name: "ix_user_roles_unit_id",
                schema: "belek_quality_assurance",
                table: "user_roles",
                column: "unit_id");

            migrationBuilder.CreateIndex(
                name: "ux_user_roles_user_role_unit",
                schema: "belek_quality_assurance",
                table: "user_roles",
                columns: new[] { "user_id", "role_id", "unit_id" },
                unique: true)
                .Annotation("Npgsql:NullsDistinct", false);

            migrationBuilder.CreateIndex(
                name: "ix_user_sessions_expires_at_utc",
                schema: "belek_quality_assurance",
                table: "user_sessions",
                column: "expires_at_utc");

            migrationBuilder.CreateIndex(
                name: "ix_user_sessions_user_id",
                schema: "belek_quality_assurance",
                table: "user_sessions",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ux_user_sessions_token_hash",
                schema: "belek_quality_assurance",
                table: "user_sessions",
                column: "token_hash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_users_title_id",
                schema: "belek_quality_assurance",
                table: "users",
                column: "title_id");

            migrationBuilder.CreateIndex(
                name: "ux_users_email",
                schema: "belek_quality_assurance",
                table: "users",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_users_username",
                schema: "belek_quality_assurance",
                table: "users",
                column: "username",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_workflow_steps_workflow_id_step_no",
                schema: "belek_quality_assurance",
                table: "workflow_steps",
                columns: new[] { "workflow_id", "step_no" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_workflows_process_id",
                schema: "belek_quality_assurance",
                table: "workflows",
                column: "process_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "activity_logs",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "administrative_target_values",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "announcement_reads",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "announcement_roles",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "approval_logs",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "attachments",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "document_requests",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "edit_restriction_windows",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "evaluation_committee_members",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "evaluation_reports",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "improvement_plans",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "internal_control_actions",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "login_records",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "performance_parameter_values",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "process_relations",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "quality_document_versions",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "record_revisions",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "report_call_units",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "report_checklist_items",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "risk_actions",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "risk_revisions",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "role_permissions",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "service_standards",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "stakeholder_relation_tables",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "stakeholders",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "strategic_indicator_units",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "strategic_indicator_values",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "survey_results",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "unit_activity_months",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "unit_activity_resources",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "user_roles",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "user_sessions",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "workflow_steps",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "announcements",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "evaluation_types",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "finding_types",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "improvement_areas",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "internal_control_sub_standards",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "quality_documents",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "report_calls",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "risks",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "permissions",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "activity_resources",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "roles",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "workflows",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "document_types",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "quality_document_codes",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "periods",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "administrative_targets",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "performance_parameters",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "unit_activities",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "measurement_units",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "strategic_indicators",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "activity_plan_definitions",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "users",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "strategic_goals",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "internal_control_standards",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "processes",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "titles",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "strategic_aims",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "internal_control_components",
                schema: "belek_quality_assurance");

            migrationBuilder.DropTable(
                name: "strategic_plans",
                schema: "belek_quality_assurance");

            migrationBuilder.DropCheckConstraint(
                name: "ck_units_category",
                schema: "belek_quality_assurance",
                table: "units");

            migrationBuilder.DropColumn(
                name: "category",
                schema: "belek_quality_assurance",
                table: "units");
        }
    }
}
