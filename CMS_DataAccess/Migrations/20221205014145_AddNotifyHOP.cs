using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class AddNotifyHOP : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "NotifyHOP",
                table: "CreditTransfers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_CreditTransfers_CourseId",
                table: "CreditTransfers",
                column: "CourseId");

            migrationBuilder.AddForeignKey(
                name: "FK_CreditTransfers_Courses_CourseId",
                table: "CreditTransfers",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CreditTransfers_Courses_CourseId",
                table: "CreditTransfers");

            migrationBuilder.DropIndex(
                name: "IX_CreditTransfers_CourseId",
                table: "CreditTransfers");

            migrationBuilder.DropColumn(
                name: "NotifyHOP",
                table: "CreditTransfers");
        }
    }
}
