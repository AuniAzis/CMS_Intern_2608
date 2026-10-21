using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class AddSKMDKMProgrammes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DKMStudentCustomFieldValues_DKMClassCustomFields_DKMClassCustomFieldId",
                table: "DKMStudentCustomFieldValues");

            migrationBuilder.DropForeignKey(
                name: "FK_SKMStudentCustomFieldValues_SKMClassCustomFields_SKMClassCustomFieldId",
                table: "SKMStudentCustomFieldValues");

            migrationBuilder.DropTable(
                name: "DKMClassCustomFields");

            migrationBuilder.DropTable(
                name: "SKMClassCustomFields");

            migrationBuilder.RenameColumn(
                name: "SKMClassCustomFieldId",
                table: "SKMStudentCustomFieldValues",
                newName: "SKMDKMProgrammeCustomFieldId");

            migrationBuilder.RenameIndex(
                name: "IX_SKMStudentCustomFieldValues_SKMStudentId_SKMClassCustomFieldId",
                table: "SKMStudentCustomFieldValues",
                newName: "IX_SKMStudentCustomFieldValues_SKMStudentId_SKMDKMProgrammeCustomFieldId");

            migrationBuilder.RenameIndex(
                name: "IX_SKMStudentCustomFieldValues_SKMClassCustomFieldId",
                table: "SKMStudentCustomFieldValues",
                newName: "IX_SKMStudentCustomFieldValues_SKMDKMProgrammeCustomFieldId");

            migrationBuilder.RenameColumn(
                name: "DKMClassCustomFieldId",
                table: "DKMStudentCustomFieldValues",
                newName: "SKMDKMProgrammeCustomFieldId");

            migrationBuilder.RenameIndex(
                name: "IX_DKMStudentCustomFieldValues_DKMStudentId_DKMClassCustomFieldId",
                table: "DKMStudentCustomFieldValues",
                newName: "IX_DKMStudentCustomFieldValues_DKMStudentId_SKMDKMProgrammeCustomFieldId");

            migrationBuilder.RenameIndex(
                name: "IX_DKMStudentCustomFieldValues_DKMClassCustomFieldId",
                table: "DKMStudentCustomFieldValues",
                newName: "IX_DKMStudentCustomFieldValues_SKMDKMProgrammeCustomFieldId");

            migrationBuilder.CreateTable(
                name: "SKMDKMProgrammes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Module = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Remark = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StudyDuration = table.Column<decimal>(type: "decimal(4,1)", precision: 4, scale: 1, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SKMDKMProgrammes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SKMDKMProgrammeCustomFields",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SKMDKMProgrammeId = table.Column<int>(type: "int", nullable: false),
                    FieldName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FieldType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SKMDKMProgrammeCustomFields", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SKMDKMProgrammeCustomFields_SKMDKMProgrammes_SKMDKMProgrammeId",
                        column: x => x.SKMDKMProgrammeId,
                        principalTable: "SKMDKMProgrammes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_SKMDKMProgrammeCustomFields_SKMDKMProgrammeId",
                table: "SKMDKMProgrammeCustomFields",
                column: "SKMDKMProgrammeId");

            migrationBuilder.CreateIndex(
                name: "IX_SKMDKMProgrammes_Name",
                table: "SKMDKMProgrammes",
                column: "Name",
                unique: true);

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
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DKMStudentCustomFieldValues_SKMDKMProgrammeCustomFields_SKMDKMProgrammeCustomFieldId",
                table: "DKMStudentCustomFieldValues");

            migrationBuilder.DropForeignKey(
                name: "FK_SKMStudentCustomFieldValues_SKMDKMProgrammeCustomFields_SKMDKMProgrammeCustomFieldId",
                table: "SKMStudentCustomFieldValues");

            migrationBuilder.DropTable(
                name: "SKMDKMProgrammeCustomFields");

            migrationBuilder.DropTable(
                name: "SKMDKMProgrammes");

            migrationBuilder.RenameColumn(
                name: "SKMDKMProgrammeCustomFieldId",
                table: "SKMStudentCustomFieldValues",
                newName: "SKMClassCustomFieldId");

            migrationBuilder.RenameIndex(
                name: "IX_SKMStudentCustomFieldValues_SKMStudentId_SKMDKMProgrammeCustomFieldId",
                table: "SKMStudentCustomFieldValues",
                newName: "IX_SKMStudentCustomFieldValues_SKMStudentId_SKMClassCustomFieldId");

            migrationBuilder.RenameIndex(
                name: "IX_SKMStudentCustomFieldValues_SKMDKMProgrammeCustomFieldId",
                table: "SKMStudentCustomFieldValues",
                newName: "IX_SKMStudentCustomFieldValues_SKMClassCustomFieldId");

            migrationBuilder.RenameColumn(
                name: "SKMDKMProgrammeCustomFieldId",
                table: "DKMStudentCustomFieldValues",
                newName: "DKMClassCustomFieldId");

            migrationBuilder.RenameIndex(
                name: "IX_DKMStudentCustomFieldValues_SKMDKMProgrammeCustomFieldId",
                table: "DKMStudentCustomFieldValues",
                newName: "IX_DKMStudentCustomFieldValues_DKMClassCustomFieldId");

            migrationBuilder.RenameIndex(
                name: "IX_DKMStudentCustomFieldValues_DKMStudentId_SKMDKMProgrammeCustomFieldId",
                table: "DKMStudentCustomFieldValues",
                newName: "IX_DKMStudentCustomFieldValues_DKMStudentId_DKMClassCustomFieldId");

            migrationBuilder.CreateTable(
                name: "DKMClassCustomFields",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DKMClassId = table.Column<int>(type: "int", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    FieldName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FieldType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    UpdatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DKMClassCustomFields", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DKMClassCustomFields_DKMClasses_DKMClassId",
                        column: x => x.DKMClassId,
                        principalTable: "DKMClasses",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SKMClassCustomFields",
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
                    SKMClassId = table.Column<int>(type: "int", nullable: false),
                    UpdatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SKMClassCustomFields", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SKMClassCustomFields_SKMClasses_SKMClassId",
                        column: x => x.SKMClassId,
                        principalTable: "SKMClasses",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_DKMClassCustomFields_DKMClassId",
                table: "DKMClassCustomFields",
                column: "DKMClassId");

            migrationBuilder.CreateIndex(
                name: "IX_SKMClassCustomFields_SKMClassId",
                table: "SKMClassCustomFields",
                column: "SKMClassId");

            migrationBuilder.AddForeignKey(
                name: "FK_DKMStudentCustomFieldValues_DKMClassCustomFields_DKMClassCustomFieldId",
                table: "DKMStudentCustomFieldValues",
                column: "DKMClassCustomFieldId",
                principalTable: "DKMClassCustomFields",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SKMStudentCustomFieldValues_SKMClassCustomFields_SKMClassCustomFieldId",
                table: "SKMStudentCustomFieldValues",
                column: "SKMClassCustomFieldId",
                principalTable: "SKMClassCustomFields",
                principalColumn: "Id");
        }
    }
}
