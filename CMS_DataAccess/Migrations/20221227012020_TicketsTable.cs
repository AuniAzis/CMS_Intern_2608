using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class TicketsTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TktCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PersonInChargeEmail = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TktCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TktTicketUpdates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TktTicketId = table.Column<int>(type: "int", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TktTicketUpdates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TktTickets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    RaisedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AssignedToUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Priority = table.Column<int>(type: "int", nullable: true),
                    DateOfNextAction = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsClosed = table.Column<bool>(type: "bit", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    TktCategoryId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TktTickets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TktTickets_TktCategories_TktCategoryId",
                        column: x => x.TktCategoryId,
                        principalTable: "TktCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TktTickets_AssignedToUserId",
                table: "TktTickets",
                column: "AssignedToUserId");

            migrationBuilder.CreateIndex(
                name: "IX_TktTickets_RaisedByUserId",
                table: "TktTickets",
                column: "RaisedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_TktTickets_Status",
                table: "TktTickets",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_TktTickets_TktCategoryId",
                table: "TktTickets",
                column: "TktCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_TktTicketUpdates_ByUserId",
                table: "TktTicketUpdates",
                column: "ByUserId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TktTickets");

            migrationBuilder.DropTable(
                name: "TktTicketUpdates");

            migrationBuilder.DropTable(
                name: "TktCategories");
        }
    }
}
