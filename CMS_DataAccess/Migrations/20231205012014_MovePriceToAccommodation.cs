using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class MovePriceToAccommodation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Price",
                table: "StudentAccommodations");

            migrationBuilder.AddColumn<double>(
                name: "Price",
                table: "Accommodations",
                type: "float",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Price",
                table: "Accommodations");

            migrationBuilder.AddColumn<double>(
                name: "Price",
                table: "StudentAccommodations",
                type: "float",
                nullable: true);
        }
    }
}
