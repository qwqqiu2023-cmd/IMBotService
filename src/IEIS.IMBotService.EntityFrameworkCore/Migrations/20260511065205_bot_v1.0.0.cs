using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IEIS.IMBotService.EntityFrameworkCore.Migrations
{
    /// <inheritdoc />
    public partial class bot_v100 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "bot_server");

            migrationBuilder.CreateTable(
                name: "bot_chat_message",
                schema: "bot_server",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    bot_id = table.Column<long>(type: "bigint", nullable: false),
                    owner_id = table.Column<long>(type: "bigint", nullable: false),
                    sender_id = table.Column<string>(type: "text", nullable: true),
                    type = table.Column<int>(type: "integer", nullable: false),
                    content_json = table.Column<string>(type: "jsonb", nullable: true),
                    describe = table.Column<string>(type: "text", nullable: true),
                    send_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    send_time_stamp = table.Column<long>(type: "bigint", nullable: false),
                    message_id = table.Column<string>(type: "text", nullable: true),
                    conversation_type = table.Column<int>(type: "integer", nullable: false),
                    content_type = table.Column<int>(type: "integer", nullable: false),
                    tenant_id = table.Column<long>(type: "bigint", nullable: true),
                    creator = table.Column<string>(type: "text", nullable: true),
                    extra_properties = table.Column<string>(type: "text", nullable: false),
                    concurrency_stamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    creation_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    creator_id = table.Column<long>(type: "bigint", nullable: true),
                    last_modification_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    last_modifier_id = table.Column<long>(type: "bigint", nullable: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleter_id = table.Column<long>(type: "bigint", nullable: true),
                    deletion_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bot_chat_message", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "offline_bot_chat_message",
                schema: "bot_server",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    bot_id = table.Column<long>(type: "bigint", nullable: false),
                    owner_id = table.Column<long>(type: "bigint", nullable: false),
                    sender_id = table.Column<string>(type: "text", nullable: true),
                    type = table.Column<int>(type: "integer", nullable: false),
                    content_json = table.Column<string>(type: "jsonb", nullable: true),
                    describe = table.Column<string>(type: "text", nullable: true),
                    send_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    send_time_stamp = table.Column<long>(type: "bigint", nullable: false),
                    message_id = table.Column<string>(type: "text", nullable: true),
                    conversation_type = table.Column<int>(type: "integer", nullable: false),
                    content_type = table.Column<int>(type: "integer", nullable: false),
                    tenant_id = table.Column<long>(type: "bigint", nullable: true),
                    creator = table.Column<string>(type: "text", nullable: true),
                    extra_properties = table.Column<string>(type: "text", nullable: false),
                    concurrency_stamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    creation_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    creator_id = table.Column<long>(type: "bigint", nullable: true),
                    last_modification_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    last_modifier_id = table.Column<long>(type: "bigint", nullable: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleter_id = table.Column<long>(type: "bigint", nullable: true),
                    deletion_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_offline_bot_chat_message", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "robot_agent",
                schema: "bot_server",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "text", nullable: true),
                    code = table.Column<string>(type: "text", nullable: true),
                    description = table.Column<string>(type: "text", nullable: true),
                    icon_type = table.Column<int>(type: "integer", nullable: false),
                    icon_color = table.Column<string>(type: "text", nullable: true),
                    icon_name = table.Column<string>(type: "text", nullable: true),
                    icon_file_id = table.Column<long>(type: "bigint", nullable: true),
                    app_id = table.Column<string>(type: "text", nullable: true),
                    app_secret = table.Column<string>(type: "text", nullable: true),
                    is_enabled = table.Column<bool>(type: "boolean", nullable: false),
                    tenant_id = table.Column<long>(type: "bigint", nullable: true),
                    creator = table.Column<string>(type: "text", nullable: true),
                    extra_properties = table.Column<string>(type: "text", nullable: false),
                    concurrency_stamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    creation_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    creator_id = table.Column<long>(type: "bigint", nullable: true),
                    last_modification_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    last_modifier_id = table.Column<long>(type: "bigint", nullable: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleter_id = table.Column<long>(type: "bigint", nullable: true),
                    deletion_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_robot_agent", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "robot_roles",
                schema: "bot_server",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    role_id = table.Column<long>(type: "bigint", nullable: false),
                    robot_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_robot_roles", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "signalr_connection",
                schema: "bot_server",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    connection_id = table.Column<string>(type: "text", nullable: true),
                    hub_name = table.Column<string>(type: "text", nullable: true),
                    bot_id = table.Column<long>(type: "bigint", nullable: false),
                    app_id = table.Column<string>(type: "text", nullable: true),
                    name = table.Column<string>(type: "text", nullable: true),
                    connected_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    client_ip = table.Column<string>(type: "text", nullable: true),
                    user_agent = table.Column<string>(type: "text", nullable: true),
                    disconnect_reason = table.Column<string>(type: "text", nullable: true),
                    tenant_id = table.Column<long>(type: "bigint", nullable: true),
                    creator = table.Column<string>(type: "text", nullable: true),
                    extra_properties = table.Column<string>(type: "text", nullable: false),
                    concurrency_stamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    creation_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    creator_id = table.Column<long>(type: "bigint", nullable: true),
                    last_modification_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    last_modifier_id = table.Column<long>(type: "bigint", nullable: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleter_id = table.Column<long>(type: "bigint", nullable: true),
                    deletion_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_signalr_connection", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "system",
                schema: "bot_server",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_system", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "api_permission",
                schema: "bot_server",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    system_id = table.Column<long>(type: "bigint", nullable: true),
                    name = table.Column<string>(type: "text", nullable: true),
                    url = table.Column<string>(type: "text", nullable: true),
                    description = table.Column<string>(type: "text", nullable: true),
                    tenant_id = table.Column<long>(type: "bigint", nullable: true),
                    creator = table.Column<string>(type: "text", nullable: true),
                    extra_properties = table.Column<string>(type: "text", nullable: false),
                    concurrency_stamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    creation_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    creator_id = table.Column<long>(type: "bigint", nullable: true),
                    last_modification_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    last_modifier_id = table.Column<long>(type: "bigint", nullable: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleter_id = table.Column<long>(type: "bigint", nullable: true),
                    deletion_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_api_permission", x => x.id);
                    table.ForeignKey(
                        name: "FK_api_permission_system_system_id",
                        column: x => x.system_id,
                        principalSchema: "bot_server",
                        principalTable: "system",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "api_permission_robot_agent",
                schema: "bot_server",
                columns: table => new
                {
                    api_permissions_id = table.Column<long>(type: "bigint", nullable: false),
                    robot_agents_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_api_permission_robot_agent", x => new { x.api_permissions_id, x.robot_agents_id });
                    table.ForeignKey(
                        name: "FK_api_permission_robot_agent_api_permission_api_permissions_id",
                        column: x => x.api_permissions_id,
                        principalSchema: "bot_server",
                        principalTable: "api_permission",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_api_permission_robot_agent_robot_agent_robot_agents_id",
                        column: x => x.robot_agents_id,
                        principalSchema: "bot_server",
                        principalTable: "robot_agent",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_api_permission_system_id",
                schema: "bot_server",
                table: "api_permission",
                column: "system_id");

            migrationBuilder.CreateIndex(
                name: "IX_api_permission_robot_agent_robot_agents_id",
                schema: "bot_server",
                table: "api_permission_robot_agent",
                column: "robot_agents_id");

            migrationBuilder.CreateIndex(
                name: "IX_robot_agent_app_id",
                schema: "bot_server",
                table: "robot_agent",
                column: "app_id",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "api_permission_robot_agent",
                schema: "bot_server");

            migrationBuilder.DropTable(
                name: "bot_chat_message",
                schema: "bot_server");

            migrationBuilder.DropTable(
                name: "offline_bot_chat_message",
                schema: "bot_server");

            migrationBuilder.DropTable(
                name: "robot_roles",
                schema: "bot_server");

            migrationBuilder.DropTable(
                name: "signalr_connection",
                schema: "bot_server");

            migrationBuilder.DropTable(
                name: "api_permission",
                schema: "bot_server");

            migrationBuilder.DropTable(
                name: "robot_agent",
                schema: "bot_server");

            migrationBuilder.DropTable(
                name: "system",
                schema: "bot_server");
        }
    }
}
