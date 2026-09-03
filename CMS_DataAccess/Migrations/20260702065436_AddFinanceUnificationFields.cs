using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class AddFinanceUnificationFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // NOTE FOR REVIEWER: Payments/PaymentDetails are dropped and recreated as
            // PaymentTransactions/PaymentAllocations (renamed + reshaped) rather than altered in
            // place. Confirmed via repo-wide search these tables have zero repository/UI usage
            // anywhere in the codebase, so they should be empty in every environment - verify
            // that assumption against the target database before applying (e.g.
            // SELECT COUNT(*) FROM Payments; SELECT COUNT(*) FROM PaymentDetails;) since this
            // operation is irreversible if either table unexpectedly contains rows.
            migrationBuilder.DropTable(
                name: "PaymentDetails");

            migrationBuilder.DropTable(
                name: "Payments");

            migrationBuilder.AddColumn<bool>(
                name: "IsSystemGenerated",
                table: "StudentFinanceRecords",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalPayableAmount",
                table: "StudentFinanceRecords",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "PaymentTransactionId",
                table: "FinDocsLists",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StudentSemesterFeeId",
                table: "FinDocsLists",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PaymentTransactions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    PaymentTypeId = table.Column<int>(type: "int", nullable: true),
                    PaymentMethod = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ReferenceNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PaymentTransactions_PaymentTypes_PaymentTypeId",
                        column: x => x.PaymentTypeId,
                        principalTable: "PaymentTypes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PaymentTransactions_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PaymentAllocations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PaymentTransactionId = table.Column<int>(type: "int", nullable: false),
                    StudentSemesterFeeId = table.Column<int>(type: "int", nullable: true),
                    StudentSemesterFeeInstallmentId = table.Column<int>(type: "int", nullable: true),
                    ItemDescription = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentAllocations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PaymentAllocations_PaymentTransactions_PaymentTransactionId",
                        column: x => x.PaymentTransactionId,
                        principalTable: "PaymentTransactions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PaymentAllocations_StudentSemesterFeeInstallments_StudentSemesterFeeInstallmentId",
                        column: x => x.StudentSemesterFeeInstallmentId,
                        principalTable: "StudentSemesterFeeInstallments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PaymentAllocations_StudentSemesterFees_StudentSemesterFeeId",
                        column: x => x.StudentSemesterFeeId,
                        principalTable: "StudentSemesterFees",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_FinDocsLists_PaymentTransactionId",
                table: "FinDocsLists",
                column: "PaymentTransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_FinDocsLists_StudentSemesterFeeId",
                table: "FinDocsLists",
                column: "StudentSemesterFeeId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentAllocations_PaymentTransactionId",
                table: "PaymentAllocations",
                column: "PaymentTransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentAllocations_StudentSemesterFeeId",
                table: "PaymentAllocations",
                column: "StudentSemesterFeeId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentAllocations_StudentSemesterFeeInstallmentId",
                table: "PaymentAllocations",
                column: "StudentSemesterFeeInstallmentId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentTransactions_PaymentTypeId",
                table: "PaymentTransactions",
                column: "PaymentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentTransactions_StudentId",
                table: "PaymentTransactions",
                column: "StudentId");

            migrationBuilder.AddForeignKey(
                name: "FK_FinDocsLists_PaymentTransactions_PaymentTransactionId",
                table: "FinDocsLists",
                column: "PaymentTransactionId",
                principalTable: "PaymentTransactions",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FinDocsLists_StudentSemesterFees_StudentSemesterFeeId",
                table: "FinDocsLists",
                column: "StudentSemesterFeeId",
                principalTable: "StudentSemesterFees",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FinDocsLists_PaymentTransactions_PaymentTransactionId",
                table: "FinDocsLists");

            migrationBuilder.DropForeignKey(
                name: "FK_FinDocsLists_StudentSemesterFees_StudentSemesterFeeId",
                table: "FinDocsLists");

            migrationBuilder.DropTable(
                name: "PaymentAllocations");

            migrationBuilder.DropTable(
                name: "PaymentTransactions");

            migrationBuilder.DropIndex(
                name: "IX_FinDocsLists_PaymentTransactionId",
                table: "FinDocsLists");

            migrationBuilder.DropIndex(
                name: "IX_FinDocsLists_StudentSemesterFeeId",
                table: "FinDocsLists");

            migrationBuilder.DropColumn(
                name: "IsSystemGenerated",
                table: "StudentFinanceRecords");

            migrationBuilder.DropColumn(
                name: "TotalPayableAmount",
                table: "StudentFinanceRecords");

            migrationBuilder.DropColumn(
                name: "PaymentTransactionId",
                table: "FinDocsLists");

            migrationBuilder.DropColumn(
                name: "StudentSemesterFeeId",
                table: "FinDocsLists");

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PaymentTypeId = table.Column<int>(type: "int", nullable: true),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PaymentMethod = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ReferenceNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Payments_PaymentTypes_PaymentTypeId",
                        column: x => x.PaymentTypeId,
                        principalTable: "PaymentTypes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Payments_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PaymentDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PaymentId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ItemDescription = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PaymentDetails_Payments_PaymentId",
                        column: x => x.PaymentId,
                        principalTable: "Payments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PaymentDetails_PaymentId",
                table: "PaymentDetails",
                column: "PaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_PaymentTypeId",
                table: "Payments",
                column: "PaymentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_StudentId",
                table: "Payments",
                column: "StudentId");
        }
    }
}
