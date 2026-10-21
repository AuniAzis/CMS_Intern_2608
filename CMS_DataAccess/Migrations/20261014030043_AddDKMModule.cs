using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class AddDKMModule : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DKMClasses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Programme = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InstructorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DKMClasses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DKMAttendanceSessions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DKMClassId = table.Column<int>(type: "int", nullable: false),
                    SessionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Session = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Topic = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Venue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DKMAttendanceSessions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DKMAttendanceSessions_DKMClasses_DKMClassId",
                        column: x => x.DKMClassId,
                        principalTable: "DKMClasses",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "DKMStudents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StudentNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NRIC = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Mobile = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Gender = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Nationality = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Race = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Religion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Postcode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    State = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PersonalEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EduEmail = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Programme = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IntakeYear = table.Column<int>(type: "int", nullable: true),
                    IntakeMonth = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DKMClassId = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    StatusRemarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LeaveQuota = table.Column<double>(type: "float", nullable: false),
                    Company = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Position = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Department = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Sponsorship = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SponsorDetail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmergencyName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmergencyRelationship = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmergencyMobile = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmergencyEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApprovedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ApprovedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DKMStudents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DKMStudents_DKMClasses_DKMClassId",
                        column: x => x.DKMClassId,
                        principalTable: "DKMClasses",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "DKMAttendances",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DKMAttendanceSessionId = table.Column<int>(type: "int", nullable: false),
                    DKMStudentId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DKMAttendances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DKMAttendances_DKMAttendanceSessions_DKMAttendanceSessionId",
                        column: x => x.DKMAttendanceSessionId,
                        principalTable: "DKMAttendanceSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DKMAttendances_DKMStudents_DKMStudentId",
                        column: x => x.DKMStudentId,
                        principalTable: "DKMStudents",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "DKMLeaveApplications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DKMStudentId = table.Column<int>(type: "int", nullable: false),
                    DKMClassId = table.Column<int>(type: "int", nullable: true),
                    DKMAttendanceSessionId = table.Column<int>(type: "int", nullable: true),
                    LeaveDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Session = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Days = table.Column<double>(type: "float", nullable: false),
                    LeaveType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MCFileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    DecisionRemarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DecidedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DecidedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DKMLeaveApplications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DKMLeaveApplications_DKMAttendanceSessions_DKMAttendanceSessionId",
                        column: x => x.DKMAttendanceSessionId,
                        principalTable: "DKMAttendanceSessions",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DKMLeaveApplications_DKMClasses_DKMClassId",
                        column: x => x.DKMClassId,
                        principalTable: "DKMClasses",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DKMLeaveApplications_DKMStudents_DKMStudentId",
                        column: x => x.DKMStudentId,
                        principalTable: "DKMStudents",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "DKMWarningLetters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DKMStudentId = table.Column<int>(type: "int", nullable: false),
                    DKMClassId = table.Column<int>(type: "int", nullable: true),
                    LetterType = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    AbsenceDaysAtSend = table.Column<double>(type: "float", nullable: false),
                    MeetingRemarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MeetingDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MeetingVenue = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    SentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SentByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StudentEmailSnapshot = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CcEmailSnapshot = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DKMWarningLetters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DKMWarningLetters_DKMClasses_DKMClassId",
                        column: x => x.DKMClassId,
                        principalTable: "DKMClasses",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DKMWarningLetters_DKMStudents_DKMStudentId",
                        column: x => x.DKMStudentId,
                        principalTable: "DKMStudents",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_DKMAttendances_DKMAttendanceSessionId_DKMStudentId",
                table: "DKMAttendances",
                columns: new[] { "DKMAttendanceSessionId", "DKMStudentId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DKMAttendances_DKMStudentId",
                table: "DKMAttendances",
                column: "DKMStudentId");

            migrationBuilder.CreateIndex(
                name: "IX_DKMAttendanceSessions_DKMClassId_SessionDate_Session",
                table: "DKMAttendanceSessions",
                columns: new[] { "DKMClassId", "SessionDate", "Session" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DKMClasses_InstructorId",
                table: "DKMClasses",
                column: "InstructorId");

            migrationBuilder.CreateIndex(
                name: "IX_DKMLeaveApplications_DKMAttendanceSessionId",
                table: "DKMLeaveApplications",
                column: "DKMAttendanceSessionId");

            migrationBuilder.CreateIndex(
                name: "IX_DKMLeaveApplications_DKMClassId",
                table: "DKMLeaveApplications",
                column: "DKMClassId");

            migrationBuilder.CreateIndex(
                name: "IX_DKMLeaveApplications_DKMStudentId",
                table: "DKMLeaveApplications",
                column: "DKMStudentId");

            migrationBuilder.CreateIndex(
                name: "IX_DKMLeaveApplications_DKMStudentId_DKMAttendanceSessionId",
                table: "DKMLeaveApplications",
                columns: new[] { "DKMStudentId", "DKMAttendanceSessionId" },
                unique: true,
                filter: "[DKMAttendanceSessionId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_DKMLeaveApplications_Status",
                table: "DKMLeaveApplications",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_DKMStudents_DKMClassId",
                table: "DKMStudents",
                column: "DKMClassId");

            migrationBuilder.CreateIndex(
                name: "IX_DKMStudents_EduEmail",
                table: "DKMStudents",
                column: "EduEmail",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DKMStudents_Status",
                table: "DKMStudents",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_DKMWarningLetters_DKMClassId",
                table: "DKMWarningLetters",
                column: "DKMClassId");

            migrationBuilder.CreateIndex(
                name: "IX_DKMWarningLetters_DKMStudentId_LetterType",
                table: "DKMWarningLetters",
                columns: new[] { "DKMStudentId", "LetterType" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DKMAttendances");

            migrationBuilder.DropTable(
                name: "DKMLeaveApplications");

            migrationBuilder.DropTable(
                name: "DKMWarningLetters");

            migrationBuilder.DropTable(
                name: "DKMAttendanceSessions");

            migrationBuilder.DropTable(
                name: "DKMStudents");

            migrationBuilder.DropTable(
                name: "DKMClasses");
        }
    }
}
