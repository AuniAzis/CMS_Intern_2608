using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class UpdateProgPlanTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_ProgrammePlans_CourseId",
                table: "ProgrammePlans",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_ProgrammePlans_IntakeId",
                table: "ProgrammePlans",
                column: "IntakeId");

            migrationBuilder.CreateIndex(
                name: "IX_ProgrammePlans_ProgrammeId",
                table: "ProgrammePlans",
                column: "ProgrammeId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProgrammePlans_Courses_CourseId",
                table: "ProgrammePlans",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ProgrammePlans_Intakes_IntakeId",
                table: "ProgrammePlans",
                column: "IntakeId",
                principalTable: "Intakes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ProgrammePlans_Programmes_ProgrammeId",
                table: "ProgrammePlans",
                column: "ProgrammeId",
                principalTable: "Programmes",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProgrammePlans_Courses_CourseId",
                table: "ProgrammePlans");

            migrationBuilder.DropForeignKey(
                name: "FK_ProgrammePlans_Intakes_IntakeId",
                table: "ProgrammePlans");

            migrationBuilder.DropForeignKey(
                name: "FK_ProgrammePlans_Programmes_ProgrammeId",
                table: "ProgrammePlans");

            migrationBuilder.DropIndex(
                name: "IX_ProgrammePlans_CourseId",
                table: "ProgrammePlans");

            migrationBuilder.DropIndex(
                name: "IX_ProgrammePlans_IntakeId",
                table: "ProgrammePlans");

            migrationBuilder.DropIndex(
                name: "IX_ProgrammePlans_ProgrammeId",
                table: "ProgrammePlans");
        }
    }
}
