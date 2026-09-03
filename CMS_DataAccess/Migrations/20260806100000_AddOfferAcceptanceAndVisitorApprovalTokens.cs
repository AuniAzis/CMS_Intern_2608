using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class AddOfferAcceptanceAndVisitorApprovalTokens : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "AcceptanceToken",
                table: "Enrollments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "AcceptanceTokenConsumedUtc",
                table: "Enrollments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "AcceptanceTokenExpiresUtc",
                table: "Enrollments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ApprovalToken",
                table: "VisitorEvents",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovalTokenConsumedUtc",
                table: "VisitorEvents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovalTokenExpiresUtc",
                table: "VisitorEvents",
                type: "datetime2",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AcceptanceToken",
                table: "Enrollments");

            migrationBuilder.DropColumn(
                name: "AcceptanceTokenConsumedUtc",
                table: "Enrollments");

            migrationBuilder.DropColumn(
                name: "AcceptanceTokenExpiresUtc",
                table: "Enrollments");

            migrationBuilder.DropColumn(
                name: "ApprovalToken",
                table: "VisitorEvents");

            migrationBuilder.DropColumn(
                name: "ApprovalTokenConsumedUtc",
                table: "VisitorEvents");

            migrationBuilder.DropColumn(
                name: "ApprovalTokenExpiresUtc",
                table: "VisitorEvents");
        }
    }
}
