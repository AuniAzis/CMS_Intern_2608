using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class AddSKMLeaveSessionAndTimetable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SKMAttendanceSessionId",
                table: "SKMLeaveApplications",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Topic",
                table: "SKMAttendanceSessions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Venue",
                table: "SKMAttendanceSessions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SKMLeaveApplications_SKMAttendanceSessionId",
                table: "SKMLeaveApplications",
                column: "SKMAttendanceSessionId");

            migrationBuilder.CreateIndex(
                name: "IX_SKMLeaveApplications_SKMStudentId_SKMAttendanceSessionId",
                table: "SKMLeaveApplications",
                columns: new[] { "SKMStudentId", "SKMAttendanceSessionId" },
                unique: true,
                filter: "[SKMAttendanceSessionId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_SKMLeaveApplications_SKMAttendanceSessions_SKMAttendanceSessionId",
                table: "SKMLeaveApplications",
                column: "SKMAttendanceSessionId",
                principalTable: "SKMAttendanceSessions",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SKMLeaveApplications_SKMAttendanceSessions_SKMAttendanceSessionId",
                table: "SKMLeaveApplications");

            migrationBuilder.DropIndex(
                name: "IX_SKMLeaveApplications_SKMAttendanceSessionId",
                table: "SKMLeaveApplications");

            migrationBuilder.DropIndex(
                name: "IX_SKMLeaveApplications_SKMStudentId_SKMAttendanceSessionId",
                table: "SKMLeaveApplications");

            migrationBuilder.DropColumn(
                name: "SKMAttendanceSessionId",
                table: "SKMLeaveApplications");

            migrationBuilder.DropColumn(
                name: "Topic",
                table: "SKMAttendanceSessions");

            migrationBuilder.DropColumn(
                name: "Venue",
                table: "SKMAttendanceSessions");
        }
    }
}
