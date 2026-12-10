using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Panwar.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddJobBoard : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "InvoiceNumber",
                schema: "panwar_portals",
                table: "ts_job",
                type: "character varying(60)",
                maxLength: 60,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PoNumber",
                schema: "panwar_portals",
                table: "ts_job",
                type: "character varying(60)",
                maxLength: 60,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "QuoteNumber",
                schema: "panwar_portals",
                table: "ts_job",
                type: "character varying(60)",
                maxLength: 60,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Color",
                schema: "panwar_portals",
                table: "ts_client",
                type: "character varying(7)",
                maxLength: 7,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LogoUrl",
                schema: "panwar_portals",
                table: "ts_client",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "jb_list",
                schema: "panwar_portals",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    PersonId = table.Column<Guid>(type: "uuid", nullable: true),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    Archived = table.Column<bool>(type: "boolean", nullable: false),
                    TrelloId = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_jb_list", x => x.Id);
                    table.ForeignKey(
                        name: "FK_jb_list_ts_person_PersonId",
                        column: x => x.PersonId,
                        principalSchema: "panwar_portals",
                        principalTable: "ts_person",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "jb_notify_setting",
                schema: "panwar_portals",
                columns: table => new
                {
                    PersonId = table.Column<Guid>(type: "uuid", nullable: false),
                    Kind = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Bell = table.Column<bool>(type: "boolean", nullable: false),
                    Email = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_jb_notify_setting", x => new { x.PersonId, x.Kind });
                    table.ForeignKey(
                        name: "FK_jb_notify_setting_ts_person_PersonId",
                        column: x => x.PersonId,
                        principalSchema: "panwar_portals",
                        principalTable: "ts_person",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "jb_person_setting",
                schema: "panwar_portals",
                columns: table => new
                {
                    PersonId = table.Column<Guid>(type: "uuid", nullable: false),
                    Look = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CalendarToken = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_jb_person_setting", x => x.PersonId);
                    table.ForeignKey(
                        name: "FK_jb_person_setting_ts_person_PersonId",
                        column: x => x.PersonId,
                        principalSchema: "panwar_portals",
                        principalTable: "ts_person",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "jb_tag",
                schema: "panwar_portals",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_jb_tag", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "jb_template",
                schema: "panwar_portals",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_jb_template", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "jb_card",
                schema: "panwar_portals",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ListId = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    Title = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    ClientId = table.Column<Guid>(type: "uuid", nullable: true),
                    JobId = table.Column<Guid>(type: "uuid", nullable: true),
                    ShowOnSchedule = table.Column<bool>(type: "boolean", nullable: false),
                    IsPrivate = table.Column<bool>(type: "boolean", nullable: false),
                    IsTemplate = table.Column<bool>(type: "boolean", nullable: false),
                    Archived = table.Column<bool>(type: "boolean", nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    CreatedInJustin = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedById = table.Column<Guid>(type: "uuid", nullable: true),
                    TrelloId = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_jb_card", x => x.Id);
                    table.ForeignKey(
                        name: "FK_jb_card_jb_list_ListId",
                        column: x => x.ListId,
                        principalSchema: "panwar_portals",
                        principalTable: "jb_list",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_jb_card_ts_client_ClientId",
                        column: x => x.ClientId,
                        principalSchema: "panwar_portals",
                        principalTable: "ts_client",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_jb_card_ts_job_JobId",
                        column: x => x.JobId,
                        principalSchema: "panwar_portals",
                        principalTable: "ts_job",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_jb_card_ts_person_CreatedById",
                        column: x => x.CreatedById,
                        principalSchema: "panwar_portals",
                        principalTable: "ts_person",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "jb_template_step",
                schema: "panwar_portals",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TemplateId = table.Column<Guid>(type: "uuid", nullable: false),
                    Text = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    GapDays = table.Column<int>(type: "integer", nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_jb_template_step", x => x.Id);
                    table.ForeignKey(
                        name: "FK_jb_template_step_jb_template_TemplateId",
                        column: x => x.TemplateId,
                        principalSchema: "panwar_portals",
                        principalTable: "jb_template",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "jb_activity",
                schema: "panwar_portals",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    At = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    PersonId = table.Column<Guid>(type: "uuid", nullable: true),
                    Kind = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CardId = table.Column<Guid>(type: "uuid", nullable: true),
                    CardLabel = table.Column<string>(type: "character varying(560)", maxLength: 560, nullable: false),
                    Text = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_jb_activity", x => x.Id);
                    table.ForeignKey(
                        name: "FK_jb_activity_jb_card_CardId",
                        column: x => x.CardId,
                        principalSchema: "panwar_portals",
                        principalTable: "jb_card",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_jb_activity_ts_person_PersonId",
                        column: x => x.PersonId,
                        principalSchema: "panwar_portals",
                        principalTable: "ts_person",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "jb_card_access",
                schema: "panwar_portals",
                columns: table => new
                {
                    CardId = table.Column<Guid>(type: "uuid", nullable: false),
                    PersonId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_jb_card_access", x => new { x.CardId, x.PersonId });
                    table.ForeignKey(
                        name: "FK_jb_card_access_jb_card_CardId",
                        column: x => x.CardId,
                        principalSchema: "panwar_portals",
                        principalTable: "jb_card",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_jb_card_access_ts_person_PersonId",
                        column: x => x.PersonId,
                        principalSchema: "panwar_portals",
                        principalTable: "ts_person",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "jb_card_follower",
                schema: "panwar_portals",
                columns: table => new
                {
                    CardId = table.Column<Guid>(type: "uuid", nullable: false),
                    PersonId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_jb_card_follower", x => new { x.CardId, x.PersonId });
                    table.ForeignKey(
                        name: "FK_jb_card_follower_jb_card_CardId",
                        column: x => x.CardId,
                        principalSchema: "panwar_portals",
                        principalTable: "jb_card",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_jb_card_follower_ts_person_PersonId",
                        column: x => x.PersonId,
                        principalSchema: "panwar_portals",
                        principalTable: "ts_person",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "jb_card_mirror",
                schema: "panwar_portals",
                columns: table => new
                {
                    CardId = table.Column<Guid>(type: "uuid", nullable: false),
                    ListId = table.Column<Guid>(type: "uuid", nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_jb_card_mirror", x => new { x.CardId, x.ListId });
                    table.ForeignKey(
                        name: "FK_jb_card_mirror_jb_card_CardId",
                        column: x => x.CardId,
                        principalSchema: "panwar_portals",
                        principalTable: "jb_card",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_jb_card_mirror_jb_list_ListId",
                        column: x => x.ListId,
                        principalSchema: "panwar_portals",
                        principalTable: "jb_list",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "jb_card_tag",
                schema: "panwar_portals",
                columns: table => new
                {
                    CardId = table.Column<Guid>(type: "uuid", nullable: false),
                    TagId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_jb_card_tag", x => new { x.CardId, x.TagId });
                    table.ForeignKey(
                        name: "FK_jb_card_tag_jb_card_CardId",
                        column: x => x.CardId,
                        principalSchema: "panwar_portals",
                        principalTable: "jb_card",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_jb_card_tag_jb_tag_TagId",
                        column: x => x.TagId,
                        principalSchema: "panwar_portals",
                        principalTable: "jb_tag",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "jb_card_view",
                schema: "panwar_portals",
                columns: table => new
                {
                    CardId = table.Column<Guid>(type: "uuid", nullable: false),
                    PersonId = table.Column<Guid>(type: "uuid", nullable: false),
                    SeenAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_jb_card_view", x => new { x.CardId, x.PersonId });
                    table.ForeignKey(
                        name: "FK_jb_card_view_jb_card_CardId",
                        column: x => x.CardId,
                        principalSchema: "panwar_portals",
                        principalTable: "jb_card",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_jb_card_view_ts_person_PersonId",
                        column: x => x.PersonId,
                        principalSchema: "panwar_portals",
                        principalTable: "ts_person",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "jb_comment",
                schema: "panwar_portals",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CardId = table.Column<Guid>(type: "uuid", nullable: false),
                    PersonId = table.Column<Guid>(type: "uuid", nullable: true),
                    AuthorName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Body = table.Column<string>(type: "text", nullable: false),
                    MentionIds = table.Column<List<Guid>>(type: "uuid[]", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    EditedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    TrelloId = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_jb_comment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_jb_comment_jb_card_CardId",
                        column: x => x.CardId,
                        principalSchema: "panwar_portals",
                        principalTable: "jb_card",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_jb_comment_ts_person_PersonId",
                        column: x => x.PersonId,
                        principalSchema: "panwar_portals",
                        principalTable: "ts_person",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "jb_notification",
                schema: "panwar_portals",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PersonId = table.Column<Guid>(type: "uuid", nullable: false),
                    Kind = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CardId = table.Column<Guid>(type: "uuid", nullable: false),
                    CommentId = table.Column<Guid>(type: "uuid", nullable: true),
                    StepId = table.Column<Guid>(type: "uuid", nullable: true),
                    ActorId = table.Column<Guid>(type: "uuid", nullable: true),
                    Text = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    ReminderOn = table.Column<DateOnly>(type: "date", nullable: true),
                    InBell = table.Column<bool>(type: "boolean", nullable: false),
                    Email = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    ReadAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    EmailedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_jb_notification", x => x.Id);
                    table.ForeignKey(
                        name: "FK_jb_notification_jb_card_CardId",
                        column: x => x.CardId,
                        principalSchema: "panwar_portals",
                        principalTable: "jb_card",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_jb_notification_ts_person_ActorId",
                        column: x => x.ActorId,
                        principalSchema: "panwar_portals",
                        principalTable: "ts_person",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_jb_notification_ts_person_PersonId",
                        column: x => x.PersonId,
                        principalSchema: "panwar_portals",
                        principalTable: "ts_person",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "jb_step",
                schema: "panwar_portals",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CardId = table.Column<Guid>(type: "uuid", nullable: false),
                    Text = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    PersonId = table.Column<Guid>(type: "uuid", nullable: true),
                    DueDate = table.Column<DateOnly>(type: "date", nullable: true),
                    DoneAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DoneById = table.Column<Guid>(type: "uuid", nullable: true),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    TrelloId = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_jb_step", x => x.Id);
                    table.ForeignKey(
                        name: "FK_jb_step_jb_card_CardId",
                        column: x => x.CardId,
                        principalSchema: "panwar_portals",
                        principalTable: "jb_card",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_jb_step_ts_person_DoneById",
                        column: x => x.DoneById,
                        principalSchema: "panwar_portals",
                        principalTable: "ts_person",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_jb_step_ts_person_PersonId",
                        column: x => x.PersonId,
                        principalSchema: "panwar_portals",
                        principalTable: "ts_person",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "jb_link",
                schema: "panwar_portals",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CardId = table.Column<Guid>(type: "uuid", nullable: false),
                    CommentId = table.Column<Guid>(type: "uuid", nullable: true),
                    Title = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    Url = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    TrelloId = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_jb_link", x => x.Id);
                    table.ForeignKey(
                        name: "FK_jb_link_jb_card_CardId",
                        column: x => x.CardId,
                        principalSchema: "panwar_portals",
                        principalTable: "jb_card",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_jb_link_jb_comment_CommentId",
                        column: x => x.CommentId,
                        principalSchema: "panwar_portals",
                        principalTable: "jb_comment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "jb_reaction",
                schema: "panwar_portals",
                columns: table => new
                {
                    CommentId = table.Column<Guid>(type: "uuid", nullable: false),
                    PersonId = table.Column<Guid>(type: "uuid", nullable: false),
                    Emoji = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_jb_reaction", x => new { x.CommentId, x.PersonId, x.Emoji });
                    table.ForeignKey(
                        name: "FK_jb_reaction_jb_comment_CommentId",
                        column: x => x.CommentId,
                        principalSchema: "panwar_portals",
                        principalTable: "jb_comment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_jb_reaction_ts_person_PersonId",
                        column: x => x.PersonId,
                        principalSchema: "panwar_portals",
                        principalTable: "ts_person",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_jb_activity_At_Id",
                schema: "panwar_portals",
                table: "jb_activity",
                columns: new[] { "At", "Id" },
                descending: new bool[0]);

            migrationBuilder.CreateIndex(
                name: "IX_jb_activity_CardId_At",
                schema: "panwar_portals",
                table: "jb_activity",
                columns: new[] { "CardId", "At" });

            migrationBuilder.CreateIndex(
                name: "IX_jb_activity_PersonId",
                schema: "panwar_portals",
                table: "jb_activity",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_jb_card_ClientId",
                schema: "panwar_portals",
                table: "jb_card",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_jb_card_CreatedById",
                schema: "panwar_portals",
                table: "jb_card",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_jb_card_JobId",
                schema: "panwar_portals",
                table: "jb_card",
                column: "JobId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_jb_card_ListId_SortOrder",
                schema: "panwar_portals",
                table: "jb_card",
                columns: new[] { "ListId", "SortOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_jb_card_TrelloId",
                schema: "panwar_portals",
                table: "jb_card",
                column: "TrelloId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_jb_card_access_PersonId",
                schema: "panwar_portals",
                table: "jb_card_access",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_jb_card_follower_PersonId",
                schema: "panwar_portals",
                table: "jb_card_follower",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_jb_card_mirror_ListId",
                schema: "panwar_portals",
                table: "jb_card_mirror",
                column: "ListId");

            migrationBuilder.CreateIndex(
                name: "IX_jb_card_tag_TagId",
                schema: "panwar_portals",
                table: "jb_card_tag",
                column: "TagId");

            migrationBuilder.CreateIndex(
                name: "IX_jb_card_view_PersonId",
                schema: "panwar_portals",
                table: "jb_card_view",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_jb_comment_CardId_CreatedAt",
                schema: "panwar_portals",
                table: "jb_comment",
                columns: new[] { "CardId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_jb_comment_PersonId",
                schema: "panwar_portals",
                table: "jb_comment",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_jb_comment_TrelloId",
                schema: "panwar_portals",
                table: "jb_comment",
                column: "TrelloId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_jb_link_CardId",
                schema: "panwar_portals",
                table: "jb_link",
                column: "CardId");

            migrationBuilder.CreateIndex(
                name: "IX_jb_link_CommentId",
                schema: "panwar_portals",
                table: "jb_link",
                column: "CommentId");

            migrationBuilder.CreateIndex(
                name: "IX_jb_link_TrelloId",
                schema: "panwar_portals",
                table: "jb_link",
                column: "TrelloId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_jb_list_PersonId",
                schema: "panwar_portals",
                table: "jb_list",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_jb_list_TrelloId",
                schema: "panwar_portals",
                table: "jb_list",
                column: "TrelloId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_jb_notification_ActorId",
                schema: "panwar_portals",
                table: "jb_notification",
                column: "ActorId");

            migrationBuilder.CreateIndex(
                name: "IX_jb_notification_CardId",
                schema: "panwar_portals",
                table: "jb_notification",
                column: "CardId");

            migrationBuilder.CreateIndex(
                name: "IX_jb_notification_CreatedAt",
                schema: "panwar_portals",
                table: "jb_notification",
                column: "CreatedAt",
                filter: "\"Email\" AND \"ReadAt\" IS NULL AND \"EmailedAt\" IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_jb_notification_PersonId_CreatedAt",
                schema: "panwar_portals",
                table: "jb_notification",
                columns: new[] { "PersonId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_jb_notification_StepId_PersonId_ReminderOn",
                schema: "panwar_portals",
                table: "jb_notification",
                columns: new[] { "StepId", "PersonId", "ReminderOn" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_jb_person_setting_CalendarToken",
                schema: "panwar_portals",
                table: "jb_person_setting",
                column: "CalendarToken",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_jb_reaction_PersonId",
                schema: "panwar_portals",
                table: "jb_reaction",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_jb_step_CardId_SortOrder",
                schema: "panwar_portals",
                table: "jb_step",
                columns: new[] { "CardId", "SortOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_jb_step_DoneById",
                schema: "panwar_portals",
                table: "jb_step",
                column: "DoneById");

            migrationBuilder.CreateIndex(
                name: "IX_jb_step_DueDate",
                schema: "panwar_portals",
                table: "jb_step",
                column: "DueDate");

            migrationBuilder.CreateIndex(
                name: "IX_jb_step_PersonId_DueDate",
                schema: "panwar_portals",
                table: "jb_step",
                columns: new[] { "PersonId", "DueDate" });

            migrationBuilder.CreateIndex(
                name: "IX_jb_step_TrelloId",
                schema: "panwar_portals",
                table: "jb_step",
                column: "TrelloId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_jb_tag_Name",
                schema: "panwar_portals",
                table: "jb_tag",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_jb_template_step_TemplateId_SortOrder",
                schema: "panwar_portals",
                table: "jb_template_step",
                columns: new[] { "TemplateId", "SortOrder" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "jb_activity",
                schema: "panwar_portals");

            migrationBuilder.DropTable(
                name: "jb_card_access",
                schema: "panwar_portals");

            migrationBuilder.DropTable(
                name: "jb_card_follower",
                schema: "panwar_portals");

            migrationBuilder.DropTable(
                name: "jb_card_mirror",
                schema: "panwar_portals");

            migrationBuilder.DropTable(
                name: "jb_card_tag",
                schema: "panwar_portals");

            migrationBuilder.DropTable(
                name: "jb_card_view",
                schema: "panwar_portals");

            migrationBuilder.DropTable(
                name: "jb_link",
                schema: "panwar_portals");

            migrationBuilder.DropTable(
                name: "jb_notification",
                schema: "panwar_portals");

            migrationBuilder.DropTable(
                name: "jb_notify_setting",
                schema: "panwar_portals");

            migrationBuilder.DropTable(
                name: "jb_person_setting",
                schema: "panwar_portals");

            migrationBuilder.DropTable(
                name: "jb_reaction",
                schema: "panwar_portals");

            migrationBuilder.DropTable(
                name: "jb_step",
                schema: "panwar_portals");

            migrationBuilder.DropTable(
                name: "jb_template_step",
                schema: "panwar_portals");

            migrationBuilder.DropTable(
                name: "jb_tag",
                schema: "panwar_portals");

            migrationBuilder.DropTable(
                name: "jb_comment",
                schema: "panwar_portals");

            migrationBuilder.DropTable(
                name: "jb_template",
                schema: "panwar_portals");

            migrationBuilder.DropTable(
                name: "jb_card",
                schema: "panwar_portals");

            migrationBuilder.DropTable(
                name: "jb_list",
                schema: "panwar_portals");

            migrationBuilder.DropColumn(
                name: "InvoiceNumber",
                schema: "panwar_portals",
                table: "ts_job");

            migrationBuilder.DropColumn(
                name: "PoNumber",
                schema: "panwar_portals",
                table: "ts_job");

            migrationBuilder.DropColumn(
                name: "QuoteNumber",
                schema: "panwar_portals",
                table: "ts_job");

            migrationBuilder.DropColumn(
                name: "Color",
                schema: "panwar_portals",
                table: "ts_client");

            migrationBuilder.DropColumn(
                name: "LogoUrl",
                schema: "panwar_portals",
                table: "ts_client");
        }
    }
}
