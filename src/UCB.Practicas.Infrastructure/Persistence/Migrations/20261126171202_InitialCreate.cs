using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace UCB.Practicas.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "careers");

            migrationBuilder.EnsureSchema(
                name: "monitoring");

            migrationBuilder.EnsureSchema(
                name: "career_config");

            migrationBuilder.EnsureSchema(
                name: "companies");

            migrationBuilder.EnsureSchema(
                name: "documents");

            migrationBuilder.EnsureSchema(
                name: "evaluation");

            migrationBuilder.EnsureSchema(
                name: "internships");

            migrationBuilder.EnsureSchema(
                name: "identity");

            migrationBuilder.EnsureSchema(
                name: "users");

            migrationBuilder.CreateTable(
                name: "academic_periods",
                schema: "careers",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    name = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    starts_on = table.Column<DateOnly>(type: "date", nullable: false),
                    ends_on = table.Column<DateOnly>(type: "date", nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_academic_periods", x => x.id);
                    table.CheckConstraint("ck_academic_periods_dates", "ends_on > starts_on");
                });

            migrationBuilder.CreateTable(
                name: "careers",
                schema: "careers",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_careers", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "companies",
                schema: "companies",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    legal_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    trade_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    tax_id = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    sector = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    address = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    city = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    phone = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    contact_email = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_companies", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "roles",
                schema: "identity",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    name = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_roles", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "users",
                schema: "users",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    email = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: false),
                    password_hash = table.Column<string>(type: "text", nullable: false),
                    first_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    last_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    document_number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    phone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    last_login_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_users", x => x.id);
                    table.CheckConstraint("ck_users_email_lowercase", "email = lower(email)");
                });

            migrationBuilder.CreateTable(
                name: "career_configurations",
                schema: "career_config",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    career_id = table.Column<Guid>(type: "uuid", nullable: false),
                    academic_period_id = table.Column<Guid>(type: "uuid", nullable: false),
                    version = table.Column<int>(type: "integer", nullable: false),
                    required_hours = table.Column<int>(type: "integer", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    created_by_id = table.Column<Guid>(type: "uuid", nullable: false),
                    activated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_career_configurations", x => x.id);
                    table.UniqueConstraint("ak_career_configurations_id_career", x => new { x.id, x.career_id });
                    table.CheckConstraint("ck_career_configurations_hours", "required_hours > 0");
                    table.CheckConstraint("ck_career_configurations_status", "status IN ('Draft', 'Active', 'Archived')");
                    table.CheckConstraint("ck_career_configurations_version", "version > 0");
                    table.ForeignKey(
                        name: "fk_career_configurations_academic_periods_academic_period_id",
                        column: x => x.academic_period_id,
                        principalSchema: "careers",
                        principalTable: "academic_periods",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_career_configurations_careers_career_id",
                        column: x => x.career_id,
                        principalSchema: "careers",
                        principalTable: "careers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_career_configurations_users_created_by_id",
                        column: x => x.created_by_id,
                        principalSchema: "users",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "company_tutors",
                schema: "companies",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    position = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_company_tutors", x => x.id);
                    table.UniqueConstraint("ak_company_tutors_id_company", x => new { x.id, x.company_id });
                    table.ForeignKey(
                        name: "fk_company_tutors_companies_company_id",
                        column: x => x.company_id,
                        principalSchema: "companies",
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_company_tutors_users_user_id",
                        column: x => x.user_id,
                        principalSchema: "users",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "refresh_tokens",
                schema: "identity",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    token_hash = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    revoked_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    replaced_by_id = table.Column<Guid>(type: "uuid", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_refresh_tokens", x => x.id);
                    table.ForeignKey(
                        name: "fk_refresh_tokens_refresh_tokens_replaced_by_id",
                        column: x => x.replaced_by_id,
                        principalSchema: "identity",
                        principalTable: "refresh_tokens",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_refresh_tokens_users_user_id",
                        column: x => x.user_id,
                        principalSchema: "users",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user_careers",
                schema: "users",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    career_id = table.Column<Guid>(type: "uuid", nullable: false),
                    student_code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_careers", x => x.id);
                    table.UniqueConstraint("ak_user_careers_user_career", x => new { x.user_id, x.career_id });
                    table.ForeignKey(
                        name: "fk_user_careers_careers_career_id",
                        column: x => x.career_id,
                        principalSchema: "careers",
                        principalTable: "careers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_user_careers_users_user_id",
                        column: x => x.user_id,
                        principalSchema: "users",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "evaluation_criteria",
                schema: "career_config",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    career_configuration_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    scope = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    max_score = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_evaluation_criteria", x => x.id);
                    table.CheckConstraint("ck_evaluation_criteria_max_score", "max_score > 0");
                    table.CheckConstraint("ck_evaluation_criteria_scope", "scope IN ('Company', 'Academic')");
                    table.CheckConstraint("ck_evaluation_criteria_sort_order", "sort_order >= 0");
                    table.ForeignKey(
                        name: "fk_evaluation_criteria_career_configurations_career_configurat",
                        column: x => x.career_configuration_id,
                        principalSchema: "career_config",
                        principalTable: "career_configurations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "requirements",
                schema: "career_config",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    career_configuration_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    requires_document = table.Column<bool>(type: "boolean", nullable: false),
                    is_mandatory = table.Column<bool>(type: "boolean", nullable: false),
                    allowed_formats = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    max_size_mb = table.Column<int>(type: "integer", nullable: true),
                    sort_order = table.Column<int>(type: "integer", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_requirements", x => x.id);
                    table.UniqueConstraint("ak_requirements_id_configuration", x => new { x.id, x.career_configuration_id });
                    table.CheckConstraint("ck_requirements_max_size", "max_size_mb IS NULL OR max_size_mb > 0");
                    table.CheckConstraint("ck_requirements_sort_order", "sort_order >= 0");
                    table.ForeignKey(
                        name: "fk_requirements_career_configurations_career_configuration_id",
                        column: x => x.career_configuration_id,
                        principalSchema: "career_config",
                        principalTable: "career_configurations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "practices",
                schema: "internships",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    student_id = table.Column<Guid>(type: "uuid", nullable: false),
                    career_id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_tutor_id = table.Column<Guid>(type: "uuid", nullable: true),
                    career_teacher_id = table.Column<Guid>(type: "uuid", nullable: true),
                    career_configuration_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    start_date = table.Column<DateOnly>(type: "date", nullable: false),
                    end_date = table.Column<DateOnly>(type: "date", nullable: false),
                    actual_start_date = table.Column<DateOnly>(type: "date", nullable: true),
                    actual_end_date = table.Column<DateOnly>(type: "date", nullable: true),
                    required_hours = table.Column<int>(type: "integer", nullable: false),
                    modality = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_practices", x => x.id);
                    table.UniqueConstraint("ak_practices_id_configuration", x => new { x.id, x.career_configuration_id });
                    table.CheckConstraint("ck_practices_actual_dates", "actual_end_date IS NULL OR actual_start_date IS NULL OR actual_end_date >= actual_start_date");
                    table.CheckConstraint("ck_practices_dates", "end_date > start_date");
                    table.CheckConstraint("ck_practices_modality", "modality IN ('Onsite', 'Remote', 'Hybrid')");
                    table.CheckConstraint("ck_practices_required_hours", "required_hours > 0");
                    table.CheckConstraint("ck_practices_status", "status IN ('Registered', 'InProgress', 'Finished', 'Approved', 'Rejected', 'Cancelled')");
                    table.ForeignKey(
                        name: "fk_practices_career_configurations_career_configuration_id_car",
                        columns: x => new { x.career_configuration_id, x.career_id },
                        principalSchema: "career_config",
                        principalTable: "career_configurations",
                        principalColumns: new[] { "id", "career_id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_practices_careers_career_id",
                        column: x => x.career_id,
                        principalSchema: "careers",
                        principalTable: "careers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_practices_companies_company_id",
                        column: x => x.company_id,
                        principalSchema: "companies",
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_practices_company_tutors_company_tutor_id_company_id",
                        columns: x => new { x.company_tutor_id, x.company_id },
                        principalSchema: "companies",
                        principalTable: "company_tutors",
                        principalColumns: new[] { "id", "company_id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_practices_user_careers_career_teacher_id_career_id",
                        columns: x => new { x.career_teacher_id, x.career_id },
                        principalSchema: "users",
                        principalTable: "user_careers",
                        principalColumns: new[] { "user_id", "career_id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_practices_user_careers_student_id_career_id",
                        columns: x => new { x.student_id, x.career_id },
                        principalSchema: "users",
                        principalTable: "user_careers",
                        principalColumns: new[] { "user_id", "career_id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "user_roles",
                schema: "identity",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    role_id = table.Column<Guid>(type: "uuid", nullable: false),
                    career_id = table.Column<Guid>(type: "uuid", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    assigned_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_roles", x => x.id);
                    table.ForeignKey(
                        name: "fk_user_roles_roles_role_id",
                        column: x => x.role_id,
                        principalSchema: "identity",
                        principalTable: "roles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_user_roles_user_careers_user_id_career_id",
                        columns: x => new { x.user_id, x.career_id },
                        principalSchema: "users",
                        principalTable: "user_careers",
                        principalColumns: new[] { "user_id", "career_id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_user_roles_users_user_id",
                        column: x => x.user_id,
                        principalSchema: "users",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "activities",
                schema: "monitoring",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    activity_date = table.Column<DateOnly>(type: "date", nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    hours = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    review_note = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    approved_by_id = table.Column<Guid>(type: "uuid", nullable: true),
                    approved_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_activities", x => x.id);
                    table.CheckConstraint("ck_activities_description", "length(trim(description)) > 0");
                    table.CheckConstraint("ck_activities_hours", "hours > 0 AND hours <= 24");
                    table.CheckConstraint("ck_activities_status", "status IN ('Recorded', 'Approved', 'Rejected')");
                    table.ForeignKey(
                        name: "fk_activities_practices_practice_id",
                        column: x => x.practice_id,
                        principalSchema: "internships",
                        principalTable: "practices",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_activities_users_approved_by_id",
                        column: x => x.approved_by_id,
                        principalSchema: "users",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "documents",
                schema: "documents",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    requirement_id = table.Column<Guid>(type: "uuid", nullable: false),
                    career_configuration_id = table.Column<Guid>(type: "uuid", nullable: false),
                    version = table.Column<int>(type: "integer", nullable: false),
                    original_file_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    storage_path = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    content_type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    size_bytes = table.Column<long>(type: "bigint", nullable: false),
                    sha256 = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    review_note = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    uploaded_by_id = table.Column<Guid>(type: "uuid", nullable: false),
                    uploaded_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    reviewed_by_id = table.Column<Guid>(type: "uuid", nullable: true),
                    reviewed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_documents", x => x.id);
                    table.CheckConstraint("ck_documents_sha256", "length(sha256) = 64");
                    table.CheckConstraint("ck_documents_size", "size_bytes > 0");
                    table.CheckConstraint("ck_documents_status", "status IN ('Pending', 'Approved', 'Rejected', 'Replaced')");
                    table.CheckConstraint("ck_documents_version", "version > 0");
                    table.ForeignKey(
                        name: "fk_documents_practices_practice_id_career_configuration_id",
                        columns: x => new { x.practice_id, x.career_configuration_id },
                        principalSchema: "internships",
                        principalTable: "practices",
                        principalColumns: new[] { "id", "career_configuration_id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_documents_requirements_requirement_id_career_configuration_",
                        columns: x => new { x.requirement_id, x.career_configuration_id },
                        principalSchema: "career_config",
                        principalTable: "requirements",
                        principalColumns: new[] { "id", "career_configuration_id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_documents_users_reviewed_by_id",
                        column: x => x.reviewed_by_id,
                        principalSchema: "users",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_documents_users_uploaded_by_id",
                        column: x => x.uploaded_by_id,
                        principalSchema: "users",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "evaluations",
                schema: "evaluation",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    evaluator_id = table.Column<Guid>(type: "uuid", nullable: false),
                    type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    score = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    max_score = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    comments = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    evaluated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_evaluations", x => x.id);
                    table.CheckConstraint("ck_evaluations_max_score", "max_score > 0");
                    table.CheckConstraint("ck_evaluations_score", "score >= 0 AND score <= max_score");
                    table.CheckConstraint("ck_evaluations_type", "type IN ('Company', 'Academic')");
                    table.ForeignKey(
                        name: "fk_evaluations_practices_practice_id",
                        column: x => x.practice_id,
                        principalSchema: "internships",
                        principalTable: "practices",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_evaluations_users_evaluator_id",
                        column: x => x.evaluator_id,
                        principalSchema: "users",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "follow_ups",
                schema: "monitoring",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    practice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    author_id = table.Column<Guid>(type: "uuid", nullable: false),
                    scope = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    content = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    follow_up_date = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_follow_ups", x => x.id);
                    table.CheckConstraint("ck_follow_ups_content", "length(trim(content)) > 0");
                    table.CheckConstraint("ck_follow_ups_scope", "scope IN ('Academic', 'Company')");
                    table.ForeignKey(
                        name: "fk_follow_ups_practices_practice_id",
                        column: x => x.practice_id,
                        principalSchema: "internships",
                        principalTable: "practices",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_follow_ups_users_author_id",
                        column: x => x.author_id,
                        principalSchema: "users",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "evaluation_scores",
                schema: "evaluation",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    evaluation_id = table.Column<Guid>(type: "uuid", nullable: false),
                    criterion_id = table.Column<Guid>(type: "uuid", nullable: false),
                    score = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    comments = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_evaluation_scores", x => x.id);
                    table.CheckConstraint("ck_evaluation_scores_score", "score >= 0");
                    table.ForeignKey(
                        name: "fk_evaluation_scores_evaluation_criteria_criterion_id",
                        column: x => x.criterion_id,
                        principalSchema: "career_config",
                        principalTable: "evaluation_criteria",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_evaluation_scores_evaluations_evaluation_id",
                        column: x => x.evaluation_id,
                        principalSchema: "evaluation",
                        principalTable: "evaluations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                schema: "identity",
                table: "roles",
                columns: new[] { "id", "code", "created_at", "is_active", "name", "updated_at" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000001"), "ADMIN", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, "Administrador", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("00000000-0000-0000-0000-000000000002"), "CAREER_TEACHER", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, "Docente encargado", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("00000000-0000-0000-0000-000000000003"), "CAREER_DIRECTOR", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, "Director de carrera", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("00000000-0000-0000-0000-000000000004"), "STUDENT", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, "Estudiante", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("00000000-0000-0000-0000-000000000005"), "COMPANY_TUTOR", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, "Tutor empresarial", new DateTimeOffset(new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) }
                });

            migrationBuilder.CreateIndex(
                name: "ux_academic_periods_code",
                schema: "careers",
                table: "academic_periods",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_activities_approved_by_id",
                schema: "monitoring",
                table: "activities",
                column: "approved_by_id");

            migrationBuilder.CreateIndex(
                name: "ix_activities_practice_date",
                schema: "monitoring",
                table: "activities",
                columns: new[] { "practice_id", "activity_date" });

            migrationBuilder.CreateIndex(
                name: "ix_career_configurations_academic_period_id",
                schema: "career_config",
                table: "career_configurations",
                column: "academic_period_id");

            migrationBuilder.CreateIndex(
                name: "ix_career_configurations_created_by_id",
                schema: "career_config",
                table: "career_configurations",
                column: "created_by_id");

            migrationBuilder.CreateIndex(
                name: "ux_career_configurations_active",
                schema: "career_config",
                table: "career_configurations",
                columns: new[] { "career_id", "academic_period_id" },
                unique: true,
                filter: "status = 'Active'");

            migrationBuilder.CreateIndex(
                name: "ux_career_configurations_version",
                schema: "career_config",
                table: "career_configurations",
                columns: new[] { "career_id", "academic_period_id", "version" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_careers_code",
                schema: "careers",
                table: "careers",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_companies_tax_id",
                schema: "companies",
                table: "companies",
                column: "tax_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_company_tutors_user_id",
                schema: "companies",
                table: "company_tutors",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ux_company_tutors_company_user",
                schema: "companies",
                table: "company_tutors",
                columns: new[] { "company_id", "user_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_documents_practice_id_career_configuration_id",
                schema: "documents",
                table: "documents",
                columns: new[] { "practice_id", "career_configuration_id" });

            migrationBuilder.CreateIndex(
                name: "ix_documents_practice_status",
                schema: "documents",
                table: "documents",
                columns: new[] { "practice_id", "status" });

            migrationBuilder.CreateIndex(
                name: "ix_documents_requirement_id_career_configuration_id",
                schema: "documents",
                table: "documents",
                columns: new[] { "requirement_id", "career_configuration_id" });

            migrationBuilder.CreateIndex(
                name: "ix_documents_reviewed_by_id",
                schema: "documents",
                table: "documents",
                column: "reviewed_by_id");

            migrationBuilder.CreateIndex(
                name: "ix_documents_uploaded_by_id",
                schema: "documents",
                table: "documents",
                column: "uploaded_by_id");

            migrationBuilder.CreateIndex(
                name: "ux_documents_current",
                schema: "documents",
                table: "documents",
                columns: new[] { "practice_id", "requirement_id" },
                unique: true,
                filter: "status <> 'Replaced'");

            migrationBuilder.CreateIndex(
                name: "ux_documents_version",
                schema: "documents",
                table: "documents",
                columns: new[] { "practice_id", "requirement_id", "version" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_evaluation_criteria_name",
                schema: "career_config",
                table: "evaluation_criteria",
                columns: new[] { "career_configuration_id", "scope", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_evaluation_scores_criterion_id",
                schema: "evaluation",
                table: "evaluation_scores",
                column: "criterion_id");

            migrationBuilder.CreateIndex(
                name: "ux_evaluation_scores_criterion",
                schema: "evaluation",
                table: "evaluation_scores",
                columns: new[] { "evaluation_id", "criterion_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_evaluations_evaluator_id",
                schema: "evaluation",
                table: "evaluations",
                column: "evaluator_id");

            migrationBuilder.CreateIndex(
                name: "ux_evaluations_practice_type",
                schema: "evaluation",
                table: "evaluations",
                columns: new[] { "practice_id", "type" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_follow_ups_author_id",
                schema: "monitoring",
                table: "follow_ups",
                column: "author_id");

            migrationBuilder.CreateIndex(
                name: "ix_follow_ups_practice_id",
                schema: "monitoring",
                table: "follow_ups",
                column: "practice_id");

            migrationBuilder.CreateIndex(
                name: "ix_practices_career_configuration_id_career_id",
                schema: "internships",
                table: "practices",
                columns: new[] { "career_configuration_id", "career_id" });

            migrationBuilder.CreateIndex(
                name: "ix_practices_career_status",
                schema: "internships",
                table: "practices",
                columns: new[] { "career_id", "status" });

            migrationBuilder.CreateIndex(
                name: "ix_practices_career_teacher_id_career_id",
                schema: "internships",
                table: "practices",
                columns: new[] { "career_teacher_id", "career_id" });

            migrationBuilder.CreateIndex(
                name: "ix_practices_company_id",
                schema: "internships",
                table: "practices",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "ix_practices_company_tutor",
                schema: "internships",
                table: "practices",
                column: "company_tutor_id");

            migrationBuilder.CreateIndex(
                name: "ix_practices_company_tutor_id_company_id",
                schema: "internships",
                table: "practices",
                columns: new[] { "company_tutor_id", "company_id" });

            migrationBuilder.CreateIndex(
                name: "ix_practices_student_created",
                schema: "internships",
                table: "practices",
                columns: new[] { "student_id", "created_at" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "ix_practices_student_id_career_id",
                schema: "internships",
                table: "practices",
                columns: new[] { "student_id", "career_id" });

            migrationBuilder.CreateIndex(
                name: "ix_refresh_tokens_replaced_by_id",
                schema: "identity",
                table: "refresh_tokens",
                column: "replaced_by_id");

            migrationBuilder.CreateIndex(
                name: "ix_refresh_tokens_user_id",
                schema: "identity",
                table: "refresh_tokens",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ux_refresh_tokens_hash",
                schema: "identity",
                table: "refresh_tokens",
                column: "token_hash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_requirements_name",
                schema: "career_config",
                table: "requirements",
                columns: new[] { "career_configuration_id", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_roles_code",
                schema: "identity",
                table: "roles",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_user_careers_student_code",
                schema: "users",
                table: "user_careers",
                columns: new[] { "career_id", "student_code" },
                unique: true,
                filter: "student_code IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_user_roles_career_id",
                schema: "identity",
                table: "user_roles",
                column: "career_id");

            migrationBuilder.CreateIndex(
                name: "ix_user_roles_role_id",
                schema: "identity",
                table: "user_roles",
                column: "role_id");

            migrationBuilder.CreateIndex(
                name: "ix_user_roles_user_id",
                schema: "identity",
                table: "user_roles",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_user_roles_user_id_career_id",
                schema: "identity",
                table: "user_roles",
                columns: new[] { "user_id", "career_id" });

            migrationBuilder.CreateIndex(
                name: "ux_user_roles_user_role_career",
                schema: "identity",
                table: "user_roles",
                columns: new[] { "user_id", "role_id", "career_id" },
                unique: true)
                .Annotation("Npgsql:NullsDistinct", false);

            migrationBuilder.CreateIndex(
                name: "ux_users_document_number",
                schema: "users",
                table: "users",
                column: "document_number",
                unique: true,
                filter: "document_number IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ux_users_email",
                schema: "users",
                table: "users",
                column: "email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "activities",
                schema: "monitoring");

            migrationBuilder.DropTable(
                name: "documents",
                schema: "documents");

            migrationBuilder.DropTable(
                name: "evaluation_scores",
                schema: "evaluation");

            migrationBuilder.DropTable(
                name: "follow_ups",
                schema: "monitoring");

            migrationBuilder.DropTable(
                name: "refresh_tokens",
                schema: "identity");

            migrationBuilder.DropTable(
                name: "user_roles",
                schema: "identity");

            migrationBuilder.DropTable(
                name: "requirements",
                schema: "career_config");

            migrationBuilder.DropTable(
                name: "evaluation_criteria",
                schema: "career_config");

            migrationBuilder.DropTable(
                name: "evaluations",
                schema: "evaluation");

            migrationBuilder.DropTable(
                name: "roles",
                schema: "identity");

            migrationBuilder.DropTable(
                name: "practices",
                schema: "internships");

            migrationBuilder.DropTable(
                name: "career_configurations",
                schema: "career_config");

            migrationBuilder.DropTable(
                name: "company_tutors",
                schema: "companies");

            migrationBuilder.DropTable(
                name: "user_careers",
                schema: "users");

            migrationBuilder.DropTable(
                name: "academic_periods",
                schema: "careers");

            migrationBuilder.DropTable(
                name: "companies",
                schema: "companies");

            migrationBuilder.DropTable(
                name: "careers",
                schema: "careers");

            migrationBuilder.DropTable(
                name: "users",
                schema: "users");
        }
    }
}
