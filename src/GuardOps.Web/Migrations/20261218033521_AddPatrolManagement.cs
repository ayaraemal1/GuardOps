using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GuardOps.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddPatrolManagement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PatrolRoutes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    CompanyId = table.Column<Guid>(type: "TEXT", nullable: false),
                    SiteId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatrolRoutes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PatrolAssignments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    CompanyId = table.Column<Guid>(type: "TEXT", nullable: false),
                    PatrolRouteId = table.Column<Guid>(type: "TEXT", nullable: false),
                    SiteId = table.Column<Guid>(type: "TEXT", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "TEXT", nullable: false),
                    ShiftAssignmentId = table.Column<Guid>(type: "TEXT", nullable: true),
                    ScheduledStartUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ScheduledEndUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Status = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatrolAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatrolAssignments_PatrolRoutes_PatrolRouteId",
                        column: x => x.PatrolRouteId,
                        principalTable: "PatrolRoutes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PatrolCheckpoints",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    CompanyId = table.Column<Guid>(type: "TEXT", nullable: false),
                    PatrolRouteId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Code = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    Sequence = table.Column<int>(type: "INTEGER", nullable: false),
                    Latitude = table.Column<double>(type: "REAL", nullable: true),
                    Longitude = table.Column<double>(type: "REAL", nullable: true),
                    RadiusMeters = table.Column<int>(type: "INTEGER", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatrolCheckpoints", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatrolCheckpoints_PatrolRoutes_PatrolRouteId",
                        column: x => x.PatrolRouteId,
                        principalTable: "PatrolRoutes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PatrolSessions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    CompanyId = table.Column<Guid>(type: "TEXT", nullable: false),
                    PatrolAssignmentId = table.Column<Guid>(type: "TEXT", nullable: false),
                    StartedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CompletedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: true),
                    StartLatitude = table.Column<double>(type: "REAL", nullable: true),
                    StartLongitude = table.Column<double>(type: "REAL", nullable: true),
                    EndLatitude = table.Column<double>(type: "REAL", nullable: true),
                    EndLongitude = table.Column<double>(type: "REAL", nullable: true),
                    Status = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatrolSessions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatrolSessions_PatrolAssignments_PatrolAssignmentId",
                        column: x => x.PatrolAssignmentId,
                        principalTable: "PatrolAssignments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PatrolCheckpointVisits",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    CompanyId = table.Column<Guid>(type: "TEXT", nullable: false),
                    PatrolSessionId = table.Column<Guid>(type: "TEXT", nullable: false),
                    PatrolCheckpointId = table.Column<Guid>(type: "TEXT", nullable: false),
                    ScannedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Latitude = table.Column<double>(type: "REAL", nullable: true),
                    Longitude = table.Column<double>(type: "REAL", nullable: true),
                    VerificationCode = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatrolCheckpointVisits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatrolCheckpointVisits_PatrolCheckpoints_PatrolCheckpointId",
                        column: x => x.PatrolCheckpointId,
                        principalTable: "PatrolCheckpoints",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PatrolCheckpointVisits_PatrolSessions_PatrolSessionId",
                        column: x => x.PatrolSessionId,
                        principalTable: "PatrolSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PatrolAssignments_CompanyId_EmployeeId_Status",
                table: "PatrolAssignments",
                columns: new[] { "CompanyId", "EmployeeId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_PatrolAssignments_CompanyId_ScheduledStartUtc",
                table: "PatrolAssignments",
                columns: new[] { "CompanyId", "ScheduledStartUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_PatrolAssignments_PatrolRouteId",
                table: "PatrolAssignments",
                column: "PatrolRouteId");

            migrationBuilder.CreateIndex(
                name: "IX_PatrolCheckpoints_CompanyId_Code",
                table: "PatrolCheckpoints",
                columns: new[] { "CompanyId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PatrolCheckpoints_CompanyId_PatrolRouteId_Sequence",
                table: "PatrolCheckpoints",
                columns: new[] { "CompanyId", "PatrolRouteId", "Sequence" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PatrolCheckpoints_PatrolRouteId",
                table: "PatrolCheckpoints",
                column: "PatrolRouteId");

            migrationBuilder.CreateIndex(
                name: "IX_PatrolCheckpointVisits_CompanyId_PatrolSessionId_PatrolCheckpointId",
                table: "PatrolCheckpointVisits",
                columns: new[] { "CompanyId", "PatrolSessionId", "PatrolCheckpointId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PatrolCheckpointVisits_CompanyId_ScannedAtUtc",
                table: "PatrolCheckpointVisits",
                columns: new[] { "CompanyId", "ScannedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_PatrolCheckpointVisits_PatrolCheckpointId",
                table: "PatrolCheckpointVisits",
                column: "PatrolCheckpointId");

            migrationBuilder.CreateIndex(
                name: "IX_PatrolCheckpointVisits_PatrolSessionId",
                table: "PatrolCheckpointVisits",
                column: "PatrolSessionId");

            migrationBuilder.CreateIndex(
                name: "IX_PatrolRoutes_CompanyId_Name",
                table: "PatrolRoutes",
                columns: new[] { "CompanyId", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PatrolSessions_CompanyId_StartedAtUtc",
                table: "PatrolSessions",
                columns: new[] { "CompanyId", "StartedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_PatrolSessions_CompanyId_Status",
                table: "PatrolSessions",
                columns: new[] { "CompanyId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_PatrolSessions_PatrolAssignmentId",
                table: "PatrolSessions",
                column: "PatrolAssignmentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PatrolCheckpointVisits");

            migrationBuilder.DropTable(
                name: "PatrolCheckpoints");

            migrationBuilder.DropTable(
                name: "PatrolSessions");

            migrationBuilder.DropTable(
                name: "PatrolAssignments");

            migrationBuilder.DropTable(
                name: "PatrolRoutes");
        }
    }
}
