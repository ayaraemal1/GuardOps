using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GuardOps.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddCompanyRolesAndMultiCompanyMemberships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CompanyMemberships_UserId",
                table: "CompanyMemberships");

            migrationBuilder.AddColumn<Guid>(
                name: "CompanyRoleId",
                table: "CompanyMemberships",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CompanyRole",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    CompanyId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    IsSystemRole = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyRole", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CompanyRole_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CompanyRolePermission",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    CompanyRoleId = table.Column<Guid>(type: "TEXT", nullable: false),
                    PermissionKey = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    IsGranted = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyRolePermission", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CompanyRolePermission_CompanyRole_CompanyRoleId",
                        column: x => x.CompanyRoleId,
                        principalTable: "CompanyRole",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CompanyMemberships_CompanyRoleId",
                table: "CompanyMemberships",
                column: "CompanyRoleId");

            migrationBuilder.CreateIndex(
                name: "IX_CompanyMemberships_UserId",
                table: "CompanyMemberships",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_CompanyRole_CompanyId_Name",
                table: "CompanyRole",
                columns: new[] { "CompanyId", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CompanyRolePermission_CompanyRoleId_PermissionKey",
                table: "CompanyRolePermission",
                columns: new[] { "CompanyRoleId", "PermissionKey" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyMemberships_CompanyRole_CompanyRoleId",
                table: "CompanyMemberships",
                column: "CompanyRoleId",
                principalTable: "CompanyRole",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CompanyMemberships_CompanyRole_CompanyRoleId",
                table: "CompanyMemberships");

            migrationBuilder.DropTable(
                name: "CompanyRolePermission");

            migrationBuilder.DropTable(
                name: "CompanyRole");

            migrationBuilder.DropIndex(
                name: "IX_CompanyMemberships_CompanyRoleId",
                table: "CompanyMemberships");

            migrationBuilder.DropIndex(
                name: "IX_CompanyMemberships_UserId",
                table: "CompanyMemberships");

            migrationBuilder.DropColumn(
                name: "CompanyRoleId",
                table: "CompanyMemberships");

            migrationBuilder.CreateIndex(
                name: "IX_CompanyMemberships_UserId",
                table: "CompanyMemberships",
                column: "UserId",
                unique: true);
        }
    }
}
