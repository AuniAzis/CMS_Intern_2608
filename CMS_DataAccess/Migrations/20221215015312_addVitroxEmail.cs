using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class addVitroxEmail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Email",
                table: "Students",
                newName: "VitroxEmail");

            migrationBuilder.AddColumn<string>(
                name: "PersonalEmail",
                table: "Students",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PersonalEmail",
                table: "Students");

            migrationBuilder.RenameColumn(
                name: "VitroxEmail",
                table: "Students",
                newName: "Email");
        }
    }
}
