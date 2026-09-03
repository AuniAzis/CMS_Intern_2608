using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class AddIntakeToTuitionFeeBreakdown : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IntakeId",
                table: "TuitionFeeBreakdowns",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_TuitionFeeBreakdowns_IntakeId",
                table: "TuitionFeeBreakdowns",
                column: "IntakeId");

            migrationBuilder.AddForeignKey(
                name: "FK_TuitionFeeBreakdowns_Intakes_IntakeId",
                table: "TuitionFeeBreakdowns",
                column: "IntakeId",
                principalTable: "Intakes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TuitionFeeBreakdowns_Intakes_IntakeId",
                table: "TuitionFeeBreakdowns");

            migrationBuilder.DropIndex(
                name: "IX_TuitionFeeBreakdowns_IntakeId",
                table: "TuitionFeeBreakdowns");

            migrationBuilder.DropColumn(
                name: "IntakeId",
                table: "TuitionFeeBreakdowns");
        }
    }
}
