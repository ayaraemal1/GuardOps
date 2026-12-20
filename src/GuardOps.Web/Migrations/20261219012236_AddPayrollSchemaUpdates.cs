using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GuardOps.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddPayrollSchemaUpdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PayrollRuns_CompanyId_Status",
                table: "PayrollRuns");

            migrationBuilder.DropColumn(
                name: "CreatedAtUtc",
                table: "EmployeeTimesheets");

            migrationBuilder.CreateIndex(
                name: "IX_PayrollRuns_CompanyId_RunNumber",
                table: "PayrollRuns",
                columns: new[] { "CompanyId", "RunNumber" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PayrollRuns_CompanyId_RunNumber",
                table: "PayrollRuns");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAtUtc",
                table: "EmployeeTimesheets",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateIndex(
                name: "IX_PayrollRuns_CompanyId_Status",
                table: "PayrollRuns",
                columns: new[] { "CompanyId", "Status" });
        }
    }
}
