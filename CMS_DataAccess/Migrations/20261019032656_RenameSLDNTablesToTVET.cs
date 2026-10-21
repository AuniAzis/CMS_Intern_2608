using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class RenameSLDNTablesToTVET : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_SLDNStudents",
                table: "SLDNStudents");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SLDNCompanies",
                table: "SLDNCompanies");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SLDNClassSchedules",
                table: "SLDNClassSchedules");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SLDNClasses",
                table: "SLDNClasses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SLDNClassAttendances",
                table: "SLDNClassAttendances");

            migrationBuilder.RenameTable(
                name: "SLDNStudents",
                newName: "TVETStudents");

            migrationBuilder.RenameTable(
                name: "SLDNCompanies",
                newName: "TVETCompanies");

            migrationBuilder.RenameTable(
                name: "SLDNClassSchedules",
                newName: "TVETClassSchedules");

            migrationBuilder.RenameTable(
                name: "SLDNClasses",
                newName: "TVETClasses");

            migrationBuilder.RenameTable(
                name: "SLDNClassAttendances",
                newName: "TVETClassAttendances");

            migrationBuilder.RenameColumn(
                name: "SLDNCompanyId",
                table: "TVETClasses",
                newName: "TVETCompanyId");

            migrationBuilder.RenameColumn(
                name: "SLDNStudentId",
                table: "TVETClassAttendances",
                newName: "TVETStudentId");

            migrationBuilder.RenameColumn(
                name: "SLDNScheduleId",
                table: "TVETClassAttendances",
                newName: "TVETScheduleId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TVETStudents",
                table: "TVETStudents",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TVETCompanies",
                table: "TVETCompanies",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TVETClassSchedules",
                table: "TVETClassSchedules",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TVETClasses",
                table: "TVETClasses",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TVETClassAttendances",
                table: "TVETClassAttendances",
                column: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_TVETStudents",
                table: "TVETStudents");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TVETCompanies",
                table: "TVETCompanies");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TVETClassSchedules",
                table: "TVETClassSchedules");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TVETClasses",
                table: "TVETClasses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TVETClassAttendances",
                table: "TVETClassAttendances");

            migrationBuilder.RenameTable(
                name: "TVETStudents",
                newName: "SLDNStudents");

            migrationBuilder.RenameTable(
                name: "TVETCompanies",
                newName: "SLDNCompanies");

            migrationBuilder.RenameTable(
                name: "TVETClassSchedules",
                newName: "SLDNClassSchedules");

            migrationBuilder.RenameTable(
                name: "TVETClasses",
                newName: "SLDNClasses");

            migrationBuilder.RenameTable(
                name: "TVETClassAttendances",
                newName: "SLDNClassAttendances");

            migrationBuilder.RenameColumn(
                name: "TVETCompanyId",
                table: "SLDNClasses",
                newName: "SLDNCompanyId");

            migrationBuilder.RenameColumn(
                name: "TVETStudentId",
                table: "SLDNClassAttendances",
                newName: "SLDNStudentId");

            migrationBuilder.RenameColumn(
                name: "TVETScheduleId",
                table: "SLDNClassAttendances",
                newName: "SLDNScheduleId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SLDNStudents",
                table: "SLDNStudents",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SLDNCompanies",
                table: "SLDNCompanies",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SLDNClassSchedules",
                table: "SLDNClassSchedules",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SLDNClasses",
                table: "SLDNClasses",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SLDNClassAttendances",
                table: "SLDNClassAttendances",
                column: "Id");
        }
    }
}
