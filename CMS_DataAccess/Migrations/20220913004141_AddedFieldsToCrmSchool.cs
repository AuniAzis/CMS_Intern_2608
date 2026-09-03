using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class AddedFieldsToCrmSchool : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AidedMode",
                table: "CrmSchools",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "City",
                table: "CrmSchools",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContactPersonName",
                table: "CrmSchools",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContactPersonPhone",
                table: "CrmSchools",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "District",
                table: "CrmSchools",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "CrmSchools",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Fax",
                table: "CrmSchools",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NoOfStudents",
                table: "CrmSchools",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NoOfTeachers",
                table: "CrmSchools",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Postcode",
                table: "CrmSchools",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Telephone",
                table: "CrmSchools",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "CrmSchools",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UrbanOrRural",
                table: "CrmSchools",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AidedMode",
                table: "CrmSchools");

            migrationBuilder.DropColumn(
                name: "City",
                table: "CrmSchools");

            migrationBuilder.DropColumn(
                name: "ContactPersonName",
                table: "CrmSchools");

            migrationBuilder.DropColumn(
                name: "ContactPersonPhone",
                table: "CrmSchools");

            migrationBuilder.DropColumn(
                name: "District",
                table: "CrmSchools");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "CrmSchools");

            migrationBuilder.DropColumn(
                name: "Fax",
                table: "CrmSchools");

            migrationBuilder.DropColumn(
                name: "NoOfStudents",
                table: "CrmSchools");

            migrationBuilder.DropColumn(
                name: "NoOfTeachers",
                table: "CrmSchools");

            migrationBuilder.DropColumn(
                name: "Postcode",
                table: "CrmSchools");

            migrationBuilder.DropColumn(
                name: "Telephone",
                table: "CrmSchools");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "CrmSchools");

            migrationBuilder.DropColumn(
                name: "UrbanOrRural",
                table: "CrmSchools");
        }
    }
}
