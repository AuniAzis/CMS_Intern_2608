using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class Update_AddSecondaryData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentAcademics_Students_StudentId",
                table: "StudentAcademics");

            migrationBuilder.DropIndex(
                name: "IX_StudentAcademics_ExamType",
                table: "StudentAcademics");

            migrationBuilder.DropIndex(
                name: "IX_StudentAcademics_StudentId",
                table: "StudentAcademics");

            migrationBuilder.DropColumn(
                name: "ExamType",
                table: "StudentAcademics");

            migrationBuilder.DropColumn(
                name: "Subject",
                table: "StudentAcademics");

            migrationBuilder.AlterColumn<string>(
                name: "Grade",
                table: "StudentAcademics",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(32)",
                oldMaxLength: 32);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedByUserId",
                table: "StudentAcademics",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "ExamTypeId",
                table: "StudentAcademics",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SecondarySubjectId",
                table: "StudentAcademics",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatedByUserId",
                table: "StudentAcademics",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ExamTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExamTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SecondarySubjects",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExamTypeId = table.Column<int>(type: "int", nullable: false),
                    SubjectName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SubjectCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SecondarySubjects", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ExamTypes");

            migrationBuilder.DropTable(
                name: "SecondarySubjects");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "StudentAcademics");

            migrationBuilder.DropColumn(
                name: "ExamTypeId",
                table: "StudentAcademics");

            migrationBuilder.DropColumn(
                name: "SecondarySubjectId",
                table: "StudentAcademics");

            migrationBuilder.DropColumn(
                name: "UpdatedByUserId",
                table: "StudentAcademics");

            migrationBuilder.AlterColumn<string>(
                name: "Grade",
                table: "StudentAcademics",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "ExamType",
                table: "StudentAcademics",
                type: "nvarchar(16)",
                maxLength: 16,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Subject",
                table: "StudentAcademics",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_StudentAcademics_ExamType",
                table: "StudentAcademics",
                column: "ExamType");

            migrationBuilder.CreateIndex(
                name: "IX_StudentAcademics_StudentId",
                table: "StudentAcademics",
                column: "StudentId");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentAcademics_Students_StudentId",
                table: "StudentAcademics",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
