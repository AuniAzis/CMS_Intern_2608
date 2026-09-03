using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class AddedTktUpdateRefNum : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TktUpdateRefNum",
                table: "TktTicketUpdates",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TktUpdateFileStorages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TKtUpdateFileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TktUpdateId = table.Column<int>(type: "int", nullable: true),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TktUpdateFileStorages", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TktTicketUpdates_CreatedByUserId",
                table: "TktTicketUpdates",
                column: "CreatedByUserId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TktUpdateFileStorages");

            migrationBuilder.DropIndex(
                name: "IX_TktTicketUpdates_CreatedByUserId",
                table: "TktTicketUpdates");

            migrationBuilder.DropColumn(
                name: "TktUpdateRefNum",
                table: "TktTicketUpdates");
        }
    }
}
