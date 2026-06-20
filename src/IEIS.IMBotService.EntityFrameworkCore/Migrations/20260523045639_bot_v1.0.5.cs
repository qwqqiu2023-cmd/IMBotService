using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IEIS.IMBotService.EntityFrameworkCore.Migrations
{
    /// <inheritdoc />
    public partial class bot_v105 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "offline_inbound_messages",
                schema: "bot_server",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    bot_id = table.Column<long>(type: "bigint", nullable: false),
                    from_user_id = table.Column<long>(type: "bigint", nullable: false),
                    bot_app_id = table.Column<string>(type: "text", nullable: true),
                    sender_id = table.Column<string>(type: "text", nullable: true),
                    sender_name = table.Column<string>(type: "text", nullable: true),
                    chat_type = table.Column<string>(type: "text", nullable: true),
                    message_id = table.Column<string>(type: "text", nullable: true),
                    conversation_id = table.Column<string>(type: "text", nullable: true),
                    text = table.Column<string>(type: "text", nullable: true),
                    user_token = table.Column<string>(type: "text", nullable: true),
                    timestamp = table.Column<string>(type: "text", nullable: true),
                    message_type = table.Column<string>(type: "text", nullable: true),
                    media_json = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_offline_inbound_messages", x => x.id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "offline_inbound_messages",
                schema: "bot_server");
        }
    }
}
