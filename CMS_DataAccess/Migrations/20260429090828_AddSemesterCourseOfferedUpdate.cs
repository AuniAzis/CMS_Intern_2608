using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class AddSemesterCourseOfferedUpdate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SemesterCourseOffereds_Intakes_IntakeId",
                table: "SemesterCourseOffereds");

            migrationBuilder.DropIndex(
                name: "IX_SemesterCourseOffereds_IntakeId",
                table: "SemesterCourseOffereds");

            migrationBuilder.DropColumn(
                name: "IntakeId",
                table: "SemesterCourseOffereds");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IntakeId",
                table: "SemesterCourseOffereds",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_SemesterCourseOffereds_IntakeId",
                table: "SemesterCourseOffereds",
                column: "IntakeId");

            migrationBuilder.AddForeignKey(
                name: "FK_SemesterCourseOffereds_Intakes_IntakeId",
                table: "SemesterCourseOffereds",
                column: "IntakeId",
                principalTable: "Intakes",
                principalColumn: "Id");
        }
    }
}
