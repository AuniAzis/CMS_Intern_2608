using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class AddSKMDKMClassCustomFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DKMClassCustomFields",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DKMClassId = table.Column<int>(type: "int", nullable: false),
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
                    SKMClassId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_SKMClassCustomFields", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SKMClassCustomFields_SKMClasses_SKMClassId",
                        column: x => x.SKMClassId,
                        principalTable: "SKMClasses",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "DKMStudentCustomFieldValues",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DKMStudentId = table.Column<int>(type: "int", nullable: false),
                    DKMClassCustomFieldId = table.Column<int>(type: "int", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DKMStudentCustomFieldValues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DKMStudentCustomFieldValues_DKMClassCustomFields_DKMClassCustomFieldId",
                        column: x => x.DKMClassCustomFieldId,
                        principalTable: "DKMClassCustomFields",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DKMStudentCustomFieldValues_DKMStudents_DKMStudentId",
                        column: x => x.DKMStudentId,
                        principalTable: "DKMStudents",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SKMStudentCustomFieldValues",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SKMStudentId = table.Column<int>(type: "int", nullable: false),
                    SKMClassCustomFieldId = table.Column<int>(type: "int", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SKMStudentCustomFieldValues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SKMStudentCustomFieldValues_SKMClassCustomFields_SKMClassCustomFieldId",
                        column: x => x.SKMClassCustomFieldId,
                        principalTable: "SKMClassCustomFields",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SKMStudentCustomFieldValues_SKMStudents_SKMStudentId",
                        column: x => x.SKMStudentId,
                        principalTable: "SKMStudents",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_DKMClassCustomFields_DKMClassId",
                table: "DKMClassCustomFields",
                column: "DKMClassId");

            migrationBuilder.CreateIndex(
                name: "IX_DKMStudentCustomFieldValues_DKMClassCustomFieldId",
                table: "DKMStudentCustomFieldValues",
                column: "DKMClassCustomFieldId");

            migrationBuilder.CreateIndex(
                name: "IX_DKMStudentCustomFieldValues_DKMStudentId_DKMClassCustomFieldId",
                table: "DKMStudentCustomFieldValues",
                columns: new[] { "DKMStudentId", "DKMClassCustomFieldId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SKMClassCustomFields_SKMClassId",
                table: "SKMClassCustomFields",
                column: "SKMClassId");

            migrationBuilder.CreateIndex(
                name: "IX_SKMStudentCustomFieldValues_SKMClassCustomFieldId",
                table: "SKMStudentCustomFieldValues",
                column: "SKMClassCustomFieldId");

            migrationBuilder.CreateIndex(
                name: "IX_SKMStudentCustomFieldValues_SKMStudentId_SKMClassCustomFieldId",
                table: "SKMStudentCustomFieldValues",
                columns: new[] { "SKMStudentId", "SKMClassCustomFieldId" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DKMStudentCustomFieldValues");

            migrationBuilder.DropTable(
                name: "SKMStudentCustomFieldValues");

            migrationBuilder.DropTable(
                name: "DKMClassCustomFields");

            migrationBuilder.DropTable(
                name: "SKMClassCustomFields");
        }
    }
}
