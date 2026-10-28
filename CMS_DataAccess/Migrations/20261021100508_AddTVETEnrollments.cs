using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class AddTVETEnrollments : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DKMAttendances_DKMStudents_DKMStudentId",
                table: "DKMAttendances");

            migrationBuilder.DropForeignKey(
                name: "FK_DKMLeaveApplications_DKMStudents_DKMStudentId",
                table: "DKMLeaveApplications");

            migrationBuilder.DropForeignKey(
                name: "FK_DKMStudentCustomFieldValues_DKMStudents_DKMStudentId",
                table: "DKMStudentCustomFieldValues");

            migrationBuilder.DropForeignKey(
                name: "FK_DKMWarningLetters_DKMStudents_DKMStudentId",
                table: "DKMWarningLetters");

            migrationBuilder.DropForeignKey(
                name: "FK_SKMAttendances_SKMStudents_SKMStudentId",
                table: "SKMAttendances");

            migrationBuilder.DropForeignKey(
                name: "FK_SKMLeaveApplications_SKMStudents_SKMStudentId",
                table: "SKMLeaveApplications");

            migrationBuilder.DropForeignKey(
                name: "FK_SKMStudentCustomFieldValues_SKMStudents_SKMStudentId",
                table: "SKMStudentCustomFieldValues");

            migrationBuilder.DropForeignKey(
                name: "FK_SKMWarningLetters_SKMStudents_SKMStudentId",
                table: "SKMWarningLetters");

            migrationBuilder.AddColumn<int>(
                name: "ChineseReading",
                table: "TVETStudents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ChineseSpeaking",
                table: "TVETStudents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ChineseWriting",
                table: "TVETStudents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Country",
                table: "TVETStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateOfBirth",
                table: "TVETStudents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmergencyAddress",
                table: "TVETStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmergencyCountry",
                table: "TVETStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmergencyNRIC",
                table: "TVETStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmergencyOccupation",
                table: "TVETStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmergencyPostcode",
                table: "TVETStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmergencyState",
                table: "TVETStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmergencyTitle",
                table: "TVETStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EnglishReading",
                table: "TVETStudents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EnglishSpeaking",
                table: "TVETStudents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EnglishWriting",
                table: "TVETStudents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GuardianContact",
                table: "TVETStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GuardianNRIC",
                table: "TVETStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GuardianName",
                table: "TVETStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "HasHealthCondition",
                table: "TVETStudents",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HealthConditionDetails",
                table: "TVETStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HealthDocumentFileName",
                table: "TVETStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HomeNo",
                table: "TVETStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HouseholdIncome",
                table: "TVETStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ICCopyFileName",
                table: "TVETStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MalayReading",
                table: "TVETStudents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MalaySpeaking",
                table: "TVETStudents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MalayWriting",
                table: "TVETStudents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MaritalStatus",
                table: "TVETStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Nationality",
                table: "TVETStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OtherDocumentDescription",
                table: "TVETStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OtherDocumentFileName",
                table: "TVETStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhotoFileName",
                table: "TVETStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Postcode",
                table: "TVETStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResultSheetFileName",
                table: "TVETStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SKML3CertFileName",
                table: "TVETStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SchoolLeavingCertFileName",
                table: "TVETStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "State",
                table: "TVETStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TVETEnrollmentId",
                table: "TVETClassAttendances",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TVETEnrollments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TVETStudentId = table.Column<int>(type: "int", nullable: false),
                    ProgrammeId = table.Column<int>(type: "int", nullable: true),
                    SKMDKMProgrammeId = table.Column<int>(type: "int", nullable: true),
                    StudentNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    StudentBadge = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CompanyId = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    StatusRemarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EduEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    SKMClassId = table.Column<int>(type: "int", nullable: true),
                    DKMClassId = table.Column<int>(type: "int", nullable: true),
                    LeaveQuota = table.Column<double>(type: "float", nullable: true),
                    IntakeYear = table.Column<int>(type: "int", nullable: true),
                    IntakeMonth = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Company = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Position = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Department = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Sponsorship = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SponsorDetail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SponsoredAmountPerMonth = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    WantsFinancialAssistance = table.Column<bool>(type: "bit", nullable: true),
                    RegistrationSubmittedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeclarationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RegistrationData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CounselledBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CounselledDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OfficeRemarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EnrolledBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReceiptNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReceiptDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApprovedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ApprovedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LegacyTVETStudentId = table.Column<int>(type: "int", nullable: true),
                    LegacySKMStudentId = table.Column<int>(type: "int", nullable: true),
                    LegacyDKMStudentId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TVETEnrollments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TVETEnrollments_DKMClasses_DKMClassId",
                        column: x => x.DKMClassId,
                        principalTable: "DKMClasses",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TVETEnrollments_Programmes_ProgrammeId",
                        column: x => x.ProgrammeId,
                        principalTable: "Programmes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TVETEnrollments_SKMClasses_SKMClassId",
                        column: x => x.SKMClassId,
                        principalTable: "SKMClasses",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TVETEnrollments_SKMDKMProgrammes_SKMDKMProgrammeId",
                        column: x => x.SKMDKMProgrammeId,
                        principalTable: "SKMDKMProgrammes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TVETEnrollments_TVETCompanies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "TVETCompanies",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TVETEnrollments_TVETStudents_TVETStudentId",
                        column: x => x.TVETStudentId,
                        principalTable: "TVETStudents",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TVETStudentMerges",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Kind = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SourceId = table.Column<int>(type: "int", nullable: true),
                    TargetId = table.Column<int>(type: "int", nullable: true),
                    OldValues = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TVETStudentMerges", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TVETStudentQualifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TVETStudentId = table.Column<int>(type: "int", nullable: false),
                    SchoolName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Exam = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Year = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TVETStudentQualifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TVETStudentQualifications_TVETStudents_TVETStudentId",
                        column: x => x.TVETStudentId,
                        principalTable: "TVETStudents",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TVETStudentSiblings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TVETStudentId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Relationship = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Age = table.Column<int>(type: "int", nullable: true),
                    SchoolOrOccupation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolOrCompanyName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MonthlyIncome = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TVETStudentSiblings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TVETStudentSiblings_TVETStudents_TVETStudentId",
                        column: x => x.TVETStudentId,
                        principalTable: "TVETStudents",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_TVETClassAttendances_TVETEnrollmentId",
                table: "TVETClassAttendances",
                column: "TVETEnrollmentId");

            migrationBuilder.CreateIndex(
                name: "IX_TVETEnrollments_CompanyId",
                table: "TVETEnrollments",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_TVETEnrollments_DKMClassId",
                table: "TVETEnrollments",
                column: "DKMClassId");

            migrationBuilder.CreateIndex(
                name: "IX_TVETEnrollments_EduEmail",
                table: "TVETEnrollments",
                column: "EduEmail",
                unique: true,
                filter: "[EduEmail] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_TVETEnrollments_LegacyDKMStudentId",
                table: "TVETEnrollments",
                column: "LegacyDKMStudentId");

            migrationBuilder.CreateIndex(
                name: "IX_TVETEnrollments_LegacySKMStudentId",
                table: "TVETEnrollments",
                column: "LegacySKMStudentId");

            migrationBuilder.CreateIndex(
                name: "IX_TVETEnrollments_LegacyTVETStudentId",
                table: "TVETEnrollments",
                column: "LegacyTVETStudentId");

            migrationBuilder.CreateIndex(
                name: "IX_TVETEnrollments_ProgrammeId",
                table: "TVETEnrollments",
                column: "ProgrammeId");

            migrationBuilder.CreateIndex(
                name: "IX_TVETEnrollments_SKMClassId",
                table: "TVETEnrollments",
                column: "SKMClassId");

            migrationBuilder.CreateIndex(
                name: "IX_TVETEnrollments_SKMDKMProgrammeId",
                table: "TVETEnrollments",
                column: "SKMDKMProgrammeId");

            migrationBuilder.CreateIndex(
                name: "IX_TVETEnrollments_StudentNumber",
                table: "TVETEnrollments",
                column: "StudentNumber");

            migrationBuilder.CreateIndex(
                name: "IX_TVETEnrollments_TVETStudentId",
                table: "TVETEnrollments",
                column: "TVETStudentId");

            migrationBuilder.CreateIndex(
                name: "IX_TVETStudentMerges_Kind_SourceId",
                table: "TVETStudentMerges",
                columns: new[] { "Kind", "SourceId" });

            migrationBuilder.CreateIndex(
                name: "IX_TVETStudentQualifications_TVETStudentId",
                table: "TVETStudentQualifications",
                column: "TVETStudentId");

            migrationBuilder.CreateIndex(
                name: "IX_TVETStudentSiblings_TVETStudentId",
                table: "TVETStudentSiblings",
                column: "TVETStudentId");

            migrationBuilder.AddForeignKey(
                name: "FK_TVETClassAttendances_TVETEnrollments_TVETEnrollmentId",
                table: "TVETClassAttendances",
                column: "TVETEnrollmentId",
                principalTable: "TVETEnrollments",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TVETClassAttendances_TVETEnrollments_TVETEnrollmentId",
                table: "TVETClassAttendances");

            migrationBuilder.DropTable(
                name: "TVETEnrollments");

            migrationBuilder.DropTable(
                name: "TVETStudentMerges");

            migrationBuilder.DropTable(
                name: "TVETStudentQualifications");

            migrationBuilder.DropTable(
                name: "TVETStudentSiblings");

            migrationBuilder.DropIndex(
                name: "IX_TVETClassAttendances_TVETEnrollmentId",
                table: "TVETClassAttendances");

            migrationBuilder.DropColumn(
                name: "ChineseReading",
                table: "TVETStudents");

            migrationBuilder.DropColumn(
                name: "ChineseSpeaking",
                table: "TVETStudents");

            migrationBuilder.DropColumn(
                name: "ChineseWriting",
                table: "TVETStudents");

            migrationBuilder.DropColumn(
                name: "Country",
                table: "TVETStudents");

            migrationBuilder.DropColumn(
                name: "DateOfBirth",
                table: "TVETStudents");

            migrationBuilder.DropColumn(
                name: "EmergencyAddress",
                table: "TVETStudents");

            migrationBuilder.DropColumn(
                name: "EmergencyCountry",
                table: "TVETStudents");

            migrationBuilder.DropColumn(
                name: "EmergencyNRIC",
                table: "TVETStudents");

            migrationBuilder.DropColumn(
                name: "EmergencyOccupation",
                table: "TVETStudents");

            migrationBuilder.DropColumn(
                name: "EmergencyPostcode",
                table: "TVETStudents");

            migrationBuilder.DropColumn(
                name: "EmergencyState",
                table: "TVETStudents");

            migrationBuilder.DropColumn(
                name: "EmergencyTitle",
                table: "TVETStudents");

            migrationBuilder.DropColumn(
                name: "EnglishReading",
                table: "TVETStudents");

            migrationBuilder.DropColumn(
                name: "EnglishSpeaking",
                table: "TVETStudents");

            migrationBuilder.DropColumn(
                name: "EnglishWriting",
                table: "TVETStudents");

            migrationBuilder.DropColumn(
                name: "GuardianContact",
                table: "TVETStudents");

            migrationBuilder.DropColumn(
                name: "GuardianNRIC",
                table: "TVETStudents");

            migrationBuilder.DropColumn(
                name: "GuardianName",
                table: "TVETStudents");

            migrationBuilder.DropColumn(
                name: "HasHealthCondition",
                table: "TVETStudents");

            migrationBuilder.DropColumn(
                name: "HealthConditionDetails",
                table: "TVETStudents");

            migrationBuilder.DropColumn(
                name: "HealthDocumentFileName",
                table: "TVETStudents");

            migrationBuilder.DropColumn(
                name: "HomeNo",
                table: "TVETStudents");

            migrationBuilder.DropColumn(
                name: "HouseholdIncome",
                table: "TVETStudents");

            migrationBuilder.DropColumn(
                name: "ICCopyFileName",
                table: "TVETStudents");

            migrationBuilder.DropColumn(
                name: "MalayReading",
                table: "TVETStudents");

            migrationBuilder.DropColumn(
                name: "MalaySpeaking",
                table: "TVETStudents");

            migrationBuilder.DropColumn(
                name: "MalayWriting",
                table: "TVETStudents");

            migrationBuilder.DropColumn(
                name: "MaritalStatus",
                table: "TVETStudents");

            migrationBuilder.DropColumn(
                name: "Nationality",
                table: "TVETStudents");

            migrationBuilder.DropColumn(
                name: "OtherDocumentDescription",
                table: "TVETStudents");

            migrationBuilder.DropColumn(
                name: "OtherDocumentFileName",
                table: "TVETStudents");

            migrationBuilder.DropColumn(
                name: "PhotoFileName",
                table: "TVETStudents");

            migrationBuilder.DropColumn(
                name: "Postcode",
                table: "TVETStudents");

            migrationBuilder.DropColumn(
                name: "ResultSheetFileName",
                table: "TVETStudents");

            migrationBuilder.DropColumn(
                name: "SKML3CertFileName",
                table: "TVETStudents");

            migrationBuilder.DropColumn(
                name: "SchoolLeavingCertFileName",
                table: "TVETStudents");

            migrationBuilder.DropColumn(
                name: "State",
                table: "TVETStudents");

            migrationBuilder.DropColumn(
                name: "TVETEnrollmentId",
                table: "TVETClassAttendances");

            migrationBuilder.AddForeignKey(
                name: "FK_DKMAttendances_DKMStudents_DKMStudentId",
                table: "DKMAttendances",
                column: "DKMStudentId",
                principalTable: "DKMStudents",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DKMLeaveApplications_DKMStudents_DKMStudentId",
                table: "DKMLeaveApplications",
                column: "DKMStudentId",
                principalTable: "DKMStudents",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DKMStudentCustomFieldValues_DKMStudents_DKMStudentId",
                table: "DKMStudentCustomFieldValues",
                column: "DKMStudentId",
                principalTable: "DKMStudents",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DKMWarningLetters_DKMStudents_DKMStudentId",
                table: "DKMWarningLetters",
                column: "DKMStudentId",
                principalTable: "DKMStudents",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SKMAttendances_SKMStudents_SKMStudentId",
                table: "SKMAttendances",
                column: "SKMStudentId",
                principalTable: "SKMStudents",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SKMLeaveApplications_SKMStudents_SKMStudentId",
                table: "SKMLeaveApplications",
                column: "SKMStudentId",
                principalTable: "SKMStudents",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SKMStudentCustomFieldValues_SKMStudents_SKMStudentId",
                table: "SKMStudentCustomFieldValues",
                column: "SKMStudentId",
                principalTable: "SKMStudents",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SKMWarningLetters_SKMStudents_SKMStudentId",
                table: "SKMWarningLetters",
                column: "SKMStudentId",
                principalTable: "SKMStudents",
                principalColumn: "Id");
        }
    }
}
