using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class AddDocumentTemplateIdToProgramme : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DocumentTemplateId",
                table: "Programmes",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Programmes_DocumentTemplateId",
                table: "Programmes",
                column: "DocumentTemplateId");

            migrationBuilder.AddForeignKey(
                name: "FK_Programmes_DocumentTemplates_DocumentTemplateId",
                table: "Programmes",
                column: "DocumentTemplateId",
                principalTable: "DocumentTemplates",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Programmes_DocumentTemplates_DocumentTemplateId",
                table: "Programmes");

            migrationBuilder.DropIndex(
                name: "IX_Programmes_DocumentTemplateId",
                table: "Programmes");

            migrationBuilder.DropColumn(
                name: "DocumentTemplateId",
                table: "Programmes");
        }
    }
}
