using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class AddSKMDKMCourseClasses : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SKMDKMCourseId",
                table: "SKMClasses",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SecondInstructorId",
                table: "SKMClasses",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TVETCompanyId",
                table: "SKMClasses",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SKMDKMCourseId",
                table: "DKMClasses",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SecondInstructorId",
                table: "DKMClasses",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TVETCompanyId",
                table: "DKMClasses",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "DKMClassStudents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DKMClassId = table.Column<int>(type: "int", nullable: false),
                    DKMStudentId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DKMClassStudents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DKMClassStudents_DKMClasses_DKMClassId",
                        column: x => x.DKMClassId,
                        principalTable: "DKMClasses",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DKMClassStudents_TVETEnrollments_DKMStudentId",
                        column: x => x.DKMStudentId,
                        principalTable: "TVETEnrollments",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SKMClassStudents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SKMClassId = table.Column<int>(type: "int", nullable: false),
                    SKMStudentId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SKMClassStudents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SKMClassStudents_SKMClasses_SKMClassId",
                        column: x => x.SKMClassId,
                        principalTable: "SKMClasses",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SKMClassStudents_TVETEnrollments_SKMStudentId",
                        column: x => x.SKMStudentId,
                        principalTable: "TVETEnrollments",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_SKMClasses_SKMDKMCourseId",
                table: "SKMClasses",
                column: "SKMDKMCourseId");

            migrationBuilder.CreateIndex(
                name: "IX_SKMClasses_TVETCompanyId",
                table: "SKMClasses",
                column: "TVETCompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_DKMClasses_SKMDKMCourseId",
                table: "DKMClasses",
                column: "SKMDKMCourseId");

            migrationBuilder.CreateIndex(
                name: "IX_DKMClasses_TVETCompanyId",
                table: "DKMClasses",
                column: "TVETCompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_DKMClassStudents_DKMClassId_DKMStudentId",
                table: "DKMClassStudents",
                columns: new[] { "DKMClassId", "DKMStudentId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DKMClassStudents_DKMStudentId",
                table: "DKMClassStudents",
                column: "DKMStudentId");

            migrationBuilder.CreateIndex(
                name: "IX_SKMClassStudents_SKMClassId_SKMStudentId",
                table: "SKMClassStudents",
                columns: new[] { "SKMClassId", "SKMStudentId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SKMClassStudents_SKMStudentId",
                table: "SKMClassStudents",
                column: "SKMStudentId");

            migrationBuilder.AddForeignKey(
                name: "FK_DKMClasses_SKMDKMCourses_SKMDKMCourseId",
                table: "DKMClasses",
                column: "SKMDKMCourseId",
                principalTable: "SKMDKMCourses",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DKMClasses_TVETCompanies_TVETCompanyId",
                table: "DKMClasses",
                column: "TVETCompanyId",
                principalTable: "TVETCompanies",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SKMClasses_SKMDKMCourses_SKMDKMCourseId",
                table: "SKMClasses",
                column: "SKMDKMCourseId",
                principalTable: "SKMDKMCourses",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SKMClasses_TVETCompanies_TVETCompanyId",
                table: "SKMClasses",
                column: "TVETCompanyId",
                principalTable: "TVETCompanies",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DKMClasses_SKMDKMCourses_SKMDKMCourseId",
                table: "DKMClasses");

            migrationBuilder.DropForeignKey(
                name: "FK_DKMClasses_TVETCompanies_TVETCompanyId",
                table: "DKMClasses");

            migrationBuilder.DropForeignKey(
                name: "FK_SKMClasses_SKMDKMCourses_SKMDKMCourseId",
                table: "SKMClasses");

            migrationBuilder.DropForeignKey(
                name: "FK_SKMClasses_TVETCompanies_TVETCompanyId",
                table: "SKMClasses");

            migrationBuilder.DropTable(
                name: "DKMClassStudents");

            migrationBuilder.DropTable(
                name: "SKMClassStudents");

            migrationBuilder.DropIndex(
                name: "IX_SKMClasses_SKMDKMCourseId",
                table: "SKMClasses");

            migrationBuilder.DropIndex(
                name: "IX_SKMClasses_TVETCompanyId",
                table: "SKMClasses");

            migrationBuilder.DropIndex(
                name: "IX_DKMClasses_SKMDKMCourseId",
                table: "DKMClasses");

            migrationBuilder.DropIndex(
                name: "IX_DKMClasses_TVETCompanyId",
                table: "DKMClasses");

            migrationBuilder.DropColumn(
                name: "SKMDKMCourseId",
                table: "SKMClasses");

            migrationBuilder.DropColumn(
                name: "SecondInstructorId",
                table: "SKMClasses");

            migrationBuilder.DropColumn(
                name: "TVETCompanyId",
                table: "SKMClasses");

            migrationBuilder.DropColumn(
                name: "SKMDKMCourseId",
                table: "DKMClasses");

            migrationBuilder.DropColumn(
                name: "SecondInstructorId",
                table: "DKMClasses");

            migrationBuilder.DropColumn(
                name: "TVETCompanyId",
                table: "DKMClasses");
        }
    }
}
