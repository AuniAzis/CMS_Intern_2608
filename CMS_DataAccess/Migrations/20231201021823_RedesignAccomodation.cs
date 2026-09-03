using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class RedesignAccomodation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RoomType",
                table: "StudentAccommodations");

            migrationBuilder.AddColumn<int>(
                name: "CurrentCapacity",
                table: "Accommodations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "RoomCapacity",
                table: "Accommodations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "RoomType",
                table: "Accommodations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CurrentCapacity",
                table: "Accommodations");

            migrationBuilder.DropColumn(
                name: "RoomCapacity",
                table: "Accommodations");

            migrationBuilder.DropColumn(
                name: "RoomType",
                table: "Accommodations");

            migrationBuilder.AddColumn<string>(
                name: "RoomType",
                table: "StudentAccommodations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
