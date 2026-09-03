using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class AddPaymentRecord : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ReferenceNumber",
                table: "PaymentTransactions",
                newName: "SaleOrderNo");

            migrationBuilder.AddColumn<string>(
                name: "InvoiceNumber",
                table: "PaymentTransactions",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InvoiceNumber",
                table: "PaymentTransactions");

            migrationBuilder.RenameColumn(
                name: "SaleOrderNo",
                table: "PaymentTransactions",
                newName: "ReferenceNumber");
        }
    }
}
