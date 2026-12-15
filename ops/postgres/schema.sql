DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'belek_quality_assurance') THEN
        CREATE SCHEMA belek_quality_assurance;
    END IF;
END $EF$;
CREATE TABLE IF NOT EXISTS belek_quality_assurance.__ef_migrations_history (
    migration_id character varying(150) NOT NULL,
    product_version character varying(32) NOT NULL,
    CONSTRAINT pk___ef_migrations_history PRIMARY KEY (migration_id)
);

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261208121918_InitialCreate') THEN
        IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'belek_quality_assurance') THEN
            CREATE SCHEMA belek_quality_assurance;
        END IF;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261208121918_InitialCreate') THEN
    CREATE TABLE belek_quality_assurance.units (
        id uuid NOT NULL,
        code character varying(20) NOT NULL,
        name character varying(160) NOT NULL,
        parent_id uuid,
        is_active boolean NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        updated_at_utc timestamp with time zone,
        CONSTRAINT pk_units PRIMARY KEY (id),
        CONSTRAINT fk_units_parent FOREIGN KEY (parent_id) REFERENCES belek_quality_assurance.units (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261208121918_InitialCreate') THEN
    INSERT INTO belek_quality_assurance.units (id, code, created_at_utc, is_active, name, parent_id, updated_at_utc)
    VALUES ('00000000-0000-0000-0000-000000000001', 'REK', TIMESTAMPTZ '2026-12-07T00:00:00+00:00', TRUE, 'Rektörlük', NULL, NULL);
    INSERT INTO belek_quality_assurance.units (id, code, created_at_utc, is_active, name, parent_id, updated_at_utc)
    VALUES ('00000000-0000-0000-0000-000000000002', 'KLT', TIMESTAMPTZ '2026-12-07T00:00:00+00:00', TRUE, 'Kalite Koordinatörlüğü', '00000000-0000-0000-0000-000000000001', NULL);
    INSERT INTO belek_quality_assurance.units (id, code, created_at_utc, is_active, name, parent_id, updated_at_utc)
    VALUES ('00000000-0000-0000-0000-000000000003', 'MMF', TIMESTAMPTZ '2026-12-07T00:00:00+00:00', TRUE, 'Mühendislik ve Mimarlık Fakültesi', '00000000-0000-0000-0000-000000000001', NULL);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261208121918_InitialCreate') THEN
    CREATE INDEX ix_units_parent_id ON belek_quality_assurance.units (parent_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261208121918_InitialCreate') THEN
    CREATE UNIQUE INDEX ux_units_code ON belek_quality_assurance.units (code);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261208121918_InitialCreate') THEN
    INSERT INTO belek_quality_assurance.__ef_migrations_history (migration_id, product_version)
    VALUES ('20261208121918_InitialCreate', '10.0.4');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    ALTER TABLE belek_quality_assurance.units ADD category character varying(20);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.activity_resources (
        id uuid NOT NULL,
        short_name character varying(20) NOT NULL,
        name character varying(160) NOT NULL,
        is_active boolean NOT NULL,
        CONSTRAINT pk_activity_resources PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.administrative_targets (
        id uuid NOT NULL,
        parent_id uuid,
        code character varying(30) NOT NULL,
        name character varying(250) NOT NULL,
        is_active boolean NOT NULL,
        CONSTRAINT pk_administrative_targets PRIMARY KEY (id),
        CONSTRAINT fk_administrative_targets_administrative_targets_parent_id FOREIGN KEY (parent_id) REFERENCES belek_quality_assurance.administrative_targets (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.document_types (
        id uuid NOT NULL,
        name character varying(120) NOT NULL,
        is_active boolean NOT NULL,
        CONSTRAINT pk_document_types PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.edit_restriction_windows (
        id uuid NOT NULL,
        scope character varying(30) NOT NULL,
        starts_on date NOT NULL,
        ends_on date NOT NULL,
        CONSTRAINT pk_edit_restriction_windows PRIMARY KEY (id),
        CONSTRAINT ck_edit_restriction_windows_dates CHECK (ends_on >= starts_on),
        CONSTRAINT ck_edit_restriction_windows_scope CHECK (scope IN ('process', 'performance_parameter'))
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.evaluation_types (
        id uuid NOT NULL,
        name character varying(160) NOT NULL,
        description text,
        is_active boolean NOT NULL,
        CONSTRAINT pk_evaluation_types PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.finding_types (
        id uuid NOT NULL,
        name character varying(160) NOT NULL,
        is_active boolean NOT NULL,
        CONSTRAINT pk_finding_types PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.improvement_areas (
        id uuid NOT NULL,
        name character varying(160) NOT NULL,
        is_active boolean NOT NULL,
        CONSTRAINT pk_improvement_areas PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.internal_control_components (
        id uuid NOT NULL,
        code character varying(30) NOT NULL,
        name character varying(160) NOT NULL,
        CONSTRAINT pk_internal_control_components PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.measurement_units (
        id uuid NOT NULL,
        name character varying(60) NOT NULL,
        is_active boolean NOT NULL,
        CONSTRAINT pk_measurement_units PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.periods (
        id uuid NOT NULL,
        period_type character varying(30) NOT NULL,
        name character varying(160) NOT NULL,
        description text,
        year integer,
        is_active boolean NOT NULL,
        CONSTRAINT pk_periods PRIMARY KEY (id),
        CONSTRAINT ck_periods_period_type CHECK (period_type IN ('ygg_kidr', 'internal_evaluation', 'internal_control'))
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.permissions (
        id uuid NOT NULL,
        code character varying(60) NOT NULL,
        name character varying(120) NOT NULL,
        CONSTRAINT pk_permissions PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.processes (
        id uuid NOT NULL,
        parent_id uuid,
        level character varying(10) NOT NULL,
        code character varying(30) NOT NULL,
        name character varying(250) NOT NULL,
        purpose text,
        scope text,
        inputs text,
        outputs text,
        owner_unit_id uuid,
        revision_no integer NOT NULL,
        status character varying(20) NOT NULL,
        is_active boolean NOT NULL,
        CONSTRAINT pk_processes PRIMARY KEY (id),
        CONSTRAINT ck_processes_level CHECK (level IN ('top', 'main', 'sub')),
        CONSTRAINT ck_processes_status CHECK (status IN ('draft', 'pending', 'approved')),
        CONSTRAINT fk_processes_processes_parent_id FOREIGN KEY (parent_id) REFERENCES belek_quality_assurance.processes (id) ON DELETE RESTRICT,
        CONSTRAINT fk_processes_units_owner_unit_id FOREIGN KEY (owner_unit_id) REFERENCES belek_quality_assurance.units (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.quality_document_codes (
        id uuid NOT NULL,
        code character varying(30) NOT NULL,
        name character varying(160) NOT NULL,
        is_active boolean NOT NULL,
        CONSTRAINT pk_quality_document_codes PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.report_checklist_items (
        id uuid NOT NULL,
        unit_id uuid NOT NULL,
        year integer NOT NULL,
        item character varying(250) NOT NULL,
        is_completed boolean NOT NULL,
        note text,
        CONSTRAINT pk_report_checklist_items PRIMARY KEY (id),
        CONSTRAINT fk_report_checklist_items_units_unit_id FOREIGN KEY (unit_id) REFERENCES belek_quality_assurance.units (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.roles (
        id uuid NOT NULL,
        code character varying(60) NOT NULL,
        name character varying(120) NOT NULL,
        name_en character varying(120),
        is_active boolean NOT NULL,
        CONSTRAINT pk_roles PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.service_standards (
        id uuid NOT NULL,
        unit_id uuid NOT NULL,
        service_name character varying(250) NOT NULL,
        legal_basis text,
        required_documents text,
        completion_time character varying(60),
        is_active boolean NOT NULL,
        CONSTRAINT pk_service_standards PRIMARY KEY (id),
        CONSTRAINT fk_service_standards_units_unit_id FOREIGN KEY (unit_id) REFERENCES belek_quality_assurance.units (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.stakeholder_relation_tables (
        id uuid NOT NULL,
        unit_id uuid NOT NULL,
        year integer NOT NULL,
        description text,
        CONSTRAINT pk_stakeholder_relation_tables PRIMARY KEY (id),
        CONSTRAINT fk_stakeholder_relation_tables_units_unit_id FOREIGN KEY (unit_id) REFERENCES belek_quality_assurance.units (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.stakeholders (
        id uuid NOT NULL,
        name character varying(160) NOT NULL,
        category character varying(20) NOT NULL,
        priority smallint,
        is_active boolean NOT NULL,
        CONSTRAINT pk_stakeholders PRIMARY KEY (id),
        CONSTRAINT ck_stakeholders_category CHECK (category IN ('internal', 'external')),
        CONSTRAINT ck_stakeholders_priority CHECK (priority IS NULL OR priority BETWEEN 1 AND 5)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.strategic_plans (
        id uuid NOT NULL,
        name character varying(160) NOT NULL,
        start_year integer NOT NULL,
        end_year integer NOT NULL,
        mission text,
        vision text,
        is_active boolean NOT NULL,
        CONSTRAINT pk_strategic_plans PRIMARY KEY (id),
        CONSTRAINT ck_strategic_plans_years CHECK (end_year >= start_year)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.survey_results (
        id uuid NOT NULL,
        survey_type character varying(30) NOT NULL,
        unit_id uuid,
        year integer NOT NULL,
        title character varying(250) NOT NULL,
        participant_count integer,
        score numeric(18,4),
        notes text,
        CONSTRAINT pk_survey_results PRIMARY KEY (id),
        CONSTRAINT ck_survey_results_survey_type CHECK (survey_type IN ('satisfaction', 'student', 'employee', 'stakeholder', 'supplier', 'event', 'employee_performance', 'leadership')),
        CONSTRAINT fk_survey_results_units_unit_id FOREIGN KEY (unit_id) REFERENCES belek_quality_assurance.units (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.titles (
        id uuid NOT NULL,
        name character varying(120) NOT NULL,
        is_active boolean NOT NULL,
        CONSTRAINT pk_titles PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.administrative_target_values (
        id uuid NOT NULL,
        target_id uuid NOT NULL,
        unit_id uuid NOT NULL,
        year integer NOT NULL,
        target_value numeric(18,4),
        actual_value numeric(18,4),
        CONSTRAINT pk_administrative_target_values PRIMARY KEY (id),
        CONSTRAINT fk_administrative_target_values_administrative_targets_target_ FOREIGN KEY (target_id) REFERENCES belek_quality_assurance.administrative_targets (id) ON DELETE RESTRICT,
        CONSTRAINT fk_administrative_target_values_units_unit_id FOREIGN KEY (unit_id) REFERENCES belek_quality_assurance.units (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.internal_control_standards (
        id uuid NOT NULL,
        component_id uuid NOT NULL,
        code character varying(30) NOT NULL,
        name character varying(250) NOT NULL,
        description text,
        is_active boolean NOT NULL,
        CONSTRAINT pk_internal_control_standards PRIMARY KEY (id),
        CONSTRAINT fk_internal_control_standards_internal_control_components_comp FOREIGN KEY (component_id) REFERENCES belek_quality_assurance.internal_control_components (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.report_calls (
        id uuid NOT NULL,
        period_id uuid NOT NULL,
        report_kind character varying(10) NOT NULL,
        description text,
        CONSTRAINT pk_report_calls PRIMARY KEY (id),
        CONSTRAINT ck_report_calls_report_kind CHECK (report_kind IN ('ygg', 'kidr')),
        CONSTRAINT fk_report_calls_periods_period_id FOREIGN KEY (period_id) REFERENCES belek_quality_assurance.periods (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.improvement_plans (
        id uuid NOT NULL,
        unit_id uuid NOT NULL,
        improvement_area_id uuid,
        finding_type_id uuid,
        process_id uuid,
        year integer NOT NULL,
        finding text NOT NULL,
        planned_improvement text NOT NULL,
        responsible character varying(160),
        starts_on date,
        ends_on date,
        status character varying(20) NOT NULL,
        CONSTRAINT pk_improvement_plans PRIMARY KEY (id),
        CONSTRAINT ck_improvement_plans_status CHECK (status IN ('draft', 'pending', 'approved', 'completed')),
        CONSTRAINT fk_improvement_plans_finding_types_finding_type_id FOREIGN KEY (finding_type_id) REFERENCES belek_quality_assurance.finding_types (id) ON DELETE RESTRICT,
        CONSTRAINT fk_improvement_plans_improvement_areas_improvement_area_id FOREIGN KEY (improvement_area_id) REFERENCES belek_quality_assurance.improvement_areas (id) ON DELETE RESTRICT,
        CONSTRAINT fk_improvement_plans_processes_process_id FOREIGN KEY (process_id) REFERENCES belek_quality_assurance.processes (id) ON DELETE RESTRICT,
        CONSTRAINT fk_improvement_plans_units_unit_id FOREIGN KEY (unit_id) REFERENCES belek_quality_assurance.units (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.process_relations (
        id uuid NOT NULL,
        source_process_id uuid NOT NULL,
        target_process_id uuid NOT NULL,
        description character varying(250),
        CONSTRAINT pk_process_relations PRIMARY KEY (id),
        CONSTRAINT ck_process_relations_not_self CHECK (source_process_id <> target_process_id),
        CONSTRAINT fk_process_relations_processes_source_process_id FOREIGN KEY (source_process_id) REFERENCES belek_quality_assurance.processes (id) ON DELETE RESTRICT,
        CONSTRAINT fk_process_relations_processes_target_process_id FOREIGN KEY (target_process_id) REFERENCES belek_quality_assurance.processes (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.workflows (
        id uuid NOT NULL,
        process_id uuid NOT NULL,
        name character varying(250) NOT NULL,
        is_active boolean NOT NULL,
        CONSTRAINT pk_workflows PRIMARY KEY (id),
        CONSTRAINT fk_workflows_processes_process_id FOREIGN KEY (process_id) REFERENCES belek_quality_assurance.processes (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.quality_documents (
        id uuid NOT NULL,
        document_type_id uuid NOT NULL,
        quality_document_code_id uuid,
        unit_id uuid NOT NULL,
        code character varying(30) NOT NULL,
        name character varying(250) NOT NULL,
        confidentiality character varying(20) NOT NULL,
        status character varying(20) NOT NULL,
        current_version_no integer NOT NULL,
        is_active boolean NOT NULL,
        CONSTRAINT pk_quality_documents PRIMARY KEY (id),
        CONSTRAINT ck_quality_documents_confidentiality CHECK (confidentiality IN ('public', 'staff', 'unit', 'confidential')),
        CONSTRAINT ck_quality_documents_status CHECK (status IN ('draft', 'pending', 'published', 'archived')),
        CONSTRAINT fk_quality_documents_document_types_document_type_id FOREIGN KEY (document_type_id) REFERENCES belek_quality_assurance.document_types (id) ON DELETE RESTRICT,
        CONSTRAINT fk_quality_documents_quality_document_codes_quality_document_c FOREIGN KEY (quality_document_code_id) REFERENCES belek_quality_assurance.quality_document_codes (id) ON DELETE RESTRICT,
        CONSTRAINT fk_quality_documents_units_unit_id FOREIGN KEY (unit_id) REFERENCES belek_quality_assurance.units (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.role_permissions (
        role_id uuid NOT NULL,
        permission_id uuid NOT NULL,
        CONSTRAINT pk_role_permissions PRIMARY KEY (role_id, permission_id),
        CONSTRAINT fk_role_permissions_permissions_permission_id FOREIGN KEY (permission_id) REFERENCES belek_quality_assurance.permissions (id) ON DELETE RESTRICT,
        CONSTRAINT fk_role_permissions_roles_role_id FOREIGN KEY (role_id) REFERENCES belek_quality_assurance.roles (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.strategic_aims (
        id uuid NOT NULL,
        strategic_plan_id uuid NOT NULL,
        code character varying(30) NOT NULL,
        name character varying(500) NOT NULL,
        is_active boolean NOT NULL,
        CONSTRAINT pk_strategic_aims PRIMARY KEY (id),
        CONSTRAINT fk_strategic_aims_strategic_plans_strategic_plan_id FOREIGN KEY (strategic_plan_id) REFERENCES belek_quality_assurance.strategic_plans (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.users (
        id uuid NOT NULL,
        username character varying(60) NOT NULL,
        email character varying(160) NOT NULL,
        full_name character varying(120) NOT NULL,
        password_hash character varying(200) NOT NULL,
        title_id uuid,
        is_active boolean NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        updated_at_utc timestamp with time zone,
        last_login_at_utc timestamp with time zone,
        CONSTRAINT pk_users PRIMARY KEY (id),
        CONSTRAINT fk_users_titles_title_id FOREIGN KEY (title_id) REFERENCES belek_quality_assurance.titles (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.activity_plan_definitions (
        id uuid NOT NULL,
        name character varying(250) NOT NULL,
        process_id uuid,
        internal_control_standard_id uuid,
        action_plan_code character varying(30),
        is_active boolean NOT NULL,
        CONSTRAINT pk_activity_plan_definitions PRIMARY KEY (id),
        CONSTRAINT fk_activity_plan_definitions_internal_control_standards_intern FOREIGN KEY (internal_control_standard_id) REFERENCES belek_quality_assurance.internal_control_standards (id) ON DELETE RESTRICT,
        CONSTRAINT fk_activity_plan_definitions_processes_process_id FOREIGN KEY (process_id) REFERENCES belek_quality_assurance.processes (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.internal_control_sub_standards (
        id uuid NOT NULL,
        standard_id uuid NOT NULL,
        code character varying(30) NOT NULL,
        requirement text NOT NULL,
        current_status text,
        is_active boolean NOT NULL,
        CONSTRAINT pk_internal_control_sub_standards PRIMARY KEY (id),
        CONSTRAINT fk_internal_control_sub_standards_internal_control_standards_s FOREIGN KEY (standard_id) REFERENCES belek_quality_assurance.internal_control_standards (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.report_call_units (
        report_call_id uuid NOT NULL,
        unit_id uuid NOT NULL,
        CONSTRAINT pk_report_call_units PRIMARY KEY (report_call_id, unit_id),
        CONSTRAINT fk_report_call_units_report_calls_report_call_id FOREIGN KEY (report_call_id) REFERENCES belek_quality_assurance.report_calls (id) ON DELETE RESTRICT,
        CONSTRAINT fk_report_call_units_units_unit_id FOREIGN KEY (unit_id) REFERENCES belek_quality_assurance.units (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.workflow_steps (
        id uuid NOT NULL,
        workflow_id uuid NOT NULL,
        step_no integer NOT NULL,
        description text NOT NULL,
        responsible character varying(160),
        CONSTRAINT pk_workflow_steps PRIMARY KEY (id),
        CONSTRAINT fk_workflow_steps_workflows_workflow_id FOREIGN KEY (workflow_id) REFERENCES belek_quality_assurance.workflows (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.strategic_goals (
        id uuid NOT NULL,
        aim_id uuid NOT NULL,
        code character varying(30) NOT NULL,
        name character varying(500) NOT NULL,
        is_active boolean NOT NULL,
        CONSTRAINT pk_strategic_goals PRIMARY KEY (id),
        CONSTRAINT fk_strategic_goals_strategic_aims_aim_id FOREIGN KEY (aim_id) REFERENCES belek_quality_assurance.strategic_aims (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.activity_logs (
        id uuid NOT NULL,
        resource_key character varying(60) NOT NULL,
        record_id uuid NOT NULL,
        action character varying(20) NOT NULL,
        summary character varying(500) NOT NULL,
        unit_id uuid,
        user_id uuid,
        created_at_utc timestamp with time zone NOT NULL,
        CONSTRAINT pk_activity_logs PRIMARY KEY (id),
        CONSTRAINT fk_activity_logs_units_unit_id FOREIGN KEY (unit_id) REFERENCES belek_quality_assurance.units (id) ON DELETE RESTRICT,
        CONSTRAINT fk_activity_logs_users_user_id FOREIGN KEY (user_id) REFERENCES belek_quality_assurance.users (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.announcements (
        id uuid NOT NULL,
        title character varying(250) NOT NULL,
        content text NOT NULL,
        importance character varying(20) NOT NULL,
        publish_from date NOT NULL,
        publish_until date,
        is_active boolean NOT NULL,
        created_by_user_id uuid,
        CONSTRAINT pk_announcements PRIMARY KEY (id),
        CONSTRAINT ck_announcements_dates CHECK (publish_until IS NULL OR publish_until >= publish_from),
        CONSTRAINT ck_announcements_importance CHECK (importance IN ('low', 'important', 'very_important')),
        CONSTRAINT fk_announcements_users_created_by_user_id FOREIGN KEY (created_by_user_id) REFERENCES belek_quality_assurance.users (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.approval_logs (
        id uuid NOT NULL,
        resource_key character varying(60) NOT NULL,
        record_id uuid NOT NULL,
        action character varying(20) NOT NULL,
        note text,
        user_id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        CONSTRAINT pk_approval_logs PRIMARY KEY (id),
        CONSTRAINT ck_approval_logs_action CHECK (action IN ('submit', 'approve', 'reject')),
        CONSTRAINT fk_approval_logs_users_user_id FOREIGN KEY (user_id) REFERENCES belek_quality_assurance.users (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.attachments (
        id uuid NOT NULL,
        owner_type character varying(60) NOT NULL,
        owner_id uuid NOT NULL,
        file_name character varying(255) NOT NULL,
        storage_path character varying(500) NOT NULL,
        content_type character varying(120),
        size_bytes bigint NOT NULL,
        uploaded_by_user_id uuid,
        uploaded_at_utc timestamp with time zone NOT NULL,
        CONSTRAINT pk_attachments PRIMARY KEY (id),
        CONSTRAINT fk_attachments_users_uploaded_by_user_id FOREIGN KEY (uploaded_by_user_id) REFERENCES belek_quality_assurance.users (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.document_requests (
        id uuid NOT NULL,
        unit_id uuid NOT NULL,
        year integer NOT NULL,
        request_type character varying(20) NOT NULL,
        document_id uuid,
        title character varying(250) NOT NULL,
        description text,
        status character varying(20) NOT NULL,
        requested_by_user_id uuid,
        CONSTRAINT pk_document_requests PRIMARY KEY (id),
        CONSTRAINT ck_document_requests_request_type CHECK (request_type IN ('new', 'revision', 'cancel')),
        CONSTRAINT ck_document_requests_status CHECK (status IN ('draft', 'pending', 'approved', 'rejected')),
        CONSTRAINT fk_document_requests_quality_documents_document_id FOREIGN KEY (document_id) REFERENCES belek_quality_assurance.quality_documents (id) ON DELETE RESTRICT,
        CONSTRAINT fk_document_requests_units_unit_id FOREIGN KEY (unit_id) REFERENCES belek_quality_assurance.units (id) ON DELETE RESTRICT,
        CONSTRAINT fk_document_requests_users_requested_by_user_id FOREIGN KEY (requested_by_user_id) REFERENCES belek_quality_assurance.users (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.evaluation_committee_members (
        id uuid NOT NULL,
        unit_id uuid NOT NULL,
        period_id uuid NOT NULL,
        user_id uuid NOT NULL,
        description text,
        approval_status character varying(20) NOT NULL,
        is_active boolean NOT NULL,
        CONSTRAINT pk_evaluation_committee_members PRIMARY KEY (id),
        CONSTRAINT ck_evaluation_committee_members_approval_status CHECK (approval_status IN ('draft', 'pending', 'approved', 'rejected')),
        CONSTRAINT fk_evaluation_committee_members_periods_period_id FOREIGN KEY (period_id) REFERENCES belek_quality_assurance.periods (id) ON DELETE RESTRICT,
        CONSTRAINT fk_evaluation_committee_members_units_unit_id FOREIGN KEY (unit_id) REFERENCES belek_quality_assurance.units (id) ON DELETE RESTRICT,
        CONSTRAINT fk_evaluation_committee_members_users_user_id FOREIGN KEY (user_id) REFERENCES belek_quality_assurance.users (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.evaluation_reports (
        id uuid NOT NULL,
        evaluation_type_id uuid NOT NULL,
        period_id uuid,
        report_call_id uuid,
        unit_id uuid NOT NULL,
        year integer NOT NULL,
        title character varying(250) NOT NULL,
        description text,
        approval_status character varying(20) NOT NULL,
        uploaded_by_user_id uuid,
        CONSTRAINT pk_evaluation_reports PRIMARY KEY (id),
        CONSTRAINT ck_evaluation_reports_approval_status CHECK (approval_status IN ('draft', 'pending', 'approved', 'rejected')),
        CONSTRAINT fk_evaluation_reports_evaluation_types_evaluation_type_id FOREIGN KEY (evaluation_type_id) REFERENCES belek_quality_assurance.evaluation_types (id) ON DELETE RESTRICT,
        CONSTRAINT fk_evaluation_reports_periods_period_id FOREIGN KEY (period_id) REFERENCES belek_quality_assurance.periods (id) ON DELETE RESTRICT,
        CONSTRAINT fk_evaluation_reports_report_calls_report_call_id FOREIGN KEY (report_call_id) REFERENCES belek_quality_assurance.report_calls (id) ON DELETE RESTRICT,
        CONSTRAINT fk_evaluation_reports_units_unit_id FOREIGN KEY (unit_id) REFERENCES belek_quality_assurance.units (id) ON DELETE RESTRICT,
        CONSTRAINT fk_evaluation_reports_users_uploaded_by_user_id FOREIGN KEY (uploaded_by_user_id) REFERENCES belek_quality_assurance.users (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.login_records (
        id uuid NOT NULL,
        user_id uuid NOT NULL,
        is_succeeded boolean NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        CONSTRAINT pk_login_records PRIMARY KEY (id),
        CONSTRAINT fk_login_records_users_user_id FOREIGN KEY (user_id) REFERENCES belek_quality_assurance.users (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.quality_document_versions (
        id uuid NOT NULL,
        document_id uuid NOT NULL,
        version_no integer NOT NULL,
        revision_date date NOT NULL,
        change_description text,
        storage_path character varying(500),
        created_by_user_id uuid,
        CONSTRAINT pk_quality_document_versions PRIMARY KEY (id),
        CONSTRAINT fk_quality_document_versions_quality_documents_document_id FOREIGN KEY (document_id) REFERENCES belek_quality_assurance.quality_documents (id) ON DELETE RESTRICT,
        CONSTRAINT fk_quality_document_versions_users_created_by_user_id FOREIGN KEY (created_by_user_id) REFERENCES belek_quality_assurance.users (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.record_revisions (
        id uuid NOT NULL,
        owner_type character varying(60) NOT NULL,
        owner_id uuid NOT NULL,
        revision_no integer NOT NULL,
        summary text,
        snapshot jsonb,
        revised_by_user_id uuid,
        revised_at_utc timestamp with time zone NOT NULL,
        CONSTRAINT pk_record_revisions PRIMARY KEY (id),
        CONSTRAINT fk_record_revisions_users_revised_by_user_id FOREIGN KEY (revised_by_user_id) REFERENCES belek_quality_assurance.users (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.user_roles (
        id uuid NOT NULL,
        user_id uuid NOT NULL,
        role_id uuid NOT NULL,
        unit_id uuid,
        CONSTRAINT pk_user_roles PRIMARY KEY (id),
        CONSTRAINT fk_user_roles_roles_role_id FOREIGN KEY (role_id) REFERENCES belek_quality_assurance.roles (id) ON DELETE RESTRICT,
        CONSTRAINT fk_user_roles_units_unit_id FOREIGN KEY (unit_id) REFERENCES belek_quality_assurance.units (id) ON DELETE RESTRICT,
        CONSTRAINT fk_user_roles_users_user_id FOREIGN KEY (user_id) REFERENCES belek_quality_assurance.users (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.user_sessions (
        id uuid NOT NULL,
        user_id uuid NOT NULL,
        token_hash character varying(64) NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        expires_at_utc timestamp with time zone NOT NULL,
        revoked_at_utc timestamp with time zone,
        CONSTRAINT pk_user_sessions PRIMARY KEY (id),
        CONSTRAINT fk_user_sessions_users_user_id FOREIGN KEY (user_id) REFERENCES belek_quality_assurance.users (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.internal_control_actions (
        id uuid NOT NULL,
        sub_standard_id uuid NOT NULL,
        period_id uuid,
        code character varying(30) NOT NULL,
        planned_action text NOT NULL,
        responsible_unit_id uuid,
        collaborating_units text,
        expected_output text,
        due_date date,
        status character varying(30) NOT NULL,
        realization_note text,
        completed_on date,
        CONSTRAINT pk_internal_control_actions PRIMARY KEY (id),
        CONSTRAINT ck_internal_control_actions_status CHECK (status IN ('planned', 'in_progress', 'completed')),
        CONSTRAINT fk_internal_control_actions_internal_control_sub_standards_sub FOREIGN KEY (sub_standard_id) REFERENCES belek_quality_assurance.internal_control_sub_standards (id) ON DELETE RESTRICT,
        CONSTRAINT fk_internal_control_actions_periods_period_id FOREIGN KEY (period_id) REFERENCES belek_quality_assurance.periods (id) ON DELETE RESTRICT,
        CONSTRAINT fk_internal_control_actions_units_responsible_unit_id FOREIGN KEY (responsible_unit_id) REFERENCES belek_quality_assurance.units (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.strategic_indicators (
        id uuid NOT NULL,
        goal_id uuid NOT NULL,
        code character varying(30) NOT NULL,
        name character varying(500) NOT NULL,
        impact_on_goal numeric(18,4),
        monitoring_frequency character varying(30),
        reporting_frequency character varying(30),
        baseline_value numeric(18,4),
        is_active boolean NOT NULL,
        CONSTRAINT pk_strategic_indicators PRIMARY KEY (id),
        CONSTRAINT fk_strategic_indicators_strategic_goals_goal_id FOREIGN KEY (goal_id) REFERENCES belek_quality_assurance.strategic_goals (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.unit_activities (
        id uuid NOT NULL,
        unit_id uuid NOT NULL,
        definition_id uuid NOT NULL,
        process_id uuid,
        strategic_goal_id uuid,
        year integer NOT NULL,
        description text NOT NULL,
        responsible_person character varying(160),
        starts_on date,
        ends_on date,
        status character varying(20) NOT NULL,
        approved_by_user_id uuid,
        approved_at_utc timestamp with time zone,
        CONSTRAINT pk_unit_activities PRIMARY KEY (id),
        CONSTRAINT ck_unit_activities_dates CHECK (ends_on IS NULL OR starts_on IS NULL OR ends_on >= starts_on),
        CONSTRAINT ck_unit_activities_status CHECK (status IN ('draft', 'pending', 'approved', 'rejected')),
        CONSTRAINT fk_unit_activities_activity_plan_definitions_definition_id FOREIGN KEY (definition_id) REFERENCES belek_quality_assurance.activity_plan_definitions (id) ON DELETE RESTRICT,
        CONSTRAINT fk_unit_activities_processes_process_id FOREIGN KEY (process_id) REFERENCES belek_quality_assurance.processes (id) ON DELETE RESTRICT,
        CONSTRAINT fk_unit_activities_strategic_goals_strategic_goal_id FOREIGN KEY (strategic_goal_id) REFERENCES belek_quality_assurance.strategic_goals (id) ON DELETE RESTRICT,
        CONSTRAINT fk_unit_activities_units_unit_id FOREIGN KEY (unit_id) REFERENCES belek_quality_assurance.units (id) ON DELETE RESTRICT,
        CONSTRAINT fk_unit_activities_users_approved_by_user_id FOREIGN KEY (approved_by_user_id) REFERENCES belek_quality_assurance.users (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.announcement_reads (
        announcement_id uuid NOT NULL,
        user_id uuid NOT NULL,
        read_at_utc timestamp with time zone NOT NULL,
        CONSTRAINT pk_announcement_reads PRIMARY KEY (announcement_id, user_id),
        CONSTRAINT fk_announcement_reads_announcements_announcement_id FOREIGN KEY (announcement_id) REFERENCES belek_quality_assurance.announcements (id) ON DELETE RESTRICT,
        CONSTRAINT fk_announcement_reads_users_user_id FOREIGN KEY (user_id) REFERENCES belek_quality_assurance.users (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.announcement_roles (
        announcement_id uuid NOT NULL,
        role_id uuid NOT NULL,
        CONSTRAINT pk_announcement_roles PRIMARY KEY (announcement_id, role_id),
        CONSTRAINT fk_announcement_roles_announcements_announcement_id FOREIGN KEY (announcement_id) REFERENCES belek_quality_assurance.announcements (id) ON DELETE RESTRICT,
        CONSTRAINT fk_announcement_roles_roles_role_id FOREIGN KEY (role_id) REFERENCES belek_quality_assurance.roles (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.performance_parameters (
        id uuid NOT NULL,
        process_id uuid NOT NULL,
        unit_id uuid NOT NULL,
        strategic_indicator_id uuid,
        name character varying(250) NOT NULL,
        measurement_unit_id uuid,
        weight numeric(18,4),
        measurement_method text,
        measurement_frequency character varying(30),
        target_frequency character varying(30),
        reporting_unit_id uuid,
        reporting_user_id uuid,
        evaluation_method text,
        status character varying(20) NOT NULL,
        is_active boolean NOT NULL,
        CONSTRAINT pk_performance_parameters PRIMARY KEY (id),
        CONSTRAINT ck_performance_parameters_status CHECK (status IN ('draft', 'pending', 'approved')),
        CONSTRAINT fk_performance_parameters_measurement_units_measurement_unit_id FOREIGN KEY (measurement_unit_id) REFERENCES belek_quality_assurance.measurement_units (id) ON DELETE RESTRICT,
        CONSTRAINT fk_performance_parameters_processes_process_id FOREIGN KEY (process_id) REFERENCES belek_quality_assurance.processes (id) ON DELETE RESTRICT,
        CONSTRAINT fk_performance_parameters_strategic_indicators_strategic_indic FOREIGN KEY (strategic_indicator_id) REFERENCES belek_quality_assurance.strategic_indicators (id) ON DELETE RESTRICT,
        CONSTRAINT fk_performance_parameters_units_reporting_unit_id FOREIGN KEY (reporting_unit_id) REFERENCES belek_quality_assurance.units (id) ON DELETE RESTRICT,
        CONSTRAINT fk_performance_parameters_units_unit_id FOREIGN KEY (unit_id) REFERENCES belek_quality_assurance.units (id) ON DELETE RESTRICT,
        CONSTRAINT fk_performance_parameters_users_reporting_user_id FOREIGN KEY (reporting_user_id) REFERENCES belek_quality_assurance.users (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.strategic_indicator_units (
        indicator_id uuid NOT NULL,
        unit_id uuid NOT NULL,
        CONSTRAINT pk_strategic_indicator_units PRIMARY KEY (indicator_id, unit_id),
        CONSTRAINT fk_strategic_indicator_units_strategic_indicators_indicator_id FOREIGN KEY (indicator_id) REFERENCES belek_quality_assurance.strategic_indicators (id) ON DELETE RESTRICT,
        CONSTRAINT fk_strategic_indicator_units_units_unit_id FOREIGN KEY (unit_id) REFERENCES belek_quality_assurance.units (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.strategic_indicator_values (
        id uuid NOT NULL,
        indicator_id uuid NOT NULL,
        unit_id uuid,
        year integer NOT NULL,
        target_value numeric(18,4),
        actual_value numeric(18,4),
        CONSTRAINT pk_strategic_indicator_values PRIMARY KEY (id),
        CONSTRAINT fk_strategic_indicator_values_strategic_indicators_indicator_id FOREIGN KEY (indicator_id) REFERENCES belek_quality_assurance.strategic_indicators (id) ON DELETE RESTRICT,
        CONSTRAINT fk_strategic_indicator_values_units_unit_id FOREIGN KEY (unit_id) REFERENCES belek_quality_assurance.units (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.unit_activity_months (
        id uuid NOT NULL,
        activity_id uuid NOT NULL,
        month integer NOT NULL,
        is_planned boolean NOT NULL,
        is_realized boolean NOT NULL,
        realization_note text,
        CONSTRAINT pk_unit_activity_months PRIMARY KEY (id),
        CONSTRAINT ck_unit_activity_months_month CHECK (month BETWEEN 1 AND 12),
        CONSTRAINT fk_unit_activity_months_unit_activities_activity_id FOREIGN KEY (activity_id) REFERENCES belek_quality_assurance.unit_activities (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.unit_activity_resources (
        activity_id uuid NOT NULL,
        resource_id uuid NOT NULL,
        CONSTRAINT pk_unit_activity_resources PRIMARY KEY (activity_id, resource_id),
        CONSTRAINT fk_unit_activity_resources_activity_resources_resource_id FOREIGN KEY (resource_id) REFERENCES belek_quality_assurance.activity_resources (id) ON DELETE RESTRICT,
        CONSTRAINT fk_unit_activity_resources_unit_activities_activity_id FOREIGN KEY (activity_id) REFERENCES belek_quality_assurance.unit_activities (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.performance_parameter_values (
        id uuid NOT NULL,
        parameter_id uuid NOT NULL,
        year integer NOT NULL,
        period_no integer NOT NULL,
        target_value numeric(18,4),
        actual_value numeric(18,4),
        note text,
        CONSTRAINT pk_performance_parameter_values PRIMARY KEY (id),
        CONSTRAINT ck_performance_parameter_values_period_no CHECK (period_no BETWEEN 1 AND 12),
        CONSTRAINT fk_performance_parameter_values_performance_parameters_paramet FOREIGN KEY (parameter_id) REFERENCES belek_quality_assurance.performance_parameters (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.risks (
        id uuid NOT NULL,
        risk_type character varying(30) NOT NULL,
        unit_id uuid NOT NULL,
        process_id uuid,
        activity_id uuid,
        strategic_indicator_id uuid,
        administrative_target_id uuid,
        performance_parameter_id uuid,
        description text NOT NULL,
        causes text,
        consequences text,
        evaluation_responsible character varying(160),
        starts_on date,
        ends_on date,
        impact smallint NOT NULL,
        probability smallint NOT NULL,
        status character varying(20) NOT NULL,
        is_active boolean NOT NULL,
        CONSTRAINT pk_risks PRIMARY KEY (id),
        CONSTRAINT ck_risks_impact CHECK (impact BETWEEN 1 AND 5),
        CONSTRAINT ck_risks_probability CHECK (probability BETWEEN 1 AND 5),
        CONSTRAINT ck_risks_risk_type CHECK (risk_type IN ('process', 'activity_plan', 'strategic_plan', 'administrative_target', 'performance_parameter')),
        CONSTRAINT ck_risks_status CHECK (status IN ('not_evaluated', 'mitigated', 'not_mitigated')),
        CONSTRAINT fk_risks_administrative_targets_administrative_target_id FOREIGN KEY (administrative_target_id) REFERENCES belek_quality_assurance.administrative_targets (id) ON DELETE RESTRICT,
        CONSTRAINT fk_risks_performance_parameters_performance_parameter_id FOREIGN KEY (performance_parameter_id) REFERENCES belek_quality_assurance.performance_parameters (id) ON DELETE RESTRICT,
        CONSTRAINT fk_risks_processes_process_id FOREIGN KEY (process_id) REFERENCES belek_quality_assurance.processes (id) ON DELETE RESTRICT,
        CONSTRAINT fk_risks_strategic_indicators_strategic_indicator_id FOREIGN KEY (strategic_indicator_id) REFERENCES belek_quality_assurance.strategic_indicators (id) ON DELETE RESTRICT,
        CONSTRAINT fk_risks_unit_activities_activity_id FOREIGN KEY (activity_id) REFERENCES belek_quality_assurance.unit_activities (id) ON DELETE RESTRICT,
        CONSTRAINT fk_risks_units_unit_id FOREIGN KEY (unit_id) REFERENCES belek_quality_assurance.units (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.risk_actions (
        id uuid NOT NULL,
        risk_id uuid NOT NULL,
        description text NOT NULL,
        responsible character varying(160),
        due_date date,
        status character varying(20) NOT NULL,
        started_on date,
        finished_on date,
        CONSTRAINT pk_risk_actions PRIMARY KEY (id),
        CONSTRAINT ck_risk_actions_status CHECK (status IN ('planned', 'in_progress', 'completed')),
        CONSTRAINT fk_risk_actions_risks_risk_id FOREIGN KEY (risk_id) REFERENCES belek_quality_assurance.risks (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE TABLE belek_quality_assurance.risk_revisions (
        id uuid NOT NULL,
        risk_id uuid NOT NULL,
        revised_on date NOT NULL,
        impact smallint NOT NULL,
        probability smallint NOT NULL,
        description text,
        status character varying(20) NOT NULL,
        revised_by_user_id uuid,
        CONSTRAINT pk_risk_revisions PRIMARY KEY (id),
        CONSTRAINT ck_risk_revisions_impact CHECK (impact BETWEEN 1 AND 5),
        CONSTRAINT ck_risk_revisions_probability CHECK (probability BETWEEN 1 AND 5),
        CONSTRAINT fk_risk_revisions_risks_risk_id FOREIGN KEY (risk_id) REFERENCES belek_quality_assurance.risks (id) ON DELETE RESTRICT,
        CONSTRAINT fk_risk_revisions_users_revised_by_user_id FOREIGN KEY (revised_by_user_id) REFERENCES belek_quality_assurance.users (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    INSERT INTO belek_quality_assurance.document_types (id, is_active, name)
    VALUES ('00000000-0000-0000-0001-000000000201', TRUE, 'Yönetmelik');
    INSERT INTO belek_quality_assurance.document_types (id, is_active, name)
    VALUES ('00000000-0000-0000-0001-000000000202', TRUE, 'Yönerge');
    INSERT INTO belek_quality_assurance.document_types (id, is_active, name)
    VALUES ('00000000-0000-0000-0001-000000000203', TRUE, 'Prosedür');
    INSERT INTO belek_quality_assurance.document_types (id, is_active, name)
    VALUES ('00000000-0000-0000-0001-000000000204', TRUE, 'Politika');
    INSERT INTO belek_quality_assurance.document_types (id, is_active, name)
    VALUES ('00000000-0000-0000-0001-000000000205', TRUE, 'Görev Tanımı');
    INSERT INTO belek_quality_assurance.document_types (id, is_active, name)
    VALUES ('00000000-0000-0000-0001-000000000206', TRUE, 'Talimat');
    INSERT INTO belek_quality_assurance.document_types (id, is_active, name)
    VALUES ('00000000-0000-0000-0001-000000000207', TRUE, 'Form');
    INSERT INTO belek_quality_assurance.document_types (id, is_active, name)
    VALUES ('00000000-0000-0000-0001-000000000208', TRUE, 'Kalite El Kitabı');
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    INSERT INTO belek_quality_assurance.evaluation_types (id, description, is_active, name)
    VALUES ('00000000-0000-0000-0001-000000000301', NULL, TRUE, 'Öz Değerlendirme');
    INSERT INTO belek_quality_assurance.evaluation_types (id, description, is_active, name)
    VALUES ('00000000-0000-0000-0001-000000000302', NULL, TRUE, 'Birim İç Değerlendirme Raporu');
    INSERT INTO belek_quality_assurance.evaluation_types (id, description, is_active, name)
    VALUES ('00000000-0000-0000-0001-000000000303', NULL, TRUE, 'YGG Raporu');
    INSERT INTO belek_quality_assurance.evaluation_types (id, description, is_active, name)
    VALUES ('00000000-0000-0000-0001-000000000304', NULL, TRUE, 'Kurum İç Değerlendirme Raporu (KİDR)');
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    INSERT INTO belek_quality_assurance.internal_control_components (id, code, name)
    VALUES ('00000000-0000-0000-0001-000000000401', 'KOS', 'Kontrol Ortamı');
    INSERT INTO belek_quality_assurance.internal_control_components (id, code, name)
    VALUES ('00000000-0000-0000-0001-000000000402', 'RDS', 'Risk Değerlendirme');
    INSERT INTO belek_quality_assurance.internal_control_components (id, code, name)
    VALUES ('00000000-0000-0000-0001-000000000403', 'KFS', 'Kontrol Faaliyetleri');
    INSERT INTO belek_quality_assurance.internal_control_components (id, code, name)
    VALUES ('00000000-0000-0000-0001-000000000404', 'BİS', 'Bilgi ve İletişim');
    INSERT INTO belek_quality_assurance.internal_control_components (id, code, name)
    VALUES ('00000000-0000-0000-0001-000000000405', 'İS', 'İzleme');
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    INSERT INTO belek_quality_assurance.measurement_units (id, is_active, name)
    VALUES ('00000000-0000-0000-0001-000000000101', TRUE, 'Adet');
    INSERT INTO belek_quality_assurance.measurement_units (id, is_active, name)
    VALUES ('00000000-0000-0000-0001-000000000102', TRUE, 'Yüzde');
    INSERT INTO belek_quality_assurance.measurement_units (id, is_active, name)
    VALUES ('00000000-0000-0000-0001-000000000103', TRUE, 'Gün');
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    INSERT INTO belek_quality_assurance.permissions (id, code, name)
    VALUES ('20000000-0000-0000-0000-000000000001', 'units.manage', 'Birim yönetimi');
    INSERT INTO belek_quality_assurance.permissions (id, code, name)
    VALUES ('20000000-0000-0000-0000-000000000002', 'users.manage', 'Kullanıcı ve yetki yönetimi');
    INSERT INTO belek_quality_assurance.permissions (id, code, name)
    VALUES ('20000000-0000-0000-0000-000000000003', 'records.approve', 'Kayıt onaylama');
    INSERT INTO belek_quality_assurance.permissions (id, code, name)
    VALUES ('20000000-0000-0000-0000-000000000004', 'records.manage', 'Kalite kaydı ekleme ve düzenleme');
    INSERT INTO belek_quality_assurance.permissions (id, code, name)
    VALUES ('20000000-0000-0000-0000-000000000005', 'system.manage', 'Sistem tanımlarını yönetme');
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    INSERT INTO belek_quality_assurance.roles (id, code, is_active, name, name_en)
    VALUES ('10000000-0000-0000-0000-000000000001', 'sistem_yoneticisi', TRUE, 'Sistem Yöneticisi', NULL);
    INSERT INTO belek_quality_assurance.roles (id, code, is_active, name, name_en)
    VALUES ('10000000-0000-0000-0000-000000000002', 'kalite_yoneticisi', TRUE, 'Kalite Yöneticisi', NULL);
    INSERT INTO belek_quality_assurance.roles (id, code, is_active, name, name_en)
    VALUES ('10000000-0000-0000-0000-000000000003', 'birim_kullanicisi', TRUE, 'Birim Kullanıcısı', NULL);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    UPDATE belek_quality_assurance.units SET category = NULL
    WHERE id = '00000000-0000-0000-0000-000000000001';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    UPDATE belek_quality_assurance.units SET category = NULL
    WHERE id = '00000000-0000-0000-0000-000000000002';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    UPDATE belek_quality_assurance.units SET category = NULL
    WHERE id = '00000000-0000-0000-0000-000000000003';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    INSERT INTO belek_quality_assurance.role_permissions (permission_id, role_id)
    VALUES ('20000000-0000-0000-0000-000000000001', '10000000-0000-0000-0000-000000000001');
    INSERT INTO belek_quality_assurance.role_permissions (permission_id, role_id)
    VALUES ('20000000-0000-0000-0000-000000000002', '10000000-0000-0000-0000-000000000001');
    INSERT INTO belek_quality_assurance.role_permissions (permission_id, role_id)
    VALUES ('20000000-0000-0000-0000-000000000003', '10000000-0000-0000-0000-000000000001');
    INSERT INTO belek_quality_assurance.role_permissions (permission_id, role_id)
    VALUES ('20000000-0000-0000-0000-000000000004', '10000000-0000-0000-0000-000000000001');
    INSERT INTO belek_quality_assurance.role_permissions (permission_id, role_id)
    VALUES ('20000000-0000-0000-0000-000000000005', '10000000-0000-0000-0000-000000000001');
    INSERT INTO belek_quality_assurance.role_permissions (permission_id, role_id)
    VALUES ('20000000-0000-0000-0000-000000000001', '10000000-0000-0000-0000-000000000002');
    INSERT INTO belek_quality_assurance.role_permissions (permission_id, role_id)
    VALUES ('20000000-0000-0000-0000-000000000003', '10000000-0000-0000-0000-000000000002');
    INSERT INTO belek_quality_assurance.role_permissions (permission_id, role_id)
    VALUES ('20000000-0000-0000-0000-000000000004', '10000000-0000-0000-0000-000000000002');
    INSERT INTO belek_quality_assurance.role_permissions (permission_id, role_id)
    VALUES ('20000000-0000-0000-0000-000000000004', '10000000-0000-0000-0000-000000000003');
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    ALTER TABLE belek_quality_assurance.units ADD CONSTRAINT ck_units_category CHECK (category IS NULL OR category IN ('academic', 'administrative'));
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_activity_logs_created_at_utc ON belek_quality_assurance.activity_logs (created_at_utc);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_activity_logs_resource_key_record_id ON belek_quality_assurance.activity_logs (resource_key, record_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_activity_logs_unit_id ON belek_quality_assurance.activity_logs (unit_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_activity_logs_user_id ON belek_quality_assurance.activity_logs (user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_activity_plan_definitions_internal_control_standard_id ON belek_quality_assurance.activity_plan_definitions (internal_control_standard_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_activity_plan_definitions_process_id ON belek_quality_assurance.activity_plan_definitions (process_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE UNIQUE INDEX ix_activity_resources_short_name ON belek_quality_assurance.activity_resources (short_name);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE UNIQUE INDEX ix_administrative_target_values_target_id_unit_id_year ON belek_quality_assurance.administrative_target_values (target_id, unit_id, year);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_administrative_target_values_unit_id ON belek_quality_assurance.administrative_target_values (unit_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE UNIQUE INDEX ix_administrative_targets_code ON belek_quality_assurance.administrative_targets (code);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_administrative_targets_parent_id ON belek_quality_assurance.administrative_targets (parent_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_announcement_reads_user_id ON belek_quality_assurance.announcement_reads (user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_announcement_roles_role_id ON belek_quality_assurance.announcement_roles (role_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_announcements_created_by_user_id ON belek_quality_assurance.announcements (created_by_user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_announcements_publish_from ON belek_quality_assurance.announcements (publish_from);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_approval_logs_resource_key_record_id ON belek_quality_assurance.approval_logs (resource_key, record_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_approval_logs_user_id ON belek_quality_assurance.approval_logs (user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_attachments_owner_type_owner_id ON belek_quality_assurance.attachments (owner_type, owner_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_attachments_uploaded_by_user_id ON belek_quality_assurance.attachments (uploaded_by_user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_document_requests_document_id ON belek_quality_assurance.document_requests (document_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_document_requests_requested_by_user_id ON belek_quality_assurance.document_requests (requested_by_user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_document_requests_unit_id_year ON belek_quality_assurance.document_requests (unit_id, year);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE UNIQUE INDEX ix_document_types_name ON belek_quality_assurance.document_types (name);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_evaluation_committee_members_period_id ON belek_quality_assurance.evaluation_committee_members (period_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE UNIQUE INDEX ix_evaluation_committee_members_unit_id_period_id_user_id ON belek_quality_assurance.evaluation_committee_members (unit_id, period_id, user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_evaluation_committee_members_user_id ON belek_quality_assurance.evaluation_committee_members (user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_evaluation_reports_evaluation_type_id ON belek_quality_assurance.evaluation_reports (evaluation_type_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_evaluation_reports_period_id ON belek_quality_assurance.evaluation_reports (period_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_evaluation_reports_report_call_id ON belek_quality_assurance.evaluation_reports (report_call_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_evaluation_reports_unit_id_year ON belek_quality_assurance.evaluation_reports (unit_id, year);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_evaluation_reports_uploaded_by_user_id ON belek_quality_assurance.evaluation_reports (uploaded_by_user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE UNIQUE INDEX ix_evaluation_types_name ON belek_quality_assurance.evaluation_types (name);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE UNIQUE INDEX ix_finding_types_name ON belek_quality_assurance.finding_types (name);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE UNIQUE INDEX ix_improvement_areas_name ON belek_quality_assurance.improvement_areas (name);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_improvement_plans_finding_type_id ON belek_quality_assurance.improvement_plans (finding_type_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_improvement_plans_improvement_area_id ON belek_quality_assurance.improvement_plans (improvement_area_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_improvement_plans_process_id ON belek_quality_assurance.improvement_plans (process_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_improvement_plans_unit_id_year ON belek_quality_assurance.improvement_plans (unit_id, year);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE UNIQUE INDEX ix_internal_control_actions_period_id_code ON belek_quality_assurance.internal_control_actions (period_id, code) NULLS NOT DISTINCT;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_internal_control_actions_responsible_unit_id ON belek_quality_assurance.internal_control_actions (responsible_unit_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_internal_control_actions_sub_standard_id ON belek_quality_assurance.internal_control_actions (sub_standard_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE UNIQUE INDEX ix_internal_control_components_code ON belek_quality_assurance.internal_control_components (code);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE UNIQUE INDEX ix_internal_control_standards_code ON belek_quality_assurance.internal_control_standards (code);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_internal_control_standards_component_id ON belek_quality_assurance.internal_control_standards (component_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE UNIQUE INDEX ix_internal_control_sub_standards_code ON belek_quality_assurance.internal_control_sub_standards (code);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_internal_control_sub_standards_standard_id ON belek_quality_assurance.internal_control_sub_standards (standard_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_login_records_created_at_utc ON belek_quality_assurance.login_records (created_at_utc);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_login_records_user_id ON belek_quality_assurance.login_records (user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE UNIQUE INDEX ix_measurement_units_name ON belek_quality_assurance.measurement_units (name);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE UNIQUE INDEX ix_performance_parameter_values_parameter_id_year_period_no ON belek_quality_assurance.performance_parameter_values (parameter_id, year, period_no);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_performance_parameters_measurement_unit_id ON belek_quality_assurance.performance_parameters (measurement_unit_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_performance_parameters_process_id_unit_id ON belek_quality_assurance.performance_parameters (process_id, unit_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_performance_parameters_reporting_unit_id ON belek_quality_assurance.performance_parameters (reporting_unit_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_performance_parameters_reporting_user_id ON belek_quality_assurance.performance_parameters (reporting_user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_performance_parameters_strategic_indicator_id ON belek_quality_assurance.performance_parameters (strategic_indicator_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_performance_parameters_unit_id ON belek_quality_assurance.performance_parameters (unit_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE UNIQUE INDEX ix_periods_period_type_name ON belek_quality_assurance.periods (period_type, name);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE UNIQUE INDEX ux_permissions_code ON belek_quality_assurance.permissions (code);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE UNIQUE INDEX ix_process_relations_source_process_id_target_process_id ON belek_quality_assurance.process_relations (source_process_id, target_process_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_process_relations_target_process_id ON belek_quality_assurance.process_relations (target_process_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE UNIQUE INDEX ix_processes_code ON belek_quality_assurance.processes (code);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_processes_owner_unit_id ON belek_quality_assurance.processes (owner_unit_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_processes_parent_id ON belek_quality_assurance.processes (parent_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE UNIQUE INDEX ix_quality_document_codes_code ON belek_quality_assurance.quality_document_codes (code);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_quality_document_versions_created_by_user_id ON belek_quality_assurance.quality_document_versions (created_by_user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE UNIQUE INDEX ix_quality_document_versions_document_id_version_no ON belek_quality_assurance.quality_document_versions (document_id, version_no);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_quality_documents_document_type_id ON belek_quality_assurance.quality_documents (document_type_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_quality_documents_quality_document_code_id ON belek_quality_assurance.quality_documents (quality_document_code_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE UNIQUE INDEX ix_quality_documents_unit_id_code ON belek_quality_assurance.quality_documents (unit_id, code);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE UNIQUE INDEX ix_record_revisions_owner_type_owner_id_revision_no ON belek_quality_assurance.record_revisions (owner_type, owner_id, revision_no);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_record_revisions_revised_by_user_id ON belek_quality_assurance.record_revisions (revised_by_user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_report_call_units_unit_id ON belek_quality_assurance.report_call_units (unit_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE UNIQUE INDEX ix_report_calls_period_id_report_kind ON belek_quality_assurance.report_calls (period_id, report_kind);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_report_checklist_items_unit_id_year ON belek_quality_assurance.report_checklist_items (unit_id, year);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_risk_actions_risk_id ON belek_quality_assurance.risk_actions (risk_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_risk_revisions_revised_by_user_id ON belek_quality_assurance.risk_revisions (revised_by_user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_risk_revisions_risk_id_revised_on ON belek_quality_assurance.risk_revisions (risk_id, revised_on);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_risks_activity_id ON belek_quality_assurance.risks (activity_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_risks_administrative_target_id ON belek_quality_assurance.risks (administrative_target_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_risks_performance_parameter_id ON belek_quality_assurance.risks (performance_parameter_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_risks_process_id ON belek_quality_assurance.risks (process_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_risks_risk_type_unit_id ON belek_quality_assurance.risks (risk_type, unit_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_risks_strategic_indicator_id ON belek_quality_assurance.risks (strategic_indicator_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_risks_unit_id ON belek_quality_assurance.risks (unit_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_role_permissions_permission_id ON belek_quality_assurance.role_permissions (permission_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE UNIQUE INDEX ux_roles_code ON belek_quality_assurance.roles (code);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_service_standards_unit_id ON belek_quality_assurance.service_standards (unit_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE UNIQUE INDEX ix_stakeholder_relation_tables_unit_id_year ON belek_quality_assurance.stakeholder_relation_tables (unit_id, year);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE UNIQUE INDEX ix_stakeholders_name ON belek_quality_assurance.stakeholders (name);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE UNIQUE INDEX ix_strategic_aims_strategic_plan_id_code ON belek_quality_assurance.strategic_aims (strategic_plan_id, code);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE UNIQUE INDEX ix_strategic_goals_aim_id_code ON belek_quality_assurance.strategic_goals (aim_id, code);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_strategic_indicator_units_unit_id ON belek_quality_assurance.strategic_indicator_units (unit_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE UNIQUE INDEX ix_strategic_indicator_values_indicator_id_unit_id_year ON belek_quality_assurance.strategic_indicator_values (indicator_id, unit_id, year) NULLS NOT DISTINCT;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_strategic_indicator_values_unit_id ON belek_quality_assurance.strategic_indicator_values (unit_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE UNIQUE INDEX ix_strategic_indicators_goal_id_code ON belek_quality_assurance.strategic_indicators (goal_id, code);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_survey_results_survey_type_year ON belek_quality_assurance.survey_results (survey_type, year);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_survey_results_unit_id ON belek_quality_assurance.survey_results (unit_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE UNIQUE INDEX ix_titles_name ON belek_quality_assurance.titles (name);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_unit_activities_approved_by_user_id ON belek_quality_assurance.unit_activities (approved_by_user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_unit_activities_definition_id ON belek_quality_assurance.unit_activities (definition_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_unit_activities_process_id ON belek_quality_assurance.unit_activities (process_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_unit_activities_strategic_goal_id ON belek_quality_assurance.unit_activities (strategic_goal_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_unit_activities_unit_id_year ON belek_quality_assurance.unit_activities (unit_id, year);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE UNIQUE INDEX ix_unit_activity_months_activity_id_month ON belek_quality_assurance.unit_activity_months (activity_id, month);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_unit_activity_resources_resource_id ON belek_quality_assurance.unit_activity_resources (resource_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_user_roles_role_id ON belek_quality_assurance.user_roles (role_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_user_roles_unit_id ON belek_quality_assurance.user_roles (unit_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE UNIQUE INDEX ux_user_roles_user_role_unit ON belek_quality_assurance.user_roles (user_id, role_id, unit_id) NULLS NOT DISTINCT;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_user_sessions_expires_at_utc ON belek_quality_assurance.user_sessions (expires_at_utc);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_user_sessions_user_id ON belek_quality_assurance.user_sessions (user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE UNIQUE INDEX ux_user_sessions_token_hash ON belek_quality_assurance.user_sessions (token_hash);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_users_title_id ON belek_quality_assurance.users (title_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE UNIQUE INDEX ux_users_email ON belek_quality_assurance.users (email);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE UNIQUE INDEX ux_users_username ON belek_quality_assurance.users (username);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE UNIQUE INDEX ix_workflow_steps_workflow_id_step_no ON belek_quality_assurance.workflow_steps (workflow_id, step_no);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    CREATE INDEX ix_workflows_process_id ON belek_quality_assurance.workflows (process_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM belek_quality_assurance.__ef_migrations_history WHERE "migration_id" = '20261209102851_AddIdentityAndQualityModules') THEN
    INSERT INTO belek_quality_assurance.__ef_migrations_history (migration_id, product_version)
    VALUES ('20261209102851_AddIdentityAndQualityModules', '10.0.4');
    END IF;
END $EF$;
COMMIT;

