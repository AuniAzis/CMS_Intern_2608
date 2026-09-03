using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class AddSemesterCourseOffered : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SemesterCourseOffereds",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProgrammeId = table.Column<int>(type: "int", nullable: false),
                    SemesterId = table.Column<int>(type: "int", nullable: false),
                    CourseId = table.Column<int>(type: "int", nullable: false),
                    IntakeId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SemesterCourseOffereds", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SemesterCourseOffereds_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SemesterCourseOffereds_Intakes_IntakeId",
                        column: x => x.IntakeId,
                        principalTable: "Intakes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SemesterCourseOffereds_Programmes_ProgrammeId",
                        column: x => x.ProgrammeId,
                        principalTable: "Programmes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SemesterCourseOffereds_Semesters_SemesterId",
                        column: x => x.SemesterId,
                        principalTable: "Semesters",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_SemesterCourseOffereds_CourseId",
                table: "SemesterCourseOffereds",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_SemesterCourseOffereds_IntakeId",
                table: "SemesterCourseOffereds",
                column: "IntakeId");

            migrationBuilder.CreateIndex(
                name: "IX_SemesterCourseOffereds_ProgrammeId",
                table: "SemesterCourseOffereds",
                column: "ProgrammeId");

            migrationBuilder.CreateIndex(
                name: "IX_SemesterCourseOffereds_SemesterId",
                table: "SemesterCourseOffereds",
                column: "SemesterId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SemesterCourseOffereds");
        }
    }
}
