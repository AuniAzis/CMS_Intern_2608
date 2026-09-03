using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class AddMissingForeignKeyIndexes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_TrainingAttendances_StudentId",
                table: "TrainingAttendances",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingApplications_StudentId",
                table: "TrainingApplications",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_Students_CrmLeadId",
                table: "Students",
                column: "CrmLeadId");

            migrationBuilder.CreateIndex(
                name: "IX_Students_IntakeId",
                table: "Students",
                column: "IntakeId");

            migrationBuilder.CreateIndex(
                name: "IX_Students_ProgrammeId",
                table: "Students",
                column: "ProgrammeId");

            migrationBuilder.CreateIndex(
                name: "IX_Students_SchoolId",
                table: "Students",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_RoomBookings_RoomId",
                table: "RoomBookings",
                column: "RoomId");

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_ClassId",
                table: "Enrollments",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_GraduatedSemId",
                table: "Enrollments",
                column: "GraduatedSemId");

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_SchoolId",
                table: "Enrollments",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_SemesterId",
                table: "Enrollments",
                column: "SemesterId");

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceStudents_AttendanceScheduleId",
                table: "AttendanceStudents",
                column: "AttendanceScheduleId");

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceStudents_StudentId",
                table: "AttendanceStudents",
                column: "StudentId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TrainingAttendances_StudentId",
                table: "TrainingAttendances");

            migrationBuilder.DropIndex(
                name: "IX_TrainingApplications_StudentId",
                table: "TrainingApplications");

            migrationBuilder.DropIndex(
                name: "IX_Students_CrmLeadId",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_Students_IntakeId",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_Students_ProgrammeId",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_Students_SchoolId",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_RoomBookings_RoomId",
                table: "RoomBookings");

            migrationBuilder.DropIndex(
                name: "IX_Enrollments_ClassId",
                table: "Enrollments");

            migrationBuilder.DropIndex(
                name: "IX_Enrollments_GraduatedSemId",
                table: "Enrollments");

            migrationBuilder.DropIndex(
                name: "IX_Enrollments_SchoolId",
                table: "Enrollments");

            migrationBuilder.DropIndex(
                name: "IX_Enrollments_SemesterId",
                table: "Enrollments");

            migrationBuilder.DropIndex(
                name: "IX_AttendanceStudents_AttendanceScheduleId",
                table: "AttendanceStudents");

            migrationBuilder.DropIndex(
                name: "IX_AttendanceStudents_StudentId",
                table: "AttendanceStudents");
        }
    }
}
