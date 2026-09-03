using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class UpdateTablePublicHolidayandClassTimetable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CreatedByUser",
                table: "PublicHolidays",
                newName: "CreatedByUserId");

            migrationBuilder.RenameColumn(
                name: "CreatedByUser",
                table: "ClassTimetables",
                newName: "CreatedByUserId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CreatedByUserId",
                table: "PublicHolidays",
                newName: "CreatedByUser");

            migrationBuilder.RenameColumn(
                name: "CreatedByUserId",
                table: "ClassTimetables",
                newName: "CreatedByUser");
        }
    }
}
