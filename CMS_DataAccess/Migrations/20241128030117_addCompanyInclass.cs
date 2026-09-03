using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class addCompanyInclass : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SLDNCompanyId",
                table: "SLDNClasses",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SLDNCompanyId",
                table: "SLDNClasses");
        }
    }
}
