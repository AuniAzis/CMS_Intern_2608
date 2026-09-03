using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class AddStudentClubModule : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ELEClubPointEligibleProgrammes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProgrammeId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ELEClubPointEligibleProgrammes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ELEClubPointEligibleProgrammes_Programmes_ProgrammeId",
                        column: x => x.ProgrammeId,
                        principalTable: "Programmes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ELEClubs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProposedByStudentId = table.Column<int>(type: "int", nullable: false),
                    ApprovedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ApprovedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RejectionRemarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ELEClubs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ELEClubs_Students_ProposedByStudentId",
                        column: x => x.ProposedByStudentId,
                        principalTable: "Students",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ELEClubEvents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClubId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EventDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StartTime = table.Column<TimeSpan>(type: "time", nullable: true),
                    EndTime = table.Column<TimeSpan>(type: "time", nullable: true),
                    Venue = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    MaxPax = table.Column<int>(type: "int", nullable: true),
                    PointsValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PointAwardMode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedByStudentId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ELEClubEvents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ELEClubEvents_ELEClubs_ClubId",
                        column: x => x.ClubId,
                        principalTable: "ELEClubs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ELEClubEvents_Students_CreatedByStudentId",
                        column: x => x.CreatedByStudentId,
                        principalTable: "Students",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ELEClubMembers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClubId = table.Column<int>(type: "int", nullable: false),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    RequestedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DecidedByStudentId = table.Column<int>(type: "int", nullable: true),
                    DecidedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LeftDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ELEClubMembers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ELEClubMembers_ELEClubs_ClubId",
                        column: x => x.ClubId,
                        principalTable: "ELEClubs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ELEClubMembers_Students_DecidedByStudentId",
                        column: x => x.DecidedByStudentId,
                        principalTable: "Students",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ELEClubMembers_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ELEClubEventAttendances",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClubEventId = table.Column<int>(type: "int", nullable: false),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CheckedInDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PointsAwarded = table.Column<bool>(type: "bit", nullable: false),
                    PointsAwardedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ELEClubEventAttendances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ELEClubEventAttendances_ELEClubEvents_ClubEventId",
                        column: x => x.ClubEventId,
                        principalTable: "ELEClubEvents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ELEClubEventAttendances_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ELEClubEventRegistrations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClubEventId = table.Column<int>(type: "int", nullable: false),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    RegisteredDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ELEClubEventRegistrations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ELEClubEventRegistrations_ELEClubEvents_ClubEventId",
                        column: x => x.ClubEventId,
                        principalTable: "ELEClubEvents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ELEClubEventRegistrations_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ELEClubPointTransactions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    ClubId = table.Column<int>(type: "int", nullable: false),
                    ClubEventId = table.Column<int>(type: "int", nullable: false),
                    Points = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AwardMode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AwardedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ELEClubPointTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ELEClubPointTransactions_ELEClubEvents_ClubEventId",
                        column: x => x.ClubEventId,
                        principalTable: "ELEClubEvents",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ELEClubPointTransactions_ELEClubs_ClubId",
                        column: x => x.ClubId,
                        principalTable: "ELEClubs",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ELEClubPointTransactions_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ELEClubEventAttendances_ClubEventId_StudentId",
                table: "ELEClubEventAttendances",
                columns: new[] { "ClubEventId", "StudentId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ELEClubEventAttendances_StudentId",
                table: "ELEClubEventAttendances",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_ELEClubEventRegistrations_ClubEventId_StudentId",
                table: "ELEClubEventRegistrations",
                columns: new[] { "ClubEventId", "StudentId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ELEClubEventRegistrations_StudentId",
                table: "ELEClubEventRegistrations",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_ELEClubEvents_ClubId",
                table: "ELEClubEvents",
                column: "ClubId");

            migrationBuilder.CreateIndex(
                name: "IX_ELEClubEvents_CreatedByStudentId",
                table: "ELEClubEvents",
                column: "CreatedByStudentId");

            migrationBuilder.CreateIndex(
                name: "IX_ELEClubEvents_Status",
                table: "ELEClubEvents",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_ELEClubMembers_ClubId_StudentId",
                table: "ELEClubMembers",
                columns: new[] { "ClubId", "StudentId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ELEClubMembers_DecidedByStudentId",
                table: "ELEClubMembers",
                column: "DecidedByStudentId");

            migrationBuilder.CreateIndex(
                name: "IX_ELEClubMembers_StudentId",
                table: "ELEClubMembers",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_ELEClubPointEligibleProgrammes_ProgrammeId",
                table: "ELEClubPointEligibleProgrammes",
                column: "ProgrammeId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ELEClubPointTransactions_ClubEventId",
                table: "ELEClubPointTransactions",
                column: "ClubEventId");

            migrationBuilder.CreateIndex(
                name: "IX_ELEClubPointTransactions_ClubId",
                table: "ELEClubPointTransactions",
                column: "ClubId");

            migrationBuilder.CreateIndex(
                name: "IX_ELEClubPointTransactions_StudentId",
                table: "ELEClubPointTransactions",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_ELEClubs_ProposedByStudentId",
                table: "ELEClubs",
                column: "ProposedByStudentId");

            migrationBuilder.CreateIndex(
                name: "IX_ELEClubs_Status",
                table: "ELEClubs",
                column: "Status");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ELEClubEventAttendances");

            migrationBuilder.DropTable(
                name: "ELEClubEventRegistrations");

            migrationBuilder.DropTable(
                name: "ELEClubMembers");

            migrationBuilder.DropTable(
                name: "ELEClubPointEligibleProgrammes");

            migrationBuilder.DropTable(
                name: "ELEClubPointTransactions");

            migrationBuilder.DropTable(
                name: "ELEClubEvents");

            migrationBuilder.DropTable(
                name: "ELEClubs");
        }
    }
}
