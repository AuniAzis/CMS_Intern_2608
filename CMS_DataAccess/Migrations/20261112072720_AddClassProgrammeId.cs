using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class AddClassProgrammeId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProgrammeId",
                table: "SKMClasses",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProgrammeId",
                table: "DKMClasses",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SKMClasses_ProgrammeId",
                table: "SKMClasses",
                column: "ProgrammeId");

            migrationBuilder.CreateIndex(
                name: "IX_DKMClasses_ProgrammeId",
                table: "DKMClasses",
                column: "ProgrammeId");

            migrationBuilder.AddForeignKey(
                name: "FK_DKMClasses_Programmes_ProgrammeId",
                table: "DKMClasses",
                column: "ProgrammeId",
                principalTable: "Programmes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SKMClasses_Programmes_ProgrammeId",
                table: "SKMClasses",
                column: "ProgrammeId",
                principalTable: "Programmes",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DKMClasses_Programmes_ProgrammeId",
                table: "DKMClasses");

            migrationBuilder.DropForeignKey(
                name: "FK_SKMClasses_Programmes_ProgrammeId",
                table: "SKMClasses");

            migrationBuilder.DropIndex(
                name: "IX_SKMClasses_ProgrammeId",
                table: "SKMClasses");

            migrationBuilder.DropIndex(
                name: "IX_DKMClasses_ProgrammeId",
                table: "DKMClasses");

            migrationBuilder.DropColumn(
                name: "ProgrammeId",
                table: "SKMClasses");

            migrationBuilder.DropColumn(
                name: "ProgrammeId",
                table: "DKMClasses");
        }
    }
}
