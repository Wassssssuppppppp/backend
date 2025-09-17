using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MKK.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "mikro");

            migrationBuilder.CreateSequence(
                name: "gen_admin",
                schema: "mikro");

            migrationBuilder.CreateSequence(
                name: "gen_appraiser",
                schema: "mikro");

            migrationBuilder.CreateSequence(
                name: "gen_approved_loan_status",
                schema: "mikro");

            migrationBuilder.CreateSequence(
                name: "gen_assistant",
                schema: "mikro");

            migrationBuilder.CreateSequence(
                name: "gen_bki",
                schema: "mikro");

            migrationBuilder.CreateSequence(
                name: "gen_bki_status",
                schema: "mikro");

            migrationBuilder.CreateSequence(
                name: "gen_borrower",
                schema: "mikro");

            migrationBuilder.CreateSequence(
                name: "gen_car",
                schema: "mikro");

            migrationBuilder.CreateSequence(
                name: "gen_loan",
                schema: "mikro");

            migrationBuilder.CreateSequence(
                name: "gen_loan_application_status",
                schema: "mikro");

            migrationBuilder.CreateSequence(
                name: "gen_payment",
                schema: "mikro");

            migrationBuilder.CreateSequence(
                name: "gen_term",
                schema: "mikro");

            migrationBuilder.CreateTable(
                name: "administrators",
                schema: "mikro",
                columns: table => new
                {
                    administrator_id = table.Column<int>(type: "integer", nullable: false),
                    fio = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    phone = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("administrators_pkey", x => x.administrator_id);
                });

            migrationBuilder.CreateTable(
                name: "appraisers",
                schema: "mikro",
                columns: table => new
                {
                    appraiser_id = table.Column<int>(type: "integer", nullable: false),
                    fio = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    phone = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("appraisers_pkey", x => x.appraiser_id);
                });

            migrationBuilder.CreateTable(
                name: "approved_loan_status",
                schema: "mikro",
                columns: table => new
                {
                    approved_loan_status_id = table.Column<int>(type: "integer", nullable: false),
                    status_name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("approved_loan_status_pkey", x => x.approved_loan_status_id);
                });

            migrationBuilder.CreateTable(
                name: "assistants",
                schema: "mikro",
                columns: table => new
                {
                    assistant_id = table.Column<int>(type: "integer", nullable: false),
                    fio = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    phone = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("assistants_pkey", x => x.assistant_id);
                });

            migrationBuilder.CreateTable(
                name: "bki_status",
                schema: "mikro",
                columns: table => new
                {
                    bki_status_id = table.Column<int>(type: "integer", nullable: false),
                    status_name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("bki_status_pkey", x => x.bki_status_id);
                });

            migrationBuilder.CreateTable(
                name: "car_status",
                schema: "mikro",
                columns: table => new
                {
                    car_status_id = table.Column<int>(type: "integer", nullable: false),
                    status_name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("car_status_pkey", x => x.car_status_id);
                });

            migrationBuilder.CreateTable(
                name: "loan_application_status",
                schema: "mikro",
                columns: table => new
                {
                    loan_application_status_id = table.Column<int>(type: "integer", nullable: false),
                    status_name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("loan_application_status_pkey", x => x.loan_application_status_id);
                });

            migrationBuilder.CreateTable(
                name: "loan_terms",
                schema: "mikro",
                columns: table => new
                {
                    loan_terms_id = table.Column<int>(type: "integer", nullable: false),
                    interest_rate = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    loan_term = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("loan_terms_pkey", x => x.loan_terms_id);
                });

            migrationBuilder.CreateTable(
                name: "bki",
                schema: "mikro",
                columns: table => new
                {
                    bki_id = table.Column<int>(type: "integer", nullable: false),
                    rating = table.Column<int>(type: "integer", nullable: false),
                    bki_status_id = table.Column<int>(type: "integer", nullable: false),
                    report_date = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("bki_pkey", x => x.bki_id);
                    table.ForeignKey(
                        name: "bki_bki_status_id_fkey",
                        column: x => x.bki_status_id,
                        principalSchema: "mikro",
                        principalTable: "bki_status",
                        principalColumn: "bki_status_id");
                });

            migrationBuilder.CreateTable(
                name: "car_registry",
                schema: "mikro",
                columns: table => new
                {
                    car_id = table.Column<int>(type: "integer", nullable: false),
                    model = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    year_of_production = table.Column<int>(type: "integer", nullable: false),
                    cost = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    appraiser_id = table.Column<int>(type: "integer", nullable: false),
                    car_status_id = table.Column<int>(type: "integer", nullable: true, defaultValueSql: "2")
                },
                constraints: table =>
                {
                    table.PrimaryKey("car_registry_pkey", x => x.car_id);
                    table.ForeignKey(
                        name: "car_registry_appraiser_id_fkey",
                        column: x => x.appraiser_id,
                        principalSchema: "mikro",
                        principalTable: "appraisers",
                        principalColumn: "appraiser_id");
                    table.ForeignKey(
                        name: "car_registry_car_status_id_fkey",
                        column: x => x.car_status_id,
                        principalSchema: "mikro",
                        principalTable: "car_status",
                        principalColumn: "car_status_id");
                });

            migrationBuilder.CreateTable(
                name: "borrowers",
                schema: "mikro",
                columns: table => new
                {
                    borrower_id = table.Column<int>(type: "integer", nullable: false),
                    fio = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    phone = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    passport_details = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    bki_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("borrowers_pkey", x => x.borrower_id);
                    table.ForeignKey(
                        name: "borrowers_bki_id_fkey",
                        column: x => x.bki_id,
                        principalSchema: "mikro",
                        principalTable: "bki",
                        principalColumn: "bki_id");
                });

            migrationBuilder.CreateTable(
                name: "loan_applications",
                schema: "mikro",
                columns: table => new
                {
                    loan_id = table.Column<int>(type: "integer", nullable: false),
                    loan_amount = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    loan_terms_id = table.Column<int>(type: "integer", nullable: false),
                    submission_date = table.Column<DateOnly>(type: "date", nullable: false),
                    borrower_id = table.Column<int>(type: "integer", nullable: false),
                    administrator_id = table.Column<int>(type: "integer", nullable: false),
                    assistant_id = table.Column<int>(type: "integer", nullable: false),
                    car_id = table.Column<int>(type: "integer", nullable: false),
                    loan_application_status_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("loan_applications_pkey", x => x.loan_id);
                    table.ForeignKey(
                        name: "loan_applications_administrator_id_fkey",
                        column: x => x.administrator_id,
                        principalSchema: "mikro",
                        principalTable: "administrators",
                        principalColumn: "administrator_id");
                    table.ForeignKey(
                        name: "loan_applications_assistant_id_fkey",
                        column: x => x.assistant_id,
                        principalSchema: "mikro",
                        principalTable: "assistants",
                        principalColumn: "assistant_id");
                    table.ForeignKey(
                        name: "loan_applications_borrower_id_fkey",
                        column: x => x.borrower_id,
                        principalSchema: "mikro",
                        principalTable: "borrowers",
                        principalColumn: "borrower_id");
                    table.ForeignKey(
                        name: "loan_applications_car_id_fkey",
                        column: x => x.car_id,
                        principalSchema: "mikro",
                        principalTable: "car_registry",
                        principalColumn: "car_id");
                    table.ForeignKey(
                        name: "loan_applications_loan_application_status_id_fkey",
                        column: x => x.loan_application_status_id,
                        principalSchema: "mikro",
                        principalTable: "loan_application_status",
                        principalColumn: "loan_application_status_id");
                    table.ForeignKey(
                        name: "loan_applications_loan_terms_id_fkey",
                        column: x => x.loan_terms_id,
                        principalSchema: "mikro",
                        principalTable: "loan_terms",
                        principalColumn: "loan_terms_id");
                });

            migrationBuilder.CreateTable(
                name: "approved_loans",
                schema: "mikro",
                columns: table => new
                {
                    loan_id = table.Column<int>(type: "integer", nullable: false),
                    loan_amount = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    approved_loan_status_id = table.Column<int>(type: "integer", nullable: false),
                    approval_date = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("approved_loans_pkey", x => x.loan_id);
                    table.ForeignKey(
                        name: "approved_loans_approved_loan_status_id_fkey",
                        column: x => x.approved_loan_status_id,
                        principalSchema: "mikro",
                        principalTable: "approved_loan_status",
                        principalColumn: "approved_loan_status_id");
                    table.ForeignKey(
                        name: "approved_loans_loan_id_fkey",
                        column: x => x.loan_id,
                        principalSchema: "mikro",
                        principalTable: "loan_applications",
                        principalColumn: "loan_id");
                });

            migrationBuilder.CreateTable(
                name: "rejections",
                schema: "mikro",
                columns: table => new
                {
                    loan_id = table.Column<int>(type: "integer", nullable: false),
                    rejection_reason = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    rejection_date = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("rejections_pkey", x => x.loan_id);
                    table.ForeignKey(
                        name: "rejections_loan_id_fkey",
                        column: x => x.loan_id,
                        principalSchema: "mikro",
                        principalTable: "loan_applications",
                        principalColumn: "loan_id");
                });

            migrationBuilder.CreateTable(
                name: "payments",
                schema: "mikro",
                columns: table => new
                {
                    payment_id = table.Column<int>(type: "integer", nullable: false),
                    loan_id = table.Column<int>(type: "integer", nullable: false),
                    payment_amount = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    payment_date = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("payments_pkey", x => x.payment_id);
                    table.ForeignKey(
                        name: "payments_loan_id_fkey",
                        column: x => x.loan_id,
                        principalSchema: "mikro",
                        principalTable: "approved_loans",
                        principalColumn: "loan_id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_approved_loans_approved_loan_status_id",
                schema: "mikro",
                table: "approved_loans",
                column: "approved_loan_status_id");

            migrationBuilder.CreateIndex(
                name: "IX_bki_bki_status_id",
                schema: "mikro",
                table: "bki",
                column: "bki_status_id");

            migrationBuilder.CreateIndex(
                name: "IX_borrowers_bki_id",
                schema: "mikro",
                table: "borrowers",
                column: "bki_id");

            migrationBuilder.CreateIndex(
                name: "IX_car_registry_appraiser_id",
                schema: "mikro",
                table: "car_registry",
                column: "appraiser_id");

            migrationBuilder.CreateIndex(
                name: "IX_car_registry_car_status_id",
                schema: "mikro",
                table: "car_registry",
                column: "car_status_id");

            migrationBuilder.CreateIndex(
                name: "IX_loan_applications_administrator_id",
                schema: "mikro",
                table: "loan_applications",
                column: "administrator_id");

            migrationBuilder.CreateIndex(
                name: "IX_loan_applications_assistant_id",
                schema: "mikro",
                table: "loan_applications",
                column: "assistant_id");

            migrationBuilder.CreateIndex(
                name: "IX_loan_applications_borrower_id",
                schema: "mikro",
                table: "loan_applications",
                column: "borrower_id");

            migrationBuilder.CreateIndex(
                name: "IX_loan_applications_car_id",
                schema: "mikro",
                table: "loan_applications",
                column: "car_id");

            migrationBuilder.CreateIndex(
                name: "IX_loan_applications_loan_application_status_id",
                schema: "mikro",
                table: "loan_applications",
                column: "loan_application_status_id");

            migrationBuilder.CreateIndex(
                name: "IX_loan_applications_loan_terms_id",
                schema: "mikro",
                table: "loan_applications",
                column: "loan_terms_id");

            migrationBuilder.CreateIndex(
                name: "IX_payments_loan_id",
                schema: "mikro",
                table: "payments",
                column: "loan_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "payments",
                schema: "mikro");

            migrationBuilder.DropTable(
                name: "rejections",
                schema: "mikro");

            migrationBuilder.DropTable(
                name: "approved_loans",
                schema: "mikro");

            migrationBuilder.DropTable(
                name: "approved_loan_status",
                schema: "mikro");

            migrationBuilder.DropTable(
                name: "loan_applications",
                schema: "mikro");

            migrationBuilder.DropTable(
                name: "administrators",
                schema: "mikro");

            migrationBuilder.DropTable(
                name: "assistants",
                schema: "mikro");

            migrationBuilder.DropTable(
                name: "borrowers",
                schema: "mikro");

            migrationBuilder.DropTable(
                name: "car_registry",
                schema: "mikro");

            migrationBuilder.DropTable(
                name: "loan_application_status",
                schema: "mikro");

            migrationBuilder.DropTable(
                name: "loan_terms",
                schema: "mikro");

            migrationBuilder.DropTable(
                name: "bki",
                schema: "mikro");

            migrationBuilder.DropTable(
                name: "appraisers",
                schema: "mikro");

            migrationBuilder.DropTable(
                name: "car_status",
                schema: "mikro");

            migrationBuilder.DropTable(
                name: "bki_status",
                schema: "mikro");

            migrationBuilder.DropSequence(
                name: "gen_admin",
                schema: "mikro");

            migrationBuilder.DropSequence(
                name: "gen_appraiser",
                schema: "mikro");

            migrationBuilder.DropSequence(
                name: "gen_approved_loan_status",
                schema: "mikro");

            migrationBuilder.DropSequence(
                name: "gen_assistant",
                schema: "mikro");

            migrationBuilder.DropSequence(
                name: "gen_bki",
                schema: "mikro");

            migrationBuilder.DropSequence(
                name: "gen_bki_status",
                schema: "mikro");

            migrationBuilder.DropSequence(
                name: "gen_borrower",
                schema: "mikro");

            migrationBuilder.DropSequence(
                name: "gen_car",
                schema: "mikro");

            migrationBuilder.DropSequence(
                name: "gen_loan",
                schema: "mikro");

            migrationBuilder.DropSequence(
                name: "gen_loan_application_status",
                schema: "mikro");

            migrationBuilder.DropSequence(
                name: "gen_payment",
                schema: "mikro");

            migrationBuilder.DropSequence(
                name: "gen_term",
                schema: "mikro");
        }
    }
}
