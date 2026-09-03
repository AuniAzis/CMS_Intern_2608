using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class udpateVehicleAgain : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "VehicleDetailId",
                table: "VehicleBookings",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "VehicleDetailId",
                table: "VehicleBookings");
        }
    }
}
