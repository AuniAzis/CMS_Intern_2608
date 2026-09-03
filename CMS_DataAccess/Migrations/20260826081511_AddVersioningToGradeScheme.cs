using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class AddVersioningToGradeScheme : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "StartingSemesterId",
                table: "GradeSchemes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SupersedesGradeSchemeId",
                table: "GradeSchemes",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_GradeSchemes_StartingSemesterId",
                table: "GradeSchemes",
                column: "StartingSemesterId");

            migrationBuilder.CreateIndex(
                name: "IX_GradeSchemes_SupersedesGradeSchemeId",
                table: "GradeSchemes",
                column: "SupersedesGradeSchemeId");

            migrationBuilder.AddForeignKey(
                name: "FK_GradeSchemes_GradeSchemes_SupersedesGradeSchemeId",
                table: "GradeSchemes",
                column: "SupersedesGradeSchemeId",
                principalTable: "GradeSchemes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_GradeSchemes_Semesters_StartingSemesterId",
                table: "GradeSchemes",
                column: "StartingSemesterId",
                principalTable: "Semesters",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GradeSchemes_GradeSchemes_SupersedesGradeSchemeId",
                table: "GradeSchemes");

            migrationBuilder.DropForeignKey(
                name: "FK_GradeSchemes_Semesters_StartingSemesterId",
                table: "GradeSchemes");

            migrationBuilder.DropIndex(
                name: "IX_GradeSchemes_StartingSemesterId",
                table: "GradeSchemes");

            migrationBuilder.DropIndex(
                name: "IX_GradeSchemes_SupersedesGradeSchemeId",
                table: "GradeSchemes");

            migrationBuilder.DropColumn(
                name: "StartingSemesterId",
                table: "GradeSchemes");

            migrationBuilder.DropColumn(
                name: "SupersedesGradeSchemeId",
                table: "GradeSchemes");
        }
    }
}
