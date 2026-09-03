using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class addResit_EditFinalResultTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "FinalCW",
                table: "FinalResults",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "FinalFE",
                table: "FinalResults",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "MarkResit",
                table: "AssessmentResults",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ResultResit",
                table: "AssessmentResults",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FinalCW",
                table: "FinalResults");

            migrationBuilder.DropColumn(
                name: "FinalFE",
                table: "FinalResults");

            migrationBuilder.DropColumn(
                name: "MarkResit",
                table: "AssessmentResults");

            migrationBuilder.DropColumn(
                name: "ResultResit",
                table: "AssessmentResults");
        }
    }
}
