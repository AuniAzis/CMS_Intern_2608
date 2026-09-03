using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class AddNotifyHOPDate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "NotifyHOP",
                table: "CreditTransfers",
                newName: "IsVerifyHOP");

            migrationBuilder.AddColumn<DateTime>(
                name: "DateVerifyHOP",
                table: "CreditTransfers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsNotifyHOP",
                table: "CreditTransfers",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DateVerifyHOP",
                table: "CreditTransfers");

            migrationBuilder.DropColumn(
                name: "IsNotifyHOP",
                table: "CreditTransfers");

            migrationBuilder.RenameColumn(
                name: "IsVerifyHOP",
                table: "CreditTransfers",
                newName: "NotifyHOP");
        }
    }
}
