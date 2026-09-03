using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class added_Index_FileStorage_and_tickets : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_TktUpdateFileStorages_TktUpdateId",
                table: "TktUpdateFileStorages",
                column: "TktUpdateId");

            migrationBuilder.CreateIndex(
                name: "IX_TktFileStorages_TicketId",
                table: "TktFileStorages",
                column: "TicketId");

            migrationBuilder.CreateIndex(
                name: "IX_FileStorages_StudentId",
                table: "FileStorages",
                column: "StudentId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TktUpdateFileStorages_TktUpdateId",
                table: "TktUpdateFileStorages");

            migrationBuilder.DropIndex(
                name: "IX_TktFileStorages_TicketId",
                table: "TktFileStorages");

            migrationBuilder.DropIndex(
                name: "IX_FileStorages_StudentId",
                table: "FileStorages");
        }
    }
}
