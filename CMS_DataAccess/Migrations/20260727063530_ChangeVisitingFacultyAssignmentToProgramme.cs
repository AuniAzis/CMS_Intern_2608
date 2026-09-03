using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class ChangeVisitingFacultyAssignmentToProgramme : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FacultyUserId",
                table: "VisitingFacultyAssignments");

            migrationBuilder.AddColumn<int>(
                name: "ProgrammeId",
                table: "VisitingFacultyAssignments",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProgrammeId",
                table: "VisitingFacultyAssignments");

            migrationBuilder.AddColumn<Guid>(
                name: "FacultyUserId",
                table: "VisitingFacultyAssignments",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));
        }
    }
}
