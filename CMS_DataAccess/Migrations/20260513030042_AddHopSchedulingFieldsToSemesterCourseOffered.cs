using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class AddHopSchedulingFieldsToSemesterCourseOffered : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LectureSessions",
                table: "SemesterCourseOffereds",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "LecturerId",
                table: "SemesterCourseOffereds",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NumStudents",
                table: "SemesterCourseOffereds",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PracticalSessions",
                table: "SemesterCourseOffereds",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Remark",
                table: "SemesterCourseOffereds",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TutorialSessions",
                table: "SemesterCourseOffereds",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LectureSessions",
                table: "SemesterCourseOffereds");

            migrationBuilder.DropColumn(
                name: "LecturerId",
                table: "SemesterCourseOffereds");

            migrationBuilder.DropColumn(
                name: "NumStudents",
                table: "SemesterCourseOffereds");

            migrationBuilder.DropColumn(
                name: "PracticalSessions",
                table: "SemesterCourseOffereds");

            migrationBuilder.DropColumn(
                name: "Remark",
                table: "SemesterCourseOffereds");

            migrationBuilder.DropColumn(
                name: "TutorialSessions",
                table: "SemesterCourseOffereds");
        }
    }
}
