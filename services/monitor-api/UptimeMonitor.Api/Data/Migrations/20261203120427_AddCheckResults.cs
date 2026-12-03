using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UptimeMonitor.Api.Data.Migrations
{
  /// <inheritdoc />
  public partial class AddCheckResults : Migration
  {
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
      migrationBuilder.AlterColumn<string>(
          name: "status",
          table: "monitors",
          type: "character varying(20)",
          maxLength: 20,
          nullable: false,
          defaultValue: "pending",
          oldClrType: typeof(string),
          oldType: "character varying(20)",
          oldMaxLength: 20);

      migrationBuilder.AddColumn<int>(
          name: "consecutive_failures",
          table: "monitors",
          type: "integer",
          nullable: false,
          defaultValue: 0);

      migrationBuilder.AddColumn<int>(
          name: "consecutive_successes",
          table: "monitors",
          type: "integer",
          nullable: false,
          defaultValue: 0);

      migrationBuilder.CreateTable(
          name: "check_results",
          columns: table => new
          {
            id = table.Column<Guid>(type: "uuid", nullable: false),
            monitor_id = table.Column<Guid>(type: "uuid", nullable: false),
            success = table.Column<bool>(type: "boolean", nullable: false),
            response_time_ms = table.Column<int>(type: "integer", nullable: false),
            ResponseTimeMs = table.Column<long>(type: "bigint", nullable: false),
            error_type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
            error_message = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
            checked_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
          },
          constraints: table =>
          {
            table.PrimaryKey("PK_check_results", x => x.id);
            table.ForeignKey(
                      name: "FK_check_results_monitors_monitor_id",
                      column: x => x.monitor_id,
                      principalTable: "monitors",
                      principalColumn: "id",
                      onDelete: ReferentialAction.Cascade);
          });

      migrationBuilder.CreateIndex(
          name: "IX_check_results_monitor_id_checked_at",
          table: "check_results",
          columns: new[] { "monitor_id", "checked_at" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
      migrationBuilder.DropTable(
          name: "check_results");

      migrationBuilder.DropColumn(
          name: "consecutive_failures",
          table: "monitors");

      migrationBuilder.DropColumn(
          name: "consecutive_successes",
          table: "monitors");

      migrationBuilder.AlterColumn<string>(
          name: "status",
          table: "monitors",
          type: "character varying(20)",
          maxLength: 20,
          nullable: false,
          oldClrType: typeof(string),
          oldType: "character varying(20)",
          oldMaxLength: 20,
          oldDefaultValue: "pending");
    }
  }
}
