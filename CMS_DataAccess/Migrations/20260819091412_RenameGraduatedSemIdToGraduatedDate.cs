using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class RenameGraduatedSemIdToGraduatedDate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Enrollments_GraduatedSemId",
                table: "Enrollments");

            migrationBuilder.DropColumn(
                name: "GraduatedSemId",
                table: "Enrollments");

            migrationBuilder.AddColumn<DateTime>(
                name: "GraduatedDate",
                table: "Enrollments",
                type: "datetime2",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GraduatedDate",
                table: "Enrollments");

            migrationBuilder.AddColumn<int>(
                name: "GraduatedSemId",
                table: "Enrollments",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_GraduatedSemId",
                table: "Enrollments",
                column: "GraduatedSemId");
        }
    }
}
