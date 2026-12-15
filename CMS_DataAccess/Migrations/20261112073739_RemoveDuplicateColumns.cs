using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class RemoveDuplicateColumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DKMStudentCustomFieldValues_SKMDKMProgrammeCustomFields_SKMDKMProgrammeCustomFieldId",
                table: "DKMStudentCustomFieldValues");

            migrationBuilder.DropForeignKey(
                name: "FK_SKMStudentCustomFieldValues_SKMDKMProgrammeCustomFields_SKMDKMProgrammeCustomFieldId",
                table: "SKMStudentCustomFieldValues");

            migrationBuilder.DropForeignKey(
                name: "FK_TVETEnrollments_DKMClasses_DKMClassId",
                table: "TVETEnrollments");

            migrationBuilder.DropForeignKey(
                name: "FK_TVETEnrollments_SKMClasses_SKMClassId",
                table: "TVETEnrollments");

            migrationBuilder.DropTable(
                name: "AppUsers");

            migrationBuilder.DropTable(
                name: "SKMDKMProgrammeCustomFields");

            migrationBuilder.DropIndex(
                name: "IX_TVETEnrollments_DKMClassId",
                table: "TVETEnrollments");

            migrationBuilder.DropIndex(
                name: "IX_TVETEnrollments_SKMClassId",
                table: "TVETEnrollments");

            migrationBuilder.DropColumn(
                name: "DKMClassId",
                table: "TVETEnrollments");

            migrationBuilder.DropColumn(
                name: "SKMClassId",
                table: "TVETEnrollments");

            migrationBuilder.DropColumn(
                name: "Programme",
                table: "SKMClasses");

            migrationBuilder.DropColumn(
                name: "Programme",
                table: "DKMClasses");

            migrationBuilder.DropColumn(
                name: "CurrentCapacity",
                table: "Accommodations");

            migrationBuilder.RenameColumn(
                name: "SKMDKMProgrammeCustomFieldId",
                table: "SKMStudentCustomFieldValues",
                newName: "ProgrammeCustomFieldId");

            migrationBuilder.RenameIndex(
                name: "IX_SKMStudentCustomFieldValues_SKMStudentId_SKMDKMProgrammeCustomFieldId",
                table: "SKMStudentCustomFieldValues",
                newName: "IX_SKMStudentCustomFieldValues_SKMStudentId_ProgrammeCustomFieldId");

            migrationBuilder.RenameIndex(
                name: "IX_SKMStudentCustomFieldValues_SKMDKMProgrammeCustomFieldId",
                table: "SKMStudentCustomFieldValues",
                newName: "IX_SKMStudentCustomFieldValues_ProgrammeCustomFieldId");

            migrationBuilder.RenameColumn(
                name: "SKMDKMProgrammeCustomFieldId",
                table: "DKMStudentCustomFieldValues",
                newName: "ProgrammeCustomFieldId");

            migrationBuilder.RenameIndex(
                name: "IX_DKMStudentCustomFieldValues_SKMDKMProgrammeCustomFieldId",
                table: "DKMStudentCustomFieldValues",
                newName: "IX_DKMStudentCustomFieldValues_ProgrammeCustomFieldId");

            migrationBuilder.RenameIndex(
                name: "IX_DKMStudentCustomFieldValues_DKMStudentId_SKMDKMProgrammeCustomFieldId",
                table: "DKMStudentCustomFieldValues",
                newName: "IX_DKMStudentCustomFieldValues_DKMStudentId_ProgrammeCustomFieldId");

            migrationBuilder.AlterColumn<int>(
                name: "ProgrammeId",
                table: "SKMClasses",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ProgrammeId",
                table: "DKMClasses",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_DKMStudentCustomFieldValues_ProgrammeCustomFields_ProgrammeCustomFieldId",
                table: "DKMStudentCustomFieldValues",
                column: "ProgrammeCustomFieldId",
                principalTable: "ProgrammeCustomFields",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SKMStudentCustomFieldValues_ProgrammeCustomFields_ProgrammeCustomFieldId",
                table: "SKMStudentCustomFieldValues",
                column: "ProgrammeCustomFieldId",
                principalTable: "ProgrammeCustomFields",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DKMStudentCustomFieldValues_ProgrammeCustomFields_ProgrammeCustomFieldId",
                table: "DKMStudentCustomFieldValues");

            migrationBuilder.DropForeignKey(
                name: "FK_SKMStudentCustomFieldValues_ProgrammeCustomFields_ProgrammeCustomFieldId",
                table: "SKMStudentCustomFieldValues");

            migrationBuilder.RenameColumn(
                name: "ProgrammeCustomFieldId",
                table: "SKMStudentCustomFieldValues",
                newName: "SKMDKMProgrammeCustomFieldId");

            migrationBuilder.RenameIndex(
                name: "IX_SKMStudentCustomFieldValues_SKMStudentId_ProgrammeCustomFieldId",
                table: "SKMStudentCustomFieldValues",
                newName: "IX_SKMStudentCustomFieldValues_SKMStudentId_SKMDKMProgrammeCustomFieldId");

            migrationBuilder.RenameIndex(
                name: "IX_SKMStudentCustomFieldValues_ProgrammeCustomFieldId",
                table: "SKMStudentCustomFieldValues",
                newName: "IX_SKMStudentCustomFieldValues_SKMDKMProgrammeCustomFieldId");

            migrationBuilder.RenameColumn(
                name: "ProgrammeCustomFieldId",
                table: "DKMStudentCustomFieldValues",
                newName: "SKMDKMProgrammeCustomFieldId");

            migrationBuilder.RenameIndex(
                name: "IX_DKMStudentCustomFieldValues_ProgrammeCustomFieldId",
                table: "DKMStudentCustomFieldValues",
                newName: "IX_DKMStudentCustomFieldValues_SKMDKMProgrammeCustomFieldId");

            migrationBuilder.RenameIndex(
                name: "IX_DKMStudentCustomFieldValues_DKMStudentId_ProgrammeCustomFieldId",
                table: "DKMStudentCustomFieldValues",
                newName: "IX_DKMStudentCustomFieldValues_DKMStudentId_SKMDKMProgrammeCustomFieldId");

            migrationBuilder.AddColumn<int>(
                name: "DKMClassId",
                table: "TVETEnrollments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SKMClassId",
                table: "TVETEnrollments",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ProgrammeId",
                table: "SKMClasses",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "Programme",
                table: "SKMClasses",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<int>(
                name: "ProgrammeId",
                table: "DKMClasses",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "Programme",
                table: "DKMClasses",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "CurrentCapacity",
                table: "Accommodations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "AppUsers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AspNetUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    LastLogin = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NickName = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SKMDKMProgrammeCustomFields",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    FieldName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FieldType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    ProgrammeId = table.Column<int>(type: "int", nullable: false),
                    UpdatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SKMDKMProgrammeCustomFields", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SKMDKMProgrammeCustomFields_Programmes_ProgrammeId",
                        column: x => x.ProgrammeId,
                        principalTable: "Programmes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_TVETEnrollments_DKMClassId",
                table: "TVETEnrollments",
                column: "DKMClassId");

            migrationBuilder.CreateIndex(
                name: "IX_TVETEnrollments_SKMClassId",
                table: "TVETEnrollments",
                column: "SKMClassId");

            migrationBuilder.CreateIndex(
                name: "IX_AppUsers_AspNetUserId",
                table: "AppUsers",
                column: "AspNetUserId");

            migrationBuilder.CreateIndex(
                name: "IX_AppUsers_Email",
                table: "AppUsers",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_SKMDKMProgrammeCustomFields_ProgrammeId",
                table: "SKMDKMProgrammeCustomFields",
                column: "ProgrammeId");

            migrationBuilder.AddForeignKey(
                name: "FK_DKMStudentCustomFieldValues_SKMDKMProgrammeCustomFields_SKMDKMProgrammeCustomFieldId",
                table: "DKMStudentCustomFieldValues",
                column: "SKMDKMProgrammeCustomFieldId",
                principalTable: "SKMDKMProgrammeCustomFields",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SKMStudentCustomFieldValues_SKMDKMProgrammeCustomFields_SKMDKMProgrammeCustomFieldId",
                table: "SKMStudentCustomFieldValues",
                column: "SKMDKMProgrammeCustomFieldId",
                principalTable: "SKMDKMProgrammeCustomFields",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TVETEnrollments_DKMClasses_DKMClassId",
                table: "TVETEnrollments",
                column: "DKMClassId",
                principalTable: "DKMClasses",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TVETEnrollments_SKMClasses_SKMClassId",
                table: "TVETEnrollments",
                column: "SKMClassId",
                principalTable: "SKMClasses",
                principalColumn: "Id");
        }
    }
}
