using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class updateEnrollmentTableaddMoreData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Duration",
                table: "Enrollments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IntakeId",
                table: "Enrollments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModeOfStudy",
                table: "Enrollments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StartSemester",
                table: "Enrollments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StudentNumber",
                table: "Enrollments",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Duration",
                table: "Enrollments");

            migrationBuilder.DropColumn(
                name: "IntakeId",
                table: "Enrollments");

            migrationBuilder.DropColumn(
                name: "ModeOfStudy",
                table: "Enrollments");

            migrationBuilder.DropColumn(
                name: "StartSemester",
                table: "Enrollments");

            migrationBuilder.DropColumn(
                name: "StudentNumber",
                table: "Enrollments");
        }
    }
}
