using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class Add_BorrowerTypeInLib : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<Guid>(
                name: "UserId",
                table: "LibBorrows",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<string>(
                name: "BorrowerEmail",
                table: "LibBorrows",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BorrowerEmpId",
                table: "LibBorrows",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BorrowerName",
                table: "LibBorrows",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BorrowerType",
                table: "LibBorrows",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BorrowerEmail",
                table: "LibBorrows");

            migrationBuilder.DropColumn(
                name: "BorrowerEmpId",
                table: "LibBorrows");

            migrationBuilder.DropColumn(
                name: "BorrowerName",
                table: "LibBorrows");

            migrationBuilder.DropColumn(
                name: "BorrowerType",
                table: "LibBorrows");

            migrationBuilder.AlterColumn<Guid>(
                name: "UserId",
                table: "LibBorrows",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);
        }
    }
}
