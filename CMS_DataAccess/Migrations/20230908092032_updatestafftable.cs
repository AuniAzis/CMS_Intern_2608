using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class updatestafftable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Staffs_Staffs_ManagerId",
                table: "Staffs");

            migrationBuilder.DropIndex(
                name: "IX_Staffs_ManagerId",
                table: "Staffs");

            migrationBuilder.AlterColumn<string>(
                name: "ManagerId",
                table: "Staffs",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "ManagerId",
                table: "Staffs",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Staffs_ManagerId",
                table: "Staffs",
                column: "ManagerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Staffs_Staffs_ManagerId",
                table: "Staffs",
                column: "ManagerId",
                principalTable: "Staffs",
                principalColumn: "Id");
        }
    }
}
