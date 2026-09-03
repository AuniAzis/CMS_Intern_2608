using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class UpdateSemesterTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Year",
                table: "Semesters");

            migrationBuilder.AddColumn<DateTime>(
                name: "ExamEndDate",
                table: "Semesters",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ExamStartDate",
                table: "Semesters",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MonthYear",
                table: "Semesters",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "OrientationDate",
                table: "Semesters",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ResultDate",
                table: "Semesters",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SemBreakEndDate",
                table: "Semesters",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SemBreakStartDate",
                table: "Semesters",
                type: "datetime2",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExamEndDate",
                table: "Semesters");

            migrationBuilder.DropColumn(
                name: "ExamStartDate",
                table: "Semesters");

            migrationBuilder.DropColumn(
                name: "MonthYear",
                table: "Semesters");

            migrationBuilder.DropColumn(
                name: "OrientationDate",
                table: "Semesters");

            migrationBuilder.DropColumn(
                name: "ResultDate",
                table: "Semesters");

            migrationBuilder.DropColumn(
                name: "SemBreakEndDate",
                table: "Semesters");

            migrationBuilder.DropColumn(
                name: "SemBreakStartDate",
                table: "Semesters");

            migrationBuilder.AddColumn<int>(
                name: "Year",
                table: "Semesters",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
