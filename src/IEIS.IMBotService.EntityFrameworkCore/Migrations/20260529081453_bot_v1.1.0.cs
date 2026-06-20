using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IEIS.IMBotService.EntityFrameworkCore.Migrations
{
    /// <inheritdoc />
    public partial class bot_v110 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "robot_users",
                schema: "bot_server",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    user_id = table.Column<long>(type: "bigint", nullable: false),
                    robot_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_robot_users", x => x.id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "robot_users",
                schema: "bot_server");
        }
    }
}
