using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class addcoloumAssessmentTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CloCourseId",
                table: "Assessments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedByUserId",
                table: "Assessments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "Assessments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatedByUserId",
                table: "Assessments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedDate",
                table: "Assessments",
                type: "datetime2",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CloCourseId",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "UpdatedByUserId",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "UpdatedDate",
                table: "Assessments");
        }
    }
}
