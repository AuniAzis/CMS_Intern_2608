using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class EnforcedForeignKey : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "ProgrammeId",
                table: "Enrollments",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "IntakeId",
                table: "Enrollments",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_IntakeId",
                table: "Enrollments",
                column: "IntakeId");

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_ProgrammeId",
                table: "Enrollments",
                column: "ProgrammeId");

            migrationBuilder.CreateIndex(
                name: "IX_EnrollmentClasses_EnrollmentId",
                table: "EnrollmentClasses",
                column: "EnrollmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_EnrollmentClasses_Enrollments_EnrollmentId",
                table: "EnrollmentClasses",
                column: "EnrollmentId",
                principalTable: "Enrollments",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_Enrollments_Intakes_IntakeId",
                table: "Enrollments",
                column: "IntakeId",
                principalTable: "Intakes",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_Enrollments_Programmes_ProgrammeId",
                table: "Enrollments",
                column: "ProgrammeId",
                principalTable: "Programmes",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnrollmentClasses_Enrollments_EnrollmentId",
                table: "EnrollmentClasses");

            migrationBuilder.DropForeignKey(
                name: "FK_Enrollments_Intakes_IntakeId",
                table: "Enrollments");

            migrationBuilder.DropForeignKey(
                name: "FK_Enrollments_Programmes_ProgrammeId",
                table: "Enrollments");

            migrationBuilder.DropIndex(
                name: "IX_Enrollments_IntakeId",
                table: "Enrollments");

            migrationBuilder.DropIndex(
                name: "IX_Enrollments_ProgrammeId",
                table: "Enrollments");

            migrationBuilder.DropIndex(
                name: "IX_EnrollmentClasses_EnrollmentId",
                table: "EnrollmentClasses");

            migrationBuilder.AlterColumn<int>(
                name: "ProgrammeId",
                table: "Enrollments",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "IntakeId",
                table: "Enrollments",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");
        }
    }
}
