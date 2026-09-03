using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class moved_VerifyFin_VerifyReg_to_EnrollmentTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DateVerifyFinance",
                table: "Enrollments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateVerifyRegsitra",
                table: "Enrollments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsVerifyFinance",
                table: "Enrollments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsVerifyRegistra",
                table: "Enrollments",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DateVerifyFinance",
                table: "Enrollments");

            migrationBuilder.DropColumn(
                name: "DateVerifyRegsitra",
                table: "Enrollments");

            migrationBuilder.DropColumn(
                name: "IsVerifyFinance",
                table: "Enrollments");

            migrationBuilder.DropColumn(
                name: "IsVerifyRegistra",
                table: "Enrollments");
        }
    }
}
