using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class Added_Indexes_For_CrmLeads_CrmEvent_CrmEventCategory_For_Views : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "CrmEventCategories",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_CrmLeads_CreatedDate",
                table: "CrmLeads",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_CrmEvents_Id",
                table: "CrmEvents",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_CrmEventCategories_Id",
                table: "CrmEventCategories",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_CrmEventCategories_Name",
                table: "CrmEventCategories",
                column: "Name");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CrmLeads_CreatedDate",
                table: "CrmLeads");

            migrationBuilder.DropIndex(
                name: "IX_CrmEvents_Id",
                table: "CrmEvents");

            migrationBuilder.DropIndex(
                name: "IX_CrmEventCategories_Id",
                table: "CrmEventCategories");

            migrationBuilder.DropIndex(
                name: "IX_CrmEventCategories_Name",
                table: "CrmEventCategories");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "CrmEventCategories",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
