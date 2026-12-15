using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class AddProgrammeTypeAndTVETProgrammeLinks : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProgrammeId",
                table: "TVETCompanies",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProgrammeId",
                table: "SKMDKMProgrammeLetterThresholds",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProgrammeId",
                table: "SKMDKMProgrammeCustomFields",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProgrammeId",
                table: "SKMDKMCourses",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "LeaveQuota",
                table: "Programmes",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LevelFrom",
                table: "Programmes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LevelTo",
                table: "Programmes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProgrammeType",
                table: "Programmes",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TVETCompanies_ProgrammeId",
                table: "TVETCompanies",
                column: "ProgrammeId");

            migrationBuilder.CreateIndex(
                name: "IX_SKMDKMProgrammeLetterThresholds_ProgrammeId",
                table: "SKMDKMProgrammeLetterThresholds",
                column: "ProgrammeId");

            migrationBuilder.CreateIndex(
                name: "IX_SKMDKMProgrammeCustomFields_ProgrammeId",
                table: "SKMDKMProgrammeCustomFields",
                column: "ProgrammeId");

            migrationBuilder.CreateIndex(
                name: "IX_SKMDKMCourses_ProgrammeId",
                table: "SKMDKMCourses",
                column: "ProgrammeId");

            migrationBuilder.AddForeignKey(
                name: "FK_SKMDKMCourses_Programmes_ProgrammeId",
                table: "SKMDKMCourses",
                column: "ProgrammeId",
                principalTable: "Programmes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SKMDKMProgrammeCustomFields_Programmes_ProgrammeId",
                table: "SKMDKMProgrammeCustomFields",
                column: "ProgrammeId",
                principalTable: "Programmes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SKMDKMProgrammeLetterThresholds_Programmes_ProgrammeId",
                table: "SKMDKMProgrammeLetterThresholds",
                column: "ProgrammeId",
                principalTable: "Programmes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TVETCompanies_Programmes_ProgrammeId",
                table: "TVETCompanies",
                column: "ProgrammeId",
                principalTable: "Programmes",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SKMDKMCourses_Programmes_ProgrammeId",
                table: "SKMDKMCourses");

            migrationBuilder.DropForeignKey(
                name: "FK_SKMDKMProgrammeCustomFields_Programmes_ProgrammeId",
                table: "SKMDKMProgrammeCustomFields");

            migrationBuilder.DropForeignKey(
                name: "FK_SKMDKMProgrammeLetterThresholds_Programmes_ProgrammeId",
                table: "SKMDKMProgrammeLetterThresholds");

            migrationBuilder.DropForeignKey(
                name: "FK_TVETCompanies_Programmes_ProgrammeId",
                table: "TVETCompanies");

            migrationBuilder.DropIndex(
                name: "IX_TVETCompanies_ProgrammeId",
                table: "TVETCompanies");

            migrationBuilder.DropIndex(
                name: "IX_SKMDKMProgrammeLetterThresholds_ProgrammeId",
                table: "SKMDKMProgrammeLetterThresholds");

            migrationBuilder.DropIndex(
                name: "IX_SKMDKMProgrammeCustomFields_ProgrammeId",
                table: "SKMDKMProgrammeCustomFields");

            migrationBuilder.DropIndex(
                name: "IX_SKMDKMCourses_ProgrammeId",
                table: "SKMDKMCourses");

            migrationBuilder.DropColumn(
                name: "ProgrammeId",
                table: "TVETCompanies");

            migrationBuilder.DropColumn(
                name: "ProgrammeId",
                table: "SKMDKMProgrammeLetterThresholds");

            migrationBuilder.DropColumn(
                name: "ProgrammeId",
                table: "SKMDKMProgrammeCustomFields");

            migrationBuilder.DropColumn(
                name: "ProgrammeId",
                table: "SKMDKMCourses");

            migrationBuilder.DropColumn(
                name: "LeaveQuota",
                table: "Programmes");

            migrationBuilder.DropColumn(
                name: "LevelFrom",
                table: "Programmes");

            migrationBuilder.DropColumn(
                name: "LevelTo",
                table: "Programmes");

            migrationBuilder.DropColumn(
                name: "ProgrammeType",
                table: "Programmes");
        }
    }
}
