using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class AddDocumentTemplateIdToProgrammeCondition : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DocumentTemplateId",
                table: "ProgrammeConditions",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProgrammeConditions_DocumentTemplateId",
                table: "ProgrammeConditions",
                column: "DocumentTemplateId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProgrammeConditions_DocumentTemplates_DocumentTemplateId",
                table: "ProgrammeConditions",
                column: "DocumentTemplateId",
                principalTable: "DocumentTemplates",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProgrammeConditions_DocumentTemplates_DocumentTemplateId",
                table: "ProgrammeConditions");

            migrationBuilder.DropIndex(
                name: "IX_ProgrammeConditions_DocumentTemplateId",
                table: "ProgrammeConditions");

            migrationBuilder.DropColumn(
                name: "DocumentTemplateId",
                table: "ProgrammeConditions");
        }
    }
}
