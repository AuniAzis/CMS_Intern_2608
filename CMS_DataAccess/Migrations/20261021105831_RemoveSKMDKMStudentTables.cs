using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class RemoveSKMDKMStudentTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DKMStudentQualifications");

            migrationBuilder.DropTable(
                name: "DKMStudentSiblings");

            migrationBuilder.DropTable(
                name: "SKMStudentQualifications");

            migrationBuilder.DropTable(
                name: "SKMStudentSiblings");

            migrationBuilder.DropTable(
                name: "DKMStudents");

            migrationBuilder.DropTable(
                name: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "TVETStudents");

            migrationBuilder.DropColumn(
                name: "ProgrammeId",
                table: "TVETStudents");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "TVETStudents");

            migrationBuilder.DropColumn(
                name: "StudentBadge",
                table: "TVETStudents");

            migrationBuilder.DropColumn(
                name: "StudentId",
                table: "TVETStudents");

            migrationBuilder.CreateIndex(
                name: "IX_TVETEnrollments_TVETStudentId_Active",
                table: "TVETEnrollments",
                column: "TVETStudentId",
                unique: true,
                filter: "[Status] = N'Active'");

            migrationBuilder.AddForeignKey(
                name: "FK_DKMAttendances_TVETEnrollments_DKMStudentId",
                table: "DKMAttendances",
                column: "DKMStudentId",
                principalTable: "TVETEnrollments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DKMLeaveApplications_TVETEnrollments_DKMStudentId",
                table: "DKMLeaveApplications",
                column: "DKMStudentId",
                principalTable: "TVETEnrollments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DKMStudentCustomFieldValues_TVETEnrollments_DKMStudentId",
                table: "DKMStudentCustomFieldValues",
                column: "DKMStudentId",
                principalTable: "TVETEnrollments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DKMWarningLetters_TVETEnrollments_DKMStudentId",
                table: "DKMWarningLetters",
                column: "DKMStudentId",
                principalTable: "TVETEnrollments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SKMAttendances_TVETEnrollments_SKMStudentId",
                table: "SKMAttendances",
                column: "SKMStudentId",
                principalTable: "TVETEnrollments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SKMLeaveApplications_TVETEnrollments_SKMStudentId",
                table: "SKMLeaveApplications",
                column: "SKMStudentId",
                principalTable: "TVETEnrollments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SKMStudentCustomFieldValues_TVETEnrollments_SKMStudentId",
                table: "SKMStudentCustomFieldValues",
                column: "SKMStudentId",
                principalTable: "TVETEnrollments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SKMWarningLetters_TVETEnrollments_SKMStudentId",
                table: "SKMWarningLetters",
                column: "SKMStudentId",
                principalTable: "TVETEnrollments",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DKMAttendances_TVETEnrollments_DKMStudentId",
                table: "DKMAttendances");

            migrationBuilder.DropForeignKey(
                name: "FK_DKMLeaveApplications_TVETEnrollments_DKMStudentId",
                table: "DKMLeaveApplications");

            migrationBuilder.DropForeignKey(
                name: "FK_DKMStudentCustomFieldValues_TVETEnrollments_DKMStudentId",
                table: "DKMStudentCustomFieldValues");

            migrationBuilder.DropForeignKey(
                name: "FK_DKMWarningLetters_TVETEnrollments_DKMStudentId",
                table: "DKMWarningLetters");

            migrationBuilder.DropForeignKey(
                name: "FK_SKMAttendances_TVETEnrollments_SKMStudentId",
                table: "SKMAttendances");

            migrationBuilder.DropForeignKey(
                name: "FK_SKMLeaveApplications_TVETEnrollments_SKMStudentId",
                table: "SKMLeaveApplications");

            migrationBuilder.DropForeignKey(
                name: "FK_SKMStudentCustomFieldValues_TVETEnrollments_SKMStudentId",
                table: "SKMStudentCustomFieldValues");

            migrationBuilder.DropForeignKey(
                name: "FK_SKMWarningLetters_TVETEnrollments_SKMStudentId",
                table: "SKMWarningLetters");

            migrationBuilder.DropIndex(
                name: "IX_TVETEnrollments_TVETStudentId_Active",
                table: "TVETEnrollments");

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "TVETStudents",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ProgrammeId",
                table: "TVETStudents",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "TVETStudents",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "StudentBadge",
                table: "TVETStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StudentId",
                table: "TVETStudents",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "DKMStudents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApprovedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ApprovedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ChineseReading = table.Column<int>(type: "int", nullable: true),
                    ChineseSpeaking = table.Column<int>(type: "int", nullable: true),
                    ChineseWriting = table.Column<int>(type: "int", nullable: true),
                    Company = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CounselledBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CounselledDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Country = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DKMClassId = table.Column<int>(type: "int", nullable: true),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeclarationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Department = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EduEmail = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    EmergencyAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmergencyCountry = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmergencyEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmergencyMobile = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmergencyNRIC = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmergencyName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmergencyOccupation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmergencyPostcode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmergencyRelationship = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmergencyState = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmergencyTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EnglishReading = table.Column<int>(type: "int", nullable: true),
                    EnglishSpeaking = table.Column<int>(type: "int", nullable: true),
                    EnglishWriting = table.Column<int>(type: "int", nullable: true),
                    EnrolledBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GuardianContact = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GuardianNRIC = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GuardianName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HasHealthCondition = table.Column<bool>(type: "bit", nullable: true),
                    HealthConditionDetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HealthDocumentFileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HomeNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HouseholdIncome = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ICCopyFileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IntakeMonth = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IntakeYear = table.Column<int>(type: "int", nullable: true),
                    LeaveQuota = table.Column<double>(type: "float", nullable: false),
                    MalayReading = table.Column<int>(type: "int", nullable: true),
                    MalaySpeaking = table.Column<int>(type: "int", nullable: true),
                    MalayWriting = table.Column<int>(type: "int", nullable: true),
                    MaritalStatus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Mobile = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NRIC = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Nationality = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OfficeRemarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OtherDocumentDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OtherDocumentFileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PersonalEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhotoFileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Position = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Postcode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Programme = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Race = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReceiptDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReceiptNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RegistrationSubmittedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Religion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ResultSheetFileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SKML3CertFileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolLeavingCertFileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SponsorDetail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SponsoredAmountPerMonth = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Sponsorship = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    State = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    StatusRemarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StudentBadge = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StudentNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    WantsFinancialAssistance = table.Column<bool>(type: "bit", nullable: true)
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
                name: "SKMStudents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApprovedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ApprovedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ChineseReading = table.Column<int>(type: "int", nullable: true),
                    ChineseSpeaking = table.Column<int>(type: "int", nullable: true),
                    ChineseWriting = table.Column<int>(type: "int", nullable: true),
                    Company = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CounselledBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CounselledDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Country = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeclarationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Department = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EduEmail = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    EmergencyAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmergencyCountry = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmergencyEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmergencyMobile = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmergencyNRIC = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmergencyName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmergencyOccupation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmergencyPostcode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmergencyRelationship = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmergencyState = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmergencyTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EnglishReading = table.Column<int>(type: "int", nullable: true),
                    EnglishSpeaking = table.Column<int>(type: "int", nullable: true),
                    EnglishWriting = table.Column<int>(type: "int", nullable: true),
                    EnrolledBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GuardianContact = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GuardianNRIC = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GuardianName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HasHealthCondition = table.Column<bool>(type: "bit", nullable: true),
                    HealthConditionDetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HealthDocumentFileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HomeNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HouseholdIncome = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ICCopyFileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IntakeMonth = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IntakeYear = table.Column<int>(type: "int", nullable: true),
                    LeaveQuota = table.Column<double>(type: "float", nullable: false),
                    MalayReading = table.Column<int>(type: "int", nullable: true),
                    MalaySpeaking = table.Column<int>(type: "int", nullable: true),
                    MalayWriting = table.Column<int>(type: "int", nullable: true),
                    MaritalStatus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Mobile = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NRIC = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Nationality = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OfficeRemarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OtherDocumentDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OtherDocumentFileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PersonalEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhotoFileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Position = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Postcode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Programme = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Race = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReceiptDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReceiptNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RegistrationSubmittedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Religion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ResultSheetFileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SKMClassId = table.Column<int>(type: "int", nullable: true),
                    SchoolLeavingCertFileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SponsorDetail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SponsoredAmountPerMonth = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Sponsorship = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    State = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    StatusRemarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StudentBadge = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StudentNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    WantsFinancialAssistance = table.Column<bool>(type: "bit", nullable: true)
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
                name: "DKMStudentQualifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DKMStudentId = table.Column<int>(type: "int", nullable: false),
                    Exam = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DKMStudentQualifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DKMStudentQualifications_DKMStudents_DKMStudentId",
                        column: x => x.DKMStudentId,
                        principalTable: "DKMStudents",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "DKMStudentSiblings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Age = table.Column<int>(type: "int", nullable: true),
                    DKMStudentId = table.Column<int>(type: "int", nullable: false),
                    MonthlyIncome = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Relationship = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolOrCompanyName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolOrOccupation = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DKMStudentSiblings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DKMStudentSiblings_DKMStudents_DKMStudentId",
                        column: x => x.DKMStudentId,
                        principalTable: "DKMStudents",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SKMStudentQualifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Exam = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SKMStudentId = table.Column<int>(type: "int", nullable: false),
                    SchoolName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SKMStudentQualifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SKMStudentQualifications_SKMStudents_SKMStudentId",
                        column: x => x.SKMStudentId,
                        principalTable: "SKMStudents",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SKMStudentSiblings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Age = table.Column<int>(type: "int", nullable: true),
                    MonthlyIncome = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Relationship = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SKMStudentId = table.Column<int>(type: "int", nullable: false),
                    SchoolOrCompanyName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolOrOccupation = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SKMStudentSiblings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SKMStudentSiblings_SKMStudents_SKMStudentId",
                        column: x => x.SKMStudentId,
                        principalTable: "SKMStudents",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_DKMStudentQualifications_DKMStudentId",
                table: "DKMStudentQualifications",
                column: "DKMStudentId");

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
                name: "IX_DKMStudentSiblings_DKMStudentId",
                table: "DKMStudentSiblings",
                column: "DKMStudentId");

            migrationBuilder.CreateIndex(
                name: "IX_SKMStudentQualifications_SKMStudentId",
                table: "SKMStudentQualifications",
                column: "SKMStudentId");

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

            migrationBuilder.CreateIndex(
                name: "IX_SKMStudentSiblings_SKMStudentId",
                table: "SKMStudentSiblings",
                column: "SKMStudentId");
        }
    }
}
