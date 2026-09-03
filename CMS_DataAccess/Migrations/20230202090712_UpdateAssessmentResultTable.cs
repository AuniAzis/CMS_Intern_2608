using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class UpdateAssessmentResultTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AcceptanceDate",
                table: "AssessmentResults");

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatedByUserId",
                table: "AssessmentResults",
                type: "uniqueidentifier",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UpdatedByUserId",
                table: "AssessmentResults");

            migrationBuilder.AddColumn<DateTime>(
                name: "AcceptanceDate",
                table: "AssessmentResults",
                type: "datetime2",
                nullable: true);
        }
    }
}
