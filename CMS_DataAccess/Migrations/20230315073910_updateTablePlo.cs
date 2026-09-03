using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class updateTablePlo : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_PLOTypes",
                table: "PLOTypes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PLOCourses",
                table: "PLOCourses");

            migrationBuilder.RenameTable(
                name: "PLOTypes",
                newName: "PloTypes");

            migrationBuilder.RenameTable(
                name: "PLOCourses",
                newName: "PloCourses");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PloTypes",
                table: "PloTypes",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PloCourses",
                table: "PloCourses",
                column: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_PloTypes",
                table: "PloTypes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PloCourses",
                table: "PloCourses");

            migrationBuilder.RenameTable(
                name: "PloTypes",
                newName: "PLOTypes");

            migrationBuilder.RenameTable(
                name: "PloCourses",
                newName: "PLOCourses");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PLOTypes",
                table: "PLOTypes",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PLOCourses",
                table: "PLOCourses",
                column: "Id");
        }
    }
}
