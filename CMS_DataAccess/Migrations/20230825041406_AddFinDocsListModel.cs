using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class AddFinDocsListModel : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.CreateTable(
            //    name: "FinDocsCategories",
            //    columns: table => new
            //    {
            //        Id = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        DocTypeName = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
            //        CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
            //        UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_FinDocsCategories", x => x.Id);
            //    });

            migrationBuilder.CreateTable(
                name: "FinDocsLists",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BillRefNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AmountDue = table.Column<float>(type: "real", nullable: true),
                    PaymentStatus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailReminderToStudent = table.Column<bool>(type: "bit", nullable: true),
                    InstallmentMode = table.Column<bool>(type: "bit", nullable: true),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AssignedStudentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FinDocsCategoryId = table.Column<int>(type: "int", nullable: false),
                    SemesterId = table.Column<int>(type: "int", nullable: false),
                    StudentId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FinDocsLists", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FinDocsLists_FinDocsCategories_FinDocsCategoryId",
                        column: x => x.FinDocsCategoryId,
                        principalTable: "FinDocsCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FinDocsLists_Semesters_SemesterId",
                        column: x => x.SemesterId,
                        principalTable: "Semesters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FinDocsLists_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FinDocsLists_FinDocsCategoryId",
                table: "FinDocsLists",
                column: "FinDocsCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_FinDocsLists_SemesterId",
                table: "FinDocsLists",
                column: "SemesterId");

            migrationBuilder.CreateIndex(
                name: "IX_FinDocsLists_StudentId",
                table: "FinDocsLists",
                column: "StudentId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FinDocsLists");

            //migrationBuilder.DropTable(
            //    name: "FinDocsCategories");
        }
    }
}
