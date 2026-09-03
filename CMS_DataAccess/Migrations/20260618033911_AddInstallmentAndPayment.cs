using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class AddInstallmentAndPayment : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "InstallmentMonths",
                table: "StudentSemesterFees",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InstallmentOption",
                table: "StudentSemesterFees",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "InvoiceAmount",
                table: "StudentSemesterFees",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<bool>(
                name: "IsDueAlready",
                table: "StudentSemesterFees",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "OutstandingBalance",
                table: "StudentSemesterFees",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "PaymentTypeId",
                table: "StudentSemesterFees",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SemesterEndDate",
                table: "StudentSemesterFees",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "StudentSemesterFeeInstallments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentSemesterFeeId = table.Column<int>(type: "int", nullable: false),
                    MonthNumber = table.Column<int>(type: "int", nullable: false),
                    InstallmentAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OutstandingBalance = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PaidDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PaymentStatus = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentSemesterFeeInstallments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentSemesterFeeInstallments_StudentSemesterFees_StudentSemesterFeeId",
                        column: x => x.StudentSemesterFeeId,
                        principalTable: "StudentSemesterFees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StudentSemesterFees_PaymentTypeId",
                table: "StudentSemesterFees",
                column: "PaymentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentSemesterFeeInstallments_StudentSemesterFeeId",
                table: "StudentSemesterFeeInstallments",
                column: "StudentSemesterFeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentSemesterFees_PaymentTypes_PaymentTypeId",
                table: "StudentSemesterFees",
                column: "PaymentTypeId",
                principalTable: "PaymentTypes",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentSemesterFees_PaymentTypes_PaymentTypeId",
                table: "StudentSemesterFees");

            migrationBuilder.DropTable(
                name: "StudentSemesterFeeInstallments");

            migrationBuilder.DropIndex(
                name: "IX_StudentSemesterFees_PaymentTypeId",
                table: "StudentSemesterFees");

            migrationBuilder.DropColumn(
                name: "InstallmentMonths",
                table: "StudentSemesterFees");

            migrationBuilder.DropColumn(
                name: "InstallmentOption",
                table: "StudentSemesterFees");

            migrationBuilder.DropColumn(
                name: "InvoiceAmount",
                table: "StudentSemesterFees");

            migrationBuilder.DropColumn(
                name: "IsDueAlready",
                table: "StudentSemesterFees");

            migrationBuilder.DropColumn(
                name: "OutstandingBalance",
                table: "StudentSemesterFees");

            migrationBuilder.DropColumn(
                name: "PaymentTypeId",
                table: "StudentSemesterFees");

            migrationBuilder.DropColumn(
                name: "SemesterEndDate",
                table: "StudentSemesterFees");
        }
    }
}
