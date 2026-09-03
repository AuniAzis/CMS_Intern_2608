using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class AddProbationLettrDateStudentGurdian : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "StudentGuardians",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HouseholdIncome",
                table: "StudentGuardians",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ICPassport",
                table: "StudentGuardians",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Occupation",
                table: "StudentGuardians",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "StudentGuardians",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ProbationLetterSentDate",
                table: "ResultSlipDatas",
                type: "datetime2",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Address",
                table: "StudentGuardians");

            migrationBuilder.DropColumn(
                name: "HouseholdIncome",
                table: "StudentGuardians");

            migrationBuilder.DropColumn(
                name: "ICPassport",
                table: "StudentGuardians");

            migrationBuilder.DropColumn(
                name: "Occupation",
                table: "StudentGuardians");

            migrationBuilder.DropColumn(
                name: "Title",
                table: "StudentGuardians");

            migrationBuilder.DropColumn(
                name: "ProbationLetterSentDate",
                table: "ResultSlipDatas");
        }
    }
}
