using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class AddSKMWarningLetter : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SKMWarningLetters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SKMStudentId = table.Column<int>(type: "int", nullable: false),
                    SKMClassId = table.Column<int>(type: "int", nullable: true),
                    LetterType = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    AbsenceDaysAtSend = table.Column<double>(type: "float", nullable: false),
                    MeetingRemarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MeetingDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MeetingVenue = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    SentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SentByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StudentEmailSnapshot = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CcEmailSnapshot = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SKMWarningLetters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SKMWarningLetters_SKMClasses_SKMClassId",
                        column: x => x.SKMClassId,
                        principalTable: "SKMClasses",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SKMWarningLetters_SKMStudents_SKMStudentId",
                        column: x => x.SKMStudentId,
                        principalTable: "SKMStudents",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_SKMWarningLetters_SKMClassId",
                table: "SKMWarningLetters",
                column: "SKMClassId");

            migrationBuilder.CreateIndex(
                name: "IX_SKMWarningLetters_SKMStudentId_LetterType",
                table: "SKMWarningLetters",
                columns: new[] { "SKMStudentId", "LetterType" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SKMWarningLetters");
        }
    }
}
