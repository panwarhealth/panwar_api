using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Panwar.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddTsPublicHolidays : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "HolidayState",
                schema: "panwar_portals",
                table: "ts_person",
                type: "character varying(3)",
                maxLength: 3,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ts_public_holiday",
                schema: "panwar_portals",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    State = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ts_public_holiday", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ts_public_holiday_State_Date",
                schema: "panwar_portals",
                table: "ts_public_holiday",
                columns: new[] { "State", "Date" },
                unique: true);

            migrationBuilder.Sql("""
                INSERT INTO panwar_portals.ts_public_holiday ("Id", "Date", "State", "Name")
                SELECT gen_random_uuid(), v.d::date, v.s, v.n FROM (VALUES
                ('2026-01-01', 'NSW', 'New Year''s Day'),
                ('2026-01-26', 'NSW', 'Australia Day'),
                ('2026-04-03', 'NSW', 'Good Friday'),
                ('2026-04-04', 'NSW', 'Easter Saturday'),
                ('2026-04-05', 'NSW', 'Easter Sunday'),
                ('2026-04-06', 'NSW', 'Easter Monday'),
                ('2026-04-25', 'NSW', 'Anzac Day'),
                ('2026-04-27', 'NSW', 'Additional Day'),
                ('2026-06-08', 'NSW', 'King''s Birthday'),
                ('2026-10-05', 'NSW', 'Labour Day'),
                ('2026-12-25', 'NSW', 'Christmas Day'),
                ('2026-12-26', 'NSW', 'Boxing Day'),
                ('2026-12-28', 'NSW', 'Additional Day'),
                ('2027-01-01', 'NSW', 'New Year''s Day'),
                ('2027-01-26', 'NSW', 'Australia Day'),
                ('2027-03-26', 'NSW', 'Good Friday'),
                ('2027-03-27', 'NSW', 'Easter Saturday'),
                ('2027-03-28', 'NSW', 'Easter Sunday'),
                ('2027-03-29', 'NSW', 'Easter Monday'),
                ('2027-04-25', 'NSW', 'Anzac Day'),
                ('2027-04-26', 'NSW', 'Additional Day'),
                ('2027-06-14', 'NSW', 'King''s Birthday'),
                ('2027-10-04', 'NSW', 'Labour Day'),
                ('2027-12-25', 'NSW', 'Christmas Day'),
                ('2027-12-26', 'NSW', 'Boxing Day'),
                ('2027-12-27', 'NSW', 'Additional Day'),
                ('2027-12-28', 'NSW', 'Additional Day'),
                ('2026-01-01', 'VIC', 'New Year''s Day'),
                ('2026-01-26', 'VIC', 'Australia Day'),
                ('2026-03-09', 'VIC', 'Labour Day'),
                ('2026-04-03', 'VIC', 'Good Friday'),
                ('2026-04-04', 'VIC', 'Saturday before Easter Sunday'),
                ('2026-04-05', 'VIC', 'Easter Sunday'),
                ('2026-04-06', 'VIC', 'Easter Monday'),
                ('2026-04-25', 'VIC', 'ANZAC Day'),
                ('2026-06-08', 'VIC', 'King''s Birthday'),
                ('2026-09-25', 'VIC', 'Friday before the AFL Grand Final'),
                ('2026-11-03', 'VIC', 'Melbourne Cup'),
                ('2026-12-25', 'VIC', 'Christmas Day'),
                ('2026-12-26', 'VIC', 'Boxing Day'),
                ('2026-12-28', 'VIC', 'Additional Day'),
                ('2027-01-01', 'VIC', 'New Year''s Day'),
                ('2027-01-26', 'VIC', 'Australia Day'),
                ('2027-03-08', 'VIC', 'Labour Day'),
                ('2027-03-26', 'VIC', 'Good Friday'),
                ('2027-03-27', 'VIC', 'Saturday before Easter Sunday'),
                ('2027-03-28', 'VIC', 'Easter Sunday'),
                ('2027-03-29', 'VIC', 'Easter Monday'),
                ('2027-04-25', 'VIC', 'ANZAC Day'),
                ('2027-06-14', 'VIC', 'King''s Birthday'),
                ('2027-11-02', 'VIC', 'Melbourne Cup'),
                ('2027-12-25', 'VIC', 'Christmas Day'),
                ('2027-12-26', 'VIC', 'Boxing Day'),
                ('2027-12-27', 'VIC', 'Additional Day'),
                ('2027-12-28', 'VIC', 'Additional Day')
                ) AS v(d, s, n);
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ts_public_holiday",
                schema: "panwar_portals");

            migrationBuilder.DropColumn(
                name: "HolidayState",
                schema: "panwar_portals",
                table: "ts_person");
        }
    }
}
