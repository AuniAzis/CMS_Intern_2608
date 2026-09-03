using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class updateVisitorEvent : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DayVisit",
                table: "VisitorDetails");

            migrationBuilder.AddColumn<string>(
                name: "DayVisit",
                table: "VisitorEvents",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DayVisit",
                table: "VisitorEvents");

            migrationBuilder.AddColumn<string>(
                name: "DayVisit",
                table: "VisitorDetails",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
