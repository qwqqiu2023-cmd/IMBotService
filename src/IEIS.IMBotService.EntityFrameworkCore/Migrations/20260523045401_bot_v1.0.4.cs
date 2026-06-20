using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IEIS.IMBotService.EntityFrameworkCore.Migrations
{
    /// <inheritdoc />
    public partial class bot_v104 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "offline_bot_chat_message",
                schema: "bot_server");

            migrationBuilder.CreateTable(
                name: "bot_ack_message",
                schema: "bot_server",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    ack_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    message_id = table.Column<string>(type: "text", nullable: true),
                    bot_id = table.Column<long>(type: "bigint", nullable: false),
                    tenant_id = table.Column<long>(type: "bigint", nullable: true),
                    creator = table.Column<string>(type: "text", nullable: true),
                    creation_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    creator_id = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bot_ack_message", x => x.id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bot_ack_message",
                schema: "bot_server");

            migrationBuilder.CreateTable(
                name: "offline_bot_chat_message",
                schema: "bot_server",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    bot_id = table.Column<long>(type: "bigint", nullable: false),
                    concurrency_stamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    content_json = table.Column<string>(type: "jsonb", nullable: true),
                    content_type = table.Column<int>(type: "integer", nullable: false),
                    conversation_type = table.Column<int>(type: "integer", nullable: false),
                    creation_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    creator = table.Column<string>(type: "text", nullable: true),
                    creator_id = table.Column<long>(type: "bigint", nullable: true),
                    deleter_id = table.Column<long>(type: "bigint", nullable: true),
                    deletion_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    describe = table.Column<string>(type: "text", nullable: true),
                    extra_properties = table.Column<string>(type: "text", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    last_modification_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    last_modifier_id = table.Column<long>(type: "bigint", nullable: true),
                    message_id = table.Column<string>(type: "text", nullable: true),
                    owner_id = table.Column<long>(type: "bigint", nullable: false),
                    send_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    send_time_stamp = table.Column<long>(type: "bigint", nullable: false),
                    sender_id = table.Column<string>(type: "text", nullable: true),
                    tenant_id = table.Column<long>(type: "bigint", nullable: true),
                    type = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_offline_bot_chat_message", x => x.id);
                });
        }
    }
}
