using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class modifiedFinDocsList : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AssignedStudentId",
                table: "FinDocsLists");

            migrationBuilder.RenameColumn(
                name: "DueDate",
                table: "FinDocsLists",
                newName: "DocumentDueDate");

            migrationBuilder.AddColumn<DateTime>(
                name: "DocumentDate",
                table: "FinDocsLists",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EnrollmentId",
                table: "FinDocsLists",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "IntakeId",
                table: "FinDocsLists",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<float>(
                name: "InvoiceAmount",
                table: "FinDocsLists",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProgrammeId",
                table: "FinDocsLists",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_FinDocsLists_EnrollmentId",
                table: "FinDocsLists",
                column: "EnrollmentId");

            migrationBuilder.CreateIndex(
                name: "IX_FinDocsLists_IntakeId",
                table: "FinDocsLists",
                column: "IntakeId");

            migrationBuilder.CreateIndex(
                name: "IX_FinDocsLists_ProgrammeId",
                table: "FinDocsLists",
                column: "ProgrammeId");

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_StudentId",
                table: "Enrollments",
                column: "StudentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Enrollments_Students_StudentId",
                table: "Enrollments",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_FinDocsLists_Enrollments_EnrollmentId",
                table: "FinDocsLists",
                column: "EnrollmentId",
                principalTable: "Enrollments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FinDocsLists_Intakes_IntakeId",
                table: "FinDocsLists",
                column: "IntakeId",
                principalTable: "Intakes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_FinDocsLists_Programmes_ProgrammeId",
                table: "FinDocsLists",
                column: "ProgrammeId",
                principalTable: "Programmes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Enrollments_Students_StudentId",
                table: "Enrollments");

            migrationBuilder.DropForeignKey(
                name: "FK_FinDocsLists_Enrollments_EnrollmentId",
                table: "FinDocsLists");

            migrationBuilder.DropForeignKey(
                name: "FK_FinDocsLists_Intakes_IntakeId",
                table: "FinDocsLists");

            migrationBuilder.DropForeignKey(
                name: "FK_FinDocsLists_Programmes_ProgrammeId",
                table: "FinDocsLists");

            migrationBuilder.DropIndex(
                name: "IX_FinDocsLists_EnrollmentId",
                table: "FinDocsLists");

            migrationBuilder.DropIndex(
                name: "IX_FinDocsLists_IntakeId",
                table: "FinDocsLists");

            migrationBuilder.DropIndex(
                name: "IX_FinDocsLists_ProgrammeId",
                table: "FinDocsLists");

            migrationBuilder.DropIndex(
                name: "IX_Enrollments_StudentId",
                table: "Enrollments");

            migrationBuilder.DropColumn(
                name: "DocumentDate",
                table: "FinDocsLists");

            migrationBuilder.DropColumn(
                name: "EnrollmentId",
                table: "FinDocsLists");

            migrationBuilder.DropColumn(
                name: "IntakeId",
                table: "FinDocsLists");

            migrationBuilder.DropColumn(
                name: "InvoiceAmount",
                table: "FinDocsLists");

            migrationBuilder.DropColumn(
                name: "ProgrammeId",
                table: "FinDocsLists");

            migrationBuilder.RenameColumn(
                name: "DocumentDueDate",
                table: "FinDocsLists",
                newName: "DueDate");

            migrationBuilder.AddColumn<Guid>(
                name: "AssignedStudentId",
                table: "FinDocsLists",
                type: "uniqueidentifier",
                nullable: true);
        }
    }
}
