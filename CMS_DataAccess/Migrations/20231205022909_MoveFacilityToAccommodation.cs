using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class MoveFacilityToAccommodation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Facility",
                table: "StudentAccommodations",
                newName: "Remark");

            migrationBuilder.AddColumn<string>(
                name: "Facility",
                table: "Accommodations",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Facility",
                table: "Accommodations");

            migrationBuilder.RenameColumn(
                name: "Remark",
                table: "StudentAccommodations",
                newName: "Facility");
        }
    }
}
