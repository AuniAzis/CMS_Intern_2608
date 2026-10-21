using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class AddSKMDKMModule : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SKMClasses",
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
                    table.PrimaryKey("PK_SKMClasses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SKMAttendanceSessions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SKMClassId = table.Column<int>(type: "int", nullable: false),
                    SessionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Session = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SKMAttendanceSessions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SKMAttendanceSessions_SKMClasses_SKMClassId",
                        column: x => x.SKMClassId,
                        principalTable: "SKMClasses",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SKMStudents",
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
                    SKMClassId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_SKMStudents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SKMStudents_SKMClasses_SKMClassId",
                        column: x => x.SKMClassId,
                        principalTable: "SKMClasses",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SKMAttendances",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SKMAttendanceSessionId = table.Column<int>(type: "int", nullable: false),
                    SKMStudentId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SKMAttendances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SKMAttendances_SKMAttendanceSessions_SKMAttendanceSessionId",
                        column: x => x.SKMAttendanceSessionId,
                        principalTable: "SKMAttendanceSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SKMAttendances_SKMStudents_SKMStudentId",
                        column: x => x.SKMStudentId,
                        principalTable: "SKMStudents",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SKMLeaveApplications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SKMStudentId = table.Column<int>(type: "int", nullable: false),
                    SKMClassId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_SKMLeaveApplications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SKMLeaveApplications_SKMClasses_SKMClassId",
                        column: x => x.SKMClassId,
                        principalTable: "SKMClasses",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SKMLeaveApplications_SKMStudents_SKMStudentId",
                        column: x => x.SKMStudentId,
                        principalTable: "SKMStudents",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_SKMAttendances_SKMAttendanceSessionId_SKMStudentId",
                table: "SKMAttendances",
                columns: new[] { "SKMAttendanceSessionId", "SKMStudentId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SKMAttendances_SKMStudentId",
                table: "SKMAttendances",
                column: "SKMStudentId");

            migrationBuilder.CreateIndex(
                name: "IX_SKMAttendanceSessions_SKMClassId_SessionDate_Session",
                table: "SKMAttendanceSessions",
                columns: new[] { "SKMClassId", "SessionDate", "Session" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SKMClasses_InstructorId",
                table: "SKMClasses",
                column: "InstructorId");

            migrationBuilder.CreateIndex(
                name: "IX_SKMLeaveApplications_SKMClassId",
                table: "SKMLeaveApplications",
                column: "SKMClassId");

            migrationBuilder.CreateIndex(
                name: "IX_SKMLeaveApplications_SKMStudentId",
                table: "SKMLeaveApplications",
                column: "SKMStudentId");

            migrationBuilder.CreateIndex(
                name: "IX_SKMLeaveApplications_Status",
                table: "SKMLeaveApplications",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_SKMStudents_EduEmail",
                table: "SKMStudents",
                column: "EduEmail",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SKMStudents_SKMClassId",
                table: "SKMStudents",
                column: "SKMClassId");

            migrationBuilder.CreateIndex(
                name: "IX_SKMStudents_Status",
                table: "SKMStudents",
                column: "Status");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SKMAttendances");

            migrationBuilder.DropTable(
                name: "SKMLeaveApplications");

            migrationBuilder.DropTable(
                name: "SKMAttendanceSessions");

            migrationBuilder.DropTable(
                name: "SKMStudents");

            migrationBuilder.DropTable(
                name: "SKMClasses");
        }
    }
}
