using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SpeakDiff.Api.Migrations
{
    /// <inheritdoc />
    public partial class DropPlanInfo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PlanInfo_LastResetDate",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "PlanInfo_RemainingSessions",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "PlanInfo_Tier",
                table: "AspNetUsers");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "PlanInfo_LastResetDate",
                table: "AspNetUsers",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddColumn<int>(
                name: "PlanInfo_RemainingSessions",
                table: "AspNetUsers",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PlanInfo_Tier",
                table: "AspNetUsers",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }
    }
}
