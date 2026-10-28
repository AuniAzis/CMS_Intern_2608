using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class AddSKMDKMIntakesAndCourses : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "EndDate",
                table: "TVETCompanies",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "HeadInstructorId",
                table: "TVETCompanies",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "TVETCompanies",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "OrientationDate",
                table: "TVETCompanies",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SKMDKMProgrammeId",
                table: "TVETCompanies",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "StartDate",
                table: "TVETCompanies",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LevelFrom",
                table: "SKMDKMProgrammes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LevelTo",
                table: "SKMDKMProgrammes",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "SKMDKMCourses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SKMDKMProgrammeId = table.Column<int>(type: "int", nullable: false),
                    Level = table.Column<int>(type: "int", nullable: true),
                    UnitCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DurationMonths = table.Column<int>(type: "int", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SKMDKMCourses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SKMDKMCourses_SKMDKMProgrammes_SKMDKMProgrammeId",
                        column: x => x.SKMDKMProgrammeId,
                        principalTable: "SKMDKMProgrammes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TVETCompanyBuddies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TVETCompanyId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TVETCompanyBuddies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TVETCompanyBuddies_TVETCompanies_TVETCompanyId",
                        column: x => x.TVETCompanyId,
                        principalTable: "TVETCompanies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TVETCompanies_SKMDKMProgrammeId",
                table: "TVETCompanies",
                column: "SKMDKMProgrammeId");

            migrationBuilder.CreateIndex(
                name: "IX_SKMDKMCourses_Code",
                table: "SKMDKMCourses",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SKMDKMCourses_SKMDKMProgrammeId",
                table: "SKMDKMCourses",
                column: "SKMDKMProgrammeId");

            migrationBuilder.CreateIndex(
                name: "IX_TVETCompanyBuddies_TVETCompanyId_UserId",
                table: "TVETCompanyBuddies",
                columns: new[] { "TVETCompanyId", "UserId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_TVETCompanies_SKMDKMProgrammes_SKMDKMProgrammeId",
                table: "TVETCompanies",
                column: "SKMDKMProgrammeId",
                principalTable: "SKMDKMProgrammes",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TVETCompanies_SKMDKMProgrammes_SKMDKMProgrammeId",
                table: "TVETCompanies");

            migrationBuilder.DropTable(
                name: "SKMDKMCourses");

            migrationBuilder.DropTable(
                name: "TVETCompanyBuddies");

            migrationBuilder.DropIndex(
                name: "IX_TVETCompanies_SKMDKMProgrammeId",
                table: "TVETCompanies");

            migrationBuilder.DropColumn(
                name: "EndDate",
                table: "TVETCompanies");

            migrationBuilder.DropColumn(
                name: "HeadInstructorId",
                table: "TVETCompanies");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "TVETCompanies");

            migrationBuilder.DropColumn(
                name: "OrientationDate",
                table: "TVETCompanies");

            migrationBuilder.DropColumn(
                name: "SKMDKMProgrammeId",
                table: "TVETCompanies");

            migrationBuilder.DropColumn(
                name: "StartDate",
                table: "TVETCompanies");

            migrationBuilder.DropColumn(
                name: "LevelFrom",
                table: "SKMDKMProgrammes");

            migrationBuilder.DropColumn(
                name: "LevelTo",
                table: "SKMDKMProgrammes");
        }
    }
}
