using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class changed_announcement_column : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IsSystemAnnouncement",
                table: "Announcements",
                newName: "IsPublicAnnouncement");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IsPublicAnnouncement",
                table: "Announcements",
                newName: "IsSystemAnnouncement");
        }
    }
}
