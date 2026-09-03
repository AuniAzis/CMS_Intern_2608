using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class addcompanyid : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Batch",
                table: "SLDNStudents");

            migrationBuilder.DropColumn(
                name: "CompanyName",
                table: "SLDNStudents");

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "SLDNStudents",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "SLDNStudents");

            migrationBuilder.AddColumn<int>(
                name: "Batch",
                table: "SLDNStudents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CompanyName",
                table: "SLDNStudents",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
