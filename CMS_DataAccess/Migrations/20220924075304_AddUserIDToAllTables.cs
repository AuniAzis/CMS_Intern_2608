using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class AddUserIDToAllTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CreatedByUserId",
                table: "Students",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "Students",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedDate",
                table: "Students",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedByUserId",
                table: "Semesters",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedDate",
                table: "Semesters",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedByUserId",
                table: "Schools",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "Schools",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedDate",
                table: "Schools",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedByUserId",
                table: "Programmes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "Programmes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedDate",
                table: "Programmes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedByUserId",
                table: "LibItemTypes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedDate",
                table: "LibItemTypes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedByUserId",
                table: "LibItems",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "AssignedToUserId",
                table: "CrmSchools",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedByUserId",
                table: "CrmSchools",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "OwnedByUserId",
                table: "CrmSchools",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedByUserId",
                table: "CrmEvents",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "CrmEvents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedDate",
                table: "CrmEvents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedByUserId",
                table: "CrmEventCategories",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedDate",
                table: "CrmEventCategories",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedByUserId",
                table: "CrmActivities",
                type: "uniqueidentifier",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "UpdatedDate",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "Semesters");

            migrationBuilder.DropColumn(
                name: "UpdatedDate",
                table: "Semesters");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "Schools");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "Schools");

            migrationBuilder.DropColumn(
                name: "UpdatedDate",
                table: "Schools");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "Programmes");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "Programmes");

            migrationBuilder.DropColumn(
                name: "UpdatedDate",
                table: "Programmes");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "LibItemTypes");

            migrationBuilder.DropColumn(
                name: "UpdatedDate",
                table: "LibItemTypes");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "LibItems");

            migrationBuilder.DropColumn(
                name: "AssignedToUserId",
                table: "CrmSchools");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "CrmSchools");

            migrationBuilder.DropColumn(
                name: "OwnedByUserId",
                table: "CrmSchools");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "CrmEvents");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "CrmEvents");

            migrationBuilder.DropColumn(
                name: "UpdatedDate",
                table: "CrmEvents");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "CrmEventCategories");

            migrationBuilder.DropColumn(
                name: "UpdatedDate",
                table: "CrmEventCategories");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "CrmActivities");
        }
    }
}
