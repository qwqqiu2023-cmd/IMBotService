using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IEIS.IMBotService.EntityFrameworkCore.Migrations
{
    /// <inheritdoc />
    public partial class bot_v108 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "concurrency_stamp",
                schema: "bot_server",
                table: "api_permission");

            migrationBuilder.DropColumn(
                name: "creation_time",
                schema: "bot_server",
                table: "api_permission");

            migrationBuilder.DropColumn(
                name: "creator_id",
                schema: "bot_server",
                table: "api_permission");

            migrationBuilder.DropColumn(
                name: "deleter_id",
                schema: "bot_server",
                table: "api_permission");

            migrationBuilder.DropColumn(
                name: "deletion_time",
                schema: "bot_server",
                table: "api_permission");

            migrationBuilder.DropColumn(
                name: "extra_properties",
                schema: "bot_server",
                table: "api_permission");

            migrationBuilder.DropColumn(
                name: "is_deleted",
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

            migrationBuilder.DropColumn(
                name: "tenant_id",
                schema: "bot_server",
                table: "api_permission");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "concurrency_stamp",
                schema: "bot_server",
                table: "api_permission",
                type: "character varying(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: "");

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

            migrationBuilder.AddColumn<long>(
                name: "deleter_id",
                schema: "bot_server",
                table: "api_permission",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "deletion_time",
                schema: "bot_server",
                table: "api_permission",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "extra_properties",
                schema: "bot_server",
                table: "api_permission",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "is_deleted",
                schema: "bot_server",
                table: "api_permission",
                type: "boolean",
                nullable: false,
                defaultValue: false);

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

            migrationBuilder.AddColumn<long>(
                name: "tenant_id",
                schema: "bot_server",
                table: "api_permission",
                type: "bigint",
                nullable: true);
        }
    }
}
