using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GuardOps.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddCompanyManagementFoundation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CompanyMemberships_UserId",
                table: "CompanyMemberships");

            migrationBuilder.AddColumn<string>(
                name: "CompanyType",
                table: "Companies",
                type: "TEXT",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Companies",
                type: "TEXT",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EstablishedYear",
                table: "Companies",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TimeZoneId",
                table: "Companies",
                type: "TEXT",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TradeName",
                table: "Companies",
                type: "TEXT",
                maxLength: 200,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CompanyBusinessInformation",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    CompanyId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Industry = table.Column<string>(type: "TEXT", maxLength: 150, nullable: true),
                    SecurityServices = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                    EmployeeCountRange = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    BusinessStatus = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    BusinessLicenseNumber = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    SecurityLicenseNumber = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    SecurityLicenseState = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyBusinessInformation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CompanyBusinessInformation_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CompanyConfigurations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    CompanyId = table.Column<Guid>(type: "TEXT", nullable: false),
                    TimeZoneId = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    CurrencyCode = table.Column<string>(type: "TEXT", maxLength: 10, nullable: false),
                    DateFormat = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    WorkWeekStart = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    DefaultPayrollPeriod = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    DefaultWorkHours = table.Column<decimal>(type: "TEXT", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyConfigurations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CompanyConfigurations_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CompanyContactInformation",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    CompanyId = table.Column<Guid>(type: "TEXT", nullable: false),
                    FirstName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    LastName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    Title = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    BusinessEmail = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    MainPhone = table.Column<string>(type: "TEXT", maxLength: 30, nullable: true),
                    MobilePhone = table.Column<string>(type: "TEXT", maxLength: 30, nullable: true),
                    Fax = table.Column<string>(type: "TEXT", maxLength: 30, nullable: true),
                    ContactPreference = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    SecondaryContactName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    SecondaryContactEmail = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    SecondaryContactPhone = table.Column<string>(type: "TEXT", maxLength: 30, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyContactInformation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CompanyContactInformation_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CompanyLegalDocuments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    CompanyId = table.Column<Guid>(type: "TEXT", nullable: false),
                    DocumentType = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    OriginalFileName = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                    StorageKey = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    ContentType = table.Column<string>(type: "TEXT", maxLength: 150, nullable: true),
                    FileSizeBytes = table.Column<long>(type: "INTEGER", nullable: false),
                    IssueDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                    ExpirationDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                    UploadedByUserId = table.Column<Guid>(type: "TEXT", nullable: true),
                    UploadedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyLegalDocuments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CompanyLegalDocuments_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CompanyLegalInformation",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    CompanyId = table.Column<Guid>(type: "TEXT", nullable: false),
                    LegalName = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    LegalEntityType = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    EmployerIdentificationNumber = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    StateRegistrationNumber = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    StateOfRegistration = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    RegistrationDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                    BusinessLicenseNumber = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    BusinessLicenseExpirationDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                    SecurityLicenseNumber = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    SecurityLicenseState = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    SecurityLicenseExpirationDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyLegalInformation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CompanyLegalInformation_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CompanyUserPermissions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    CompanyId = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    PermissionKey = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    IsGranted = table.Column<bool>(type: "INTEGER", nullable: false),
                    GrantedByUserId = table.Column<Guid>(type: "TEXT", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyUserPermissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CompanyUserPermissions_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CompanyUserPermissions_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CompanyMemberships_UserId",
                table: "CompanyMemberships",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CompanyBusinessInformation_CompanyId",
                table: "CompanyBusinessInformation",
                column: "CompanyId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CompanyConfigurations_CompanyId",
                table: "CompanyConfigurations",
                column: "CompanyId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CompanyContactInformation_CompanyId",
                table: "CompanyContactInformation",
                column: "CompanyId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CompanyLegalDocuments_CompanyId",
                table: "CompanyLegalDocuments",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_CompanyLegalInformation_CompanyId",
                table: "CompanyLegalInformation",
                column: "CompanyId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CompanyUserPermissions_CompanyId_UserId_PermissionKey",
                table: "CompanyUserPermissions",
                columns: new[] { "CompanyId", "UserId", "PermissionKey" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CompanyUserPermissions_UserId",
                table: "CompanyUserPermissions",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CompanyBusinessInformation");

            migrationBuilder.DropTable(
                name: "CompanyConfigurations");

            migrationBuilder.DropTable(
                name: "CompanyContactInformation");

            migrationBuilder.DropTable(
                name: "CompanyLegalDocuments");

            migrationBuilder.DropTable(
                name: "CompanyLegalInformation");

            migrationBuilder.DropTable(
                name: "CompanyUserPermissions");

            migrationBuilder.DropIndex(
                name: "IX_CompanyMemberships_UserId",
                table: "CompanyMemberships");

            migrationBuilder.DropColumn(
                name: "CompanyType",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "EstablishedYear",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "TimeZoneId",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "TradeName",
                table: "Companies");

            migrationBuilder.CreateIndex(
                name: "IX_CompanyMemberships_UserId",
                table: "CompanyMemberships",
                column: "UserId");
        }
    }
}
