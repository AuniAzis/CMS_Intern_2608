using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class AddProspectSelfRegistrationFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DateVerifyEA",
                table: "Enrollments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsSelfRegistered",
                table: "Enrollments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsVerifyEA",
                table: "Enrollments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "PicEAUserId",
                table: "Enrollments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RegistrationCode",
                table: "Enrollments",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DateVerifyEA",
                table: "Enrollments");

            migrationBuilder.DropColumn(
                name: "IsSelfRegistered",
                table: "Enrollments");

            migrationBuilder.DropColumn(
                name: "IsVerifyEA",
                table: "Enrollments");

            migrationBuilder.DropColumn(
                name: "PicEAUserId",
                table: "Enrollments");

            migrationBuilder.DropColumn(
                name: "RegistrationCode",
                table: "Enrollments");
        }
    }
}
