using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Panwar.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddJbCardDeleted : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_jb_card_JobId",
                schema: "panwar_portals",
                table: "jb_card");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                schema: "panwar_portals",
                table: "jb_card",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletedById",
                schema: "panwar_portals",
                table: "jb_card",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_jb_card_DeletedById",
                schema: "panwar_portals",
                table: "jb_card",
                column: "DeletedById");

            migrationBuilder.CreateIndex(
                name: "IX_jb_card_JobId",
                schema: "panwar_portals",
                table: "jb_card",
                column: "JobId",
                unique: true,
                filter: "\"DeletedAt\" IS NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_jb_card_ts_person_DeletedById",
                schema: "panwar_portals",
                table: "jb_card",
                column: "DeletedById",
                principalSchema: "panwar_portals",
                principalTable: "ts_person",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_jb_card_ts_person_DeletedById",
                schema: "panwar_portals",
                table: "jb_card");

            migrationBuilder.DropIndex(
                name: "IX_jb_card_DeletedById",
                schema: "panwar_portals",
                table: "jb_card");

            migrationBuilder.DropIndex(
                name: "IX_jb_card_JobId",
                schema: "panwar_portals",
                table: "jb_card");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                schema: "panwar_portals",
                table: "jb_card");

            migrationBuilder.DropColumn(
                name: "DeletedById",
                schema: "panwar_portals",
                table: "jb_card");

            migrationBuilder.CreateIndex(
                name: "IX_jb_card_JobId",
                schema: "panwar_portals",
                table: "jb_card",
                column: "JobId",
                unique: true);
        }
    }
}
