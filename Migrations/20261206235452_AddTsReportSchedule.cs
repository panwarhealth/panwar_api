using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Panwar.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddTsReportSchedule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ts_report_schedule",
                schema: "panwar_portals",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PersonId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ClientIds = table.Column<List<Guid>>(type: "uuid[]", nullable: false),
                    JobIds = table.Column<List<Guid>>(type: "uuid[]", nullable: false),
                    TaskIds = table.Column<List<Guid>>(type: "uuid[]", nullable: false),
                    PersonIds = table.Column<List<Guid>>(type: "uuid[]", nullable: false),
                    Roles = table.Column<List<string>>(type: "text[]", nullable: false),
                    OpenOnly = table.Column<bool>(type: "boolean", nullable: false),
                    Frequency = table.Column<int>(type: "integer", nullable: false),
                    Format = table.Column<int>(type: "integer", nullable: false),
                    NextSendAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastSentAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ts_report_schedule", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ts_report_schedule_ts_person_PersonId",
                        column: x => x.PersonId,
                        principalSchema: "panwar_portals",
                        principalTable: "ts_person",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ts_report_schedule_NextSendAt",
                schema: "panwar_portals",
                table: "ts_report_schedule",
                column: "NextSendAt");

            migrationBuilder.CreateIndex(
                name: "IX_ts_report_schedule_PersonId",
                schema: "panwar_portals",
                table: "ts_report_schedule",
                column: "PersonId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ts_report_schedule",
                schema: "panwar_portals");
        }
    }
}
