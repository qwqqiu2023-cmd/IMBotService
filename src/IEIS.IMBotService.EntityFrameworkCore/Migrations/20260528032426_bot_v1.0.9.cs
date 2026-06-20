using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IEIS.IMBotService.EntityFrameworkCore.Migrations
{
    /// <inheritdoc />
    public partial class bot_v109 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "creation_time",
                schema: "bot_server",
                table: "api_permission",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<long>(
                name: "creator_id",
                schema: "bot_server",
                table: "api_permission",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "last_modification_time",
                schema: "bot_server",
                table: "api_permission",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "last_modifier_id",
                schema: "bot_server",
                table: "api_permission",
                type: "bigint",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "creation_time",
                schema: "bot_server",
                table: "api_permission");

            migrationBuilder.DropColumn(
                name: "creator_id",
                schema: "bot_server",
                table: "api_permission");

            migrationBuilder.DropColumn(
                name: "last_modification_time",
                schema: "bot_server",
                table: "api_permission");

            migrationBuilder.DropColumn(
                name: "last_modifier_id",
                schema: "bot_server",
                table: "api_permission");
        }
    }
}
