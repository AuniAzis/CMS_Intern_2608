using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class AddGpaFieldsToScholarshipType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsGpaBased",
                table: "ScholarshipTypes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "MinimumGpa",
                table: "ScholarshipTypes",
                type: "decimal(4,2)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsGpaBased",
                table: "ScholarshipTypes");

            migrationBuilder.DropColumn(
                name: "MinimumGpa",
                table: "ScholarshipTypes");
        }
    }
}
