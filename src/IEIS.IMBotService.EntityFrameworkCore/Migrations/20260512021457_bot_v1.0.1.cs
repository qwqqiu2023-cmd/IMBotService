using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IEIS.IMBotService.EntityFrameworkCore.Migrations
{
    /// <inheritdoc />
    public partial class bot_v101 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "job_description",
                schema: "bot_server",
                table: "robot_agent",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "robot_reply_message_log",
                schema: "bot_server",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    robot_id = table.Column<long>(type: "bigint", nullable: false),
                    app_id = table.Column<string>(type: "text", nullable: true),
                    message_id = table.Column<string>(type: "text", nullable: true),
                    request = table.Column<string>(type: "jsonb", nullable: true),
                    tenant_id = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_robot_reply_message_log", x => x.id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "robot_reply_message_log",
                schema: "bot_server");

            migrationBuilder.DropColumn(
                name: "job_description",
                schema: "bot_server",
                table: "robot_agent");
        }
    }
}
