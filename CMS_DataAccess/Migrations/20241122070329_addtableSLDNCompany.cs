using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class addtableSLDNCompany : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UpdatedById",
                table: "SLDNStudents",
                newName: "UpdatedByUserId");

            migrationBuilder.RenameColumn(
                name: "CreatedById",
                table: "SLDNStudents",
                newName: "CreatedByUserId");

            migrationBuilder.RenameColumn(
                name: "UpdatedById",
                table: "SLDNClasses",
                newName: "UpdatedByUserId");

            migrationBuilder.RenameColumn(
                name: "CreatedById",
                table: "SLDNClasses",
                newName: "CreatedByUserId");

            migrationBuilder.CreateTable(
                name: "SLDNCompanies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Batch = table.Column<int>(type: "int", nullable: true),
                    Year = table.Column<int>(type: "int", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SLDNCompanies", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SLDNCompanies");

            migrationBuilder.RenameColumn(
                name: "UpdatedByUserId",
                table: "SLDNStudents",
                newName: "UpdatedById");

            migrationBuilder.RenameColumn(
                name: "CreatedByUserId",
                table: "SLDNStudents",
                newName: "CreatedById");

            migrationBuilder.RenameColumn(
                name: "UpdatedByUserId",
                table: "SLDNClasses",
                newName: "UpdatedById");

            migrationBuilder.RenameColumn(
                name: "CreatedByUserId",
                table: "SLDNClasses",
                newName: "CreatedById");
        }
    }
}
