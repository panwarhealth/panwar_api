using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Panwar.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddJbTemplateCreatedBy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CreatedById",
                schema: "panwar_portals",
                table: "jb_template",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_jb_template_CreatedById",
                schema: "panwar_portals",
                table: "jb_template",
                column: "CreatedById");

            migrationBuilder.AddForeignKey(
                name: "FK_jb_template_ts_person_CreatedById",
                schema: "panwar_portals",
                table: "jb_template",
                column: "CreatedById",
                principalSchema: "panwar_portals",
                principalTable: "ts_person",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_jb_template_ts_person_CreatedById",
                schema: "panwar_portals",
                table: "jb_template");

            migrationBuilder.DropIndex(
                name: "IX_jb_template_CreatedById",
                schema: "panwar_portals",
                table: "jb_template");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                schema: "panwar_portals",
                table: "jb_template");
        }
    }
}
