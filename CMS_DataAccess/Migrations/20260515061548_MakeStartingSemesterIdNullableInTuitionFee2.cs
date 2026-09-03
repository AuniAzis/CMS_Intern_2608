using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class MakeStartingSemesterIdNullableInTuitionFee2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TuitionFees_Semesters_StartingSemesterId",
                table: "TuitionFees");

            migrationBuilder.AlterColumn<int>(
                name: "StartingSemesterId",
                table: "TuitionFees",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_TuitionFees_Semesters_StartingSemesterId",
                table: "TuitionFees",
                column: "StartingSemesterId",
                principalTable: "Semesters",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TuitionFees_Semesters_StartingSemesterId",
                table: "TuitionFees");

            migrationBuilder.AlterColumn<int>(
                name: "StartingSemesterId",
                table: "TuitionFees",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_TuitionFees_Semesters_StartingSemesterId",
                table: "TuitionFees",
                column: "StartingSemesterId",
                principalTable: "Semesters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
