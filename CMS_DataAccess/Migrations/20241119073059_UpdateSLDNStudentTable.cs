using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class UpdateSLDNStudentTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UpdatedBy",
                table: "SLDNStudents",
                newName: "UpdatedById");

            migrationBuilder.RenameColumn(
                name: "CreatedBy",
                table: "SLDNStudents",
                newName: "CreatedById");

            migrationBuilder.RenameColumn(
                name: "UpdatedBy",
                table: "SLDNClasses",
                newName: "UpdatedById");

            migrationBuilder.RenameColumn(
                name: "CreatedBy",
                table: "SLDNClasses",
                newName: "CreatedById");

            migrationBuilder.AlterColumn<string>(
                name: "StudentBadge",
                table: "SLDNStudents",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "SLDNStudents",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "EmergencyEmail",
                table: "SLDNStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmergencyMobile",
                table: "SLDNStudents",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "EmergencyName",
                table: "SLDNStudents",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "EmergencyRelationship",
                table: "SLDNStudents",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NRIC",
                table: "SLDNStudents",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Address",
                table: "SLDNStudents");

            migrationBuilder.DropColumn(
                name: "EmergencyEmail",
                table: "SLDNStudents");

            migrationBuilder.DropColumn(
                name: "EmergencyMobile",
                table: "SLDNStudents");

            migrationBuilder.DropColumn(
                name: "EmergencyName",
                table: "SLDNStudents");

            migrationBuilder.DropColumn(
                name: "EmergencyRelationship",
                table: "SLDNStudents");

            migrationBuilder.DropColumn(
                name: "NRIC",
                table: "SLDNStudents");

            migrationBuilder.RenameColumn(
                name: "UpdatedById",
                table: "SLDNStudents",
                newName: "UpdatedBy");

            migrationBuilder.RenameColumn(
                name: "CreatedById",
                table: "SLDNStudents",
                newName: "CreatedBy");

            migrationBuilder.RenameColumn(
                name: "UpdatedById",
                table: "SLDNClasses",
                newName: "UpdatedBy");

            migrationBuilder.RenameColumn(
                name: "CreatedById",
                table: "SLDNClasses",
                newName: "CreatedBy");

            migrationBuilder.AlterColumn<int>(
                name: "StudentBadge",
                table: "SLDNStudents",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }
    }
}
