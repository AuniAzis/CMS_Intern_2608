using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class AddLinkedStudentToStudentSibling : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LinkedStudentId",
                table: "StudentSiblings",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudentSiblings_LinkedStudentId",
                table: "StudentSiblings",
                column: "LinkedStudentId");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentSiblings_Students_LinkedStudentId",
                table: "StudentSiblings",
                column: "LinkedStudentId",
                principalTable: "Students",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentSiblings_Students_LinkedStudentId",
                table: "StudentSiblings");

            migrationBuilder.DropIndex(
                name: "IX_StudentSiblings_LinkedStudentId",
                table: "StudentSiblings");

            migrationBuilder.DropColumn(
                name: "LinkedStudentId",
                table: "StudentSiblings");
        }
    }
}
