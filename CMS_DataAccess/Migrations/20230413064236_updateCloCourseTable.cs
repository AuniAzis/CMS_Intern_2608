using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class updateCloCourseTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Code",
                table: "CloCourses");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "CloCourses");

            migrationBuilder.AddColumn<int>(
                name: "CloTypeId",
                table: "CloCourses",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<double>(
                name: "Weightage",
                table: "CloCourses",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CloTypeId",
                table: "CloCourses");

            migrationBuilder.DropColumn(
                name: "Weightage",
                table: "CloCourses");

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "CloCourses",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "CloCourses",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
