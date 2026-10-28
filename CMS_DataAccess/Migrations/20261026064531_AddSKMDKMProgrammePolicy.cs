using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class AddSKMDKMProgrammePolicy : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "LeaveQuota",
                table: "SKMDKMProgrammes",
                type: "float",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "SKMDKMProgrammeLetterThresholds",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SKMDKMProgrammeId = table.Column<int>(type: "int", nullable: false),
                    LetterType = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Days = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SKMDKMProgrammeLetterThresholds", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SKMDKMProgrammeLetterThresholds_SKMDKMProgrammes_SKMDKMProgrammeId",
                        column: x => x.SKMDKMProgrammeId,
                        principalTable: "SKMDKMProgrammes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_SKMDKMProgrammeLetterThresholds_SKMDKMProgrammeId_LetterType",
                table: "SKMDKMProgrammeLetterThresholds",
                columns: new[] { "SKMDKMProgrammeId", "LetterType" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SKMDKMProgrammeLetterThresholds");

            migrationBuilder.DropColumn(
                name: "LeaveQuota",
                table: "SKMDKMProgrammes");
        }
    }
}
