using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class TktCategory_added_newcolumns_managerId_roleId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PersonInChargeEmail",
                table: "TktCategories",
                newName: "AspNetUserId_PIC");

            migrationBuilder.AddColumn<Guid>(
                name: "AspNetRoleId",
                table: "TktCategories",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "AspNetUserId_Manager",
                table: "TktCategories",
                type: "uniqueidentifier",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AspNetRoleId",
                table: "TktCategories");

            migrationBuilder.DropColumn(
                name: "AspNetUserId_Manager",
                table: "TktCategories");

            migrationBuilder.RenameColumn(
                name: "AspNetUserId_PIC",
                table: "TktCategories",
                newName: "PersonInChargeEmail");
        }
    }
}
