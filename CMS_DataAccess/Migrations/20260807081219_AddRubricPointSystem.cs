using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class AddRubricPointSystem : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "ClubId",
                table: "ELEClubPointTransactions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "ClubEventId",
                table: "ELEClubPointTransactions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "RubricCellId",
                table: "ELEClubPointTransactions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Source",
                table: "ELEClubPointTransactions",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "Hours",
                table: "ELEClubEvents",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LearningOutcomeCount",
                table: "ELEClubEvents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RubricGroupId",
                table: "ELEClubEvents",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ELERubricCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ELERubricCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ELERubricGroups",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    ValueMode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ELERubricGroups", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ELERubricGroups_ELERubricCategories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "ELERubricCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ELERubricAxes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GroupId = table.Column<int>(type: "int", nullable: false),
                    AxisRole = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    MatchMode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ELERubricAxes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ELERubricAxes_ELERubricGroups_GroupId",
                        column: x => x.GroupId,
                        principalTable: "ELERubricGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ELERubricAxisValues",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AxisId = table.Column<int>(type: "int", nullable: false),
                    Label = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    MinValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MaxValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ELERubricAxisValues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ELERubricAxisValues_ELERubricAxes_AxisId",
                        column: x => x.AxisId,
                        principalTable: "ELERubricAxes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ELERubricCells",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GroupId = table.Column<int>(type: "int", nullable: false),
                    RowAxisValueId = table.Column<int>(type: "int", nullable: false),
                    ColumnAxisValueId = table.Column<int>(type: "int", nullable: true),
                    Value = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ELERubricCells", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ELERubricCells_ELERubricAxisValues_ColumnAxisValueId",
                        column: x => x.ColumnAxisValueId,
                        principalTable: "ELERubricAxisValues",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ELERubricCells_ELERubricAxisValues_RowAxisValueId",
                        column: x => x.RowAxisValueId,
                        principalTable: "ELERubricAxisValues",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ELERubricCells_ELERubricGroups_GroupId",
                        column: x => x.GroupId,
                        principalTable: "ELERubricGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ELEClubPointTransactions_RubricCellId",
                table: "ELEClubPointTransactions",
                column: "RubricCellId");

            migrationBuilder.CreateIndex(
                name: "IX_ELEClubEvents_RubricGroupId",
                table: "ELEClubEvents",
                column: "RubricGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_ELERubricAxes_GroupId",
                table: "ELERubricAxes",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_ELERubricAxisValues_AxisId",
                table: "ELERubricAxisValues",
                column: "AxisId");

            migrationBuilder.CreateIndex(
                name: "IX_ELERubricCategories_IsActive",
                table: "ELERubricCategories",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_ELERubricCells_ColumnAxisValueId",
                table: "ELERubricCells",
                column: "ColumnAxisValueId");

            migrationBuilder.CreateIndex(
                name: "IX_ELERubricCells_GroupId_RowAxisValueId_ColumnAxisValueId",
                table: "ELERubricCells",
                columns: new[] { "GroupId", "RowAxisValueId", "ColumnAxisValueId" },
                unique: true,
                filter: "[ColumnAxisValueId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ELERubricCells_RowAxisValueId",
                table: "ELERubricCells",
                column: "RowAxisValueId");

            migrationBuilder.CreateIndex(
                name: "IX_ELERubricGroups_CategoryId",
                table: "ELERubricGroups",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ELERubricGroups_IsActive",
                table: "ELERubricGroups",
                column: "IsActive");

            migrationBuilder.AddForeignKey(
                name: "FK_ELEClubEvents_ELERubricGroups_RubricGroupId",
                table: "ELEClubEvents",
                column: "RubricGroupId",
                principalTable: "ELERubricGroups",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ELEClubPointTransactions_ELERubricCells_RubricCellId",
                table: "ELEClubPointTransactions",
                column: "RubricCellId",
                principalTable: "ELERubricCells",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ELEClubEvents_ELERubricGroups_RubricGroupId",
                table: "ELEClubEvents");

            migrationBuilder.DropForeignKey(
                name: "FK_ELEClubPointTransactions_ELERubricCells_RubricCellId",
                table: "ELEClubPointTransactions");

            migrationBuilder.DropTable(
                name: "ELERubricCells");

            migrationBuilder.DropTable(
                name: "ELERubricAxisValues");

            migrationBuilder.DropTable(
                name: "ELERubricAxes");

            migrationBuilder.DropTable(
                name: "ELERubricGroups");

            migrationBuilder.DropTable(
                name: "ELERubricCategories");

            migrationBuilder.DropIndex(
                name: "IX_ELEClubPointTransactions_RubricCellId",
                table: "ELEClubPointTransactions");

            migrationBuilder.DropIndex(
                name: "IX_ELEClubEvents_RubricGroupId",
                table: "ELEClubEvents");

            migrationBuilder.DropColumn(
                name: "RubricCellId",
                table: "ELEClubPointTransactions");

            migrationBuilder.DropColumn(
                name: "Source",
                table: "ELEClubPointTransactions");

            migrationBuilder.DropColumn(
                name: "Hours",
                table: "ELEClubEvents");

            migrationBuilder.DropColumn(
                name: "LearningOutcomeCount",
                table: "ELEClubEvents");

            migrationBuilder.DropColumn(
                name: "RubricGroupId",
                table: "ELEClubEvents");

            migrationBuilder.AlterColumn<int>(
                name: "ClubId",
                table: "ELEClubPointTransactions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ClubEventId",
                table: "ELEClubPointTransactions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
