using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class RemoveSKMDKMProgrammes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SKMDKMCourses_SKMDKMProgrammes_SKMDKMProgrammeId",
                table: "SKMDKMCourses");

            migrationBuilder.DropForeignKey(
                name: "FK_SKMDKMProgrammeCustomFields_SKMDKMProgrammes_SKMDKMProgrammeId",
                table: "SKMDKMProgrammeCustomFields");

            migrationBuilder.DropForeignKey(
                name: "FK_SKMDKMProgrammeLetterThresholds_SKMDKMProgrammes_SKMDKMProgrammeId",
                table: "SKMDKMProgrammeLetterThresholds");

            migrationBuilder.DropForeignKey(
                name: "FK_TVETCompanies_SKMDKMProgrammes_SKMDKMProgrammeId",
                table: "TVETCompanies");

            migrationBuilder.DropForeignKey(
                name: "FK_TVETEnrollments_SKMDKMProgrammes_SKMDKMProgrammeId",
                table: "TVETEnrollments");

            migrationBuilder.DropTable(
                name: "SKMDKMProgrammes");

            migrationBuilder.DropIndex(
                name: "IX_TVETEnrollments_SKMDKMProgrammeId",
                table: "TVETEnrollments");

            migrationBuilder.DropIndex(
                name: "IX_TVETCompanies_SKMDKMProgrammeId",
                table: "TVETCompanies");

            migrationBuilder.DropIndex(
                name: "IX_SKMDKMProgrammeLetterThresholds_ProgrammeId",
                table: "SKMDKMProgrammeLetterThresholds");

            migrationBuilder.DropIndex(
                name: "IX_SKMDKMProgrammeLetterThresholds_SKMDKMProgrammeId_LetterType",
                table: "SKMDKMProgrammeLetterThresholds");

            migrationBuilder.DropIndex(
                name: "IX_SKMDKMProgrammeCustomFields_SKMDKMProgrammeId",
                table: "SKMDKMProgrammeCustomFields");

            migrationBuilder.DropIndex(
                name: "IX_SKMDKMCourses_SKMDKMProgrammeId",
                table: "SKMDKMCourses");

            migrationBuilder.DropColumn(
                name: "SKMDKMProgrammeId",
                table: "TVETEnrollments");

            migrationBuilder.DropColumn(
                name: "SKMDKMProgrammeId",
                table: "TVETCompanies");

            migrationBuilder.DropColumn(
                name: "SKMDKMProgrammeId",
                table: "SKMDKMProgrammeLetterThresholds");

            migrationBuilder.DropColumn(
                name: "SKMDKMProgrammeId",
                table: "SKMDKMProgrammeCustomFields");

            migrationBuilder.DropColumn(
                name: "SKMDKMProgrammeId",
                table: "SKMDKMCourses");

            migrationBuilder.AlterColumn<int>(
                name: "ProgrammeId",
                table: "SKMDKMProgrammeLetterThresholds",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ProgrammeId",
                table: "SKMDKMProgrammeCustomFields",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ProgrammeId",
                table: "SKMDKMCourses",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SKMDKMProgrammeLetterThresholds_ProgrammeId_LetterType",
                table: "SKMDKMProgrammeLetterThresholds",
                columns: new[] { "ProgrammeId", "LetterType" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SKMDKMProgrammeLetterThresholds_ProgrammeId_LetterType",
                table: "SKMDKMProgrammeLetterThresholds");

            migrationBuilder.AddColumn<int>(
                name: "SKMDKMProgrammeId",
                table: "TVETEnrollments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SKMDKMProgrammeId",
                table: "TVETCompanies",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ProgrammeId",
                table: "SKMDKMProgrammeLetterThresholds",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "SKMDKMProgrammeId",
                table: "SKMDKMProgrammeLetterThresholds",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "ProgrammeId",
                table: "SKMDKMProgrammeCustomFields",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "SKMDKMProgrammeId",
                table: "SKMDKMProgrammeCustomFields",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "ProgrammeId",
                table: "SKMDKMCourses",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "SKMDKMProgrammeId",
                table: "SKMDKMCourses",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "SKMDKMProgrammes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    LeaveQuota = table.Column<double>(type: "float", nullable: true),
                    LevelFrom = table.Column<int>(type: "int", nullable: true),
                    LevelTo = table.Column<int>(type: "int", nullable: true),
                    Module = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Remark = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StudyDuration = table.Column<decimal>(type: "decimal(4,1)", precision: 4, scale: 1, nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SKMDKMProgrammes", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TVETEnrollments_SKMDKMProgrammeId",
                table: "TVETEnrollments",
                column: "SKMDKMProgrammeId");

            migrationBuilder.CreateIndex(
                name: "IX_TVETCompanies_SKMDKMProgrammeId",
                table: "TVETCompanies",
                column: "SKMDKMProgrammeId");

            migrationBuilder.CreateIndex(
                name: "IX_SKMDKMProgrammeLetterThresholds_ProgrammeId",
                table: "SKMDKMProgrammeLetterThresholds",
                column: "ProgrammeId");

            migrationBuilder.CreateIndex(
                name: "IX_SKMDKMProgrammeLetterThresholds_SKMDKMProgrammeId_LetterType",
                table: "SKMDKMProgrammeLetterThresholds",
                columns: new[] { "SKMDKMProgrammeId", "LetterType" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SKMDKMProgrammeCustomFields_SKMDKMProgrammeId",
                table: "SKMDKMProgrammeCustomFields",
                column: "SKMDKMProgrammeId");

            migrationBuilder.CreateIndex(
                name: "IX_SKMDKMCourses_SKMDKMProgrammeId",
                table: "SKMDKMCourses",
                column: "SKMDKMProgrammeId");

            migrationBuilder.CreateIndex(
                name: "IX_SKMDKMProgrammes_Name",
                table: "SKMDKMProgrammes",
                column: "Name",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_SKMDKMCourses_SKMDKMProgrammes_SKMDKMProgrammeId",
                table: "SKMDKMCourses",
                column: "SKMDKMProgrammeId",
                principalTable: "SKMDKMProgrammes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SKMDKMProgrammeCustomFields_SKMDKMProgrammes_SKMDKMProgrammeId",
                table: "SKMDKMProgrammeCustomFields",
                column: "SKMDKMProgrammeId",
                principalTable: "SKMDKMProgrammes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SKMDKMProgrammeLetterThresholds_SKMDKMProgrammes_SKMDKMProgrammeId",
                table: "SKMDKMProgrammeLetterThresholds",
                column: "SKMDKMProgrammeId",
                principalTable: "SKMDKMProgrammes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TVETCompanies_SKMDKMProgrammes_SKMDKMProgrammeId",
                table: "TVETCompanies",
                column: "SKMDKMProgrammeId",
                principalTable: "SKMDKMProgrammes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TVETEnrollments_SKMDKMProgrammes_SKMDKMProgrammeId",
                table: "TVETEnrollments",
                column: "SKMDKMProgrammeId",
                principalTable: "SKMDKMProgrammes",
                principalColumn: "Id");
        }
    }
}
