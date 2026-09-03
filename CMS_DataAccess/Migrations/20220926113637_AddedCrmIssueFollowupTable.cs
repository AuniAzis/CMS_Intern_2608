using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class AddedCrmIssueFollowupTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CrmIssueFollowups",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CrmIssueId = table.Column<int>(type: "int", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CrmIssueFollowups", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CrmIssueFollowups_CrmIssues_CrmIssueId",
                        column: x => x.CrmIssueId,
                        principalTable: "CrmIssues",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_CrmIssueFollowups_ByUserId",
                table: "CrmIssueFollowups",
                column: "ByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_CrmIssueFollowups_CrmIssueId",
                table: "CrmIssueFollowups",
                column: "CrmIssueId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CrmIssueFollowups");
        }
    }
}
