using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class modifiedTktTicket_AddDates : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "shortName",
                table: "TktCategories",
                newName: "ShortName");

            migrationBuilder.AddColumn<DateTime>(
                name: "CompletedDate",
                table: "TktTickets",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "WIPDate",
                table: "TktTickets",
                type: "datetime2",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CompletedDate",
                table: "TktTickets");

            migrationBuilder.DropColumn(
                name: "WIPDate",
                table: "TktTickets");

            migrationBuilder.RenameColumn(
                name: "ShortName",
                table: "TktCategories",
                newName: "shortName");
        }
    }
}
