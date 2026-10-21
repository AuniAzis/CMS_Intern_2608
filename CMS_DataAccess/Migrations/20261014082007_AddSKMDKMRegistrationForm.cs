using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class AddSKMDKMRegistrationForm : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ChineseReading",
                table: "SKMStudents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ChineseSpeaking",
                table: "SKMStudents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ChineseWriting",
                table: "SKMStudents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CounselledBy",
                table: "SKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CounselledDate",
                table: "SKMStudents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Country",
                table: "SKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeclarationDate",
                table: "SKMStudents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmergencyAddress",
                table: "SKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmergencyCountry",
                table: "SKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmergencyNRIC",
                table: "SKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmergencyOccupation",
                table: "SKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmergencyPostcode",
                table: "SKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmergencyState",
                table: "SKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmergencyTitle",
                table: "SKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EnglishReading",
                table: "SKMStudents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EnglishSpeaking",
                table: "SKMStudents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EnglishWriting",
                table: "SKMStudents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EnrolledBy",
                table: "SKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GuardianContact",
                table: "SKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GuardianNRIC",
                table: "SKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GuardianName",
                table: "SKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "HasHealthCondition",
                table: "SKMStudents",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HealthConditionDetails",
                table: "SKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HealthDocumentFileName",
                table: "SKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HomeNo",
                table: "SKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HouseholdIncome",
                table: "SKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ICCopyFileName",
                table: "SKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MalayReading",
                table: "SKMStudents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MalaySpeaking",
                table: "SKMStudents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MalayWriting",
                table: "SKMStudents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MaritalStatus",
                table: "SKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OfficeRemarks",
                table: "SKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OtherDocumentDescription",
                table: "SKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OtherDocumentFileName",
                table: "SKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhotoFileName",
                table: "SKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReceiptDate",
                table: "SKMStudents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReceiptNo",
                table: "SKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RegistrationSubmittedDate",
                table: "SKMStudents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResultSheetFileName",
                table: "SKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SchoolLeavingCertFileName",
                table: "SKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "SponsoredAmountPerMonth",
                table: "SKMStudents",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "WantsFinancialAssistance",
                table: "SKMStudents",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ChineseReading",
                table: "DKMStudents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ChineseSpeaking",
                table: "DKMStudents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ChineseWriting",
                table: "DKMStudents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CounselledBy",
                table: "DKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CounselledDate",
                table: "DKMStudents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Country",
                table: "DKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeclarationDate",
                table: "DKMStudents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmergencyAddress",
                table: "DKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmergencyCountry",
                table: "DKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmergencyNRIC",
                table: "DKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmergencyOccupation",
                table: "DKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmergencyPostcode",
                table: "DKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmergencyState",
                table: "DKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmergencyTitle",
                table: "DKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EnglishReading",
                table: "DKMStudents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EnglishSpeaking",
                table: "DKMStudents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EnglishWriting",
                table: "DKMStudents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EnrolledBy",
                table: "DKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GuardianContact",
                table: "DKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GuardianNRIC",
                table: "DKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GuardianName",
                table: "DKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "HasHealthCondition",
                table: "DKMStudents",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HealthConditionDetails",
                table: "DKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HealthDocumentFileName",
                table: "DKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HomeNo",
                table: "DKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HouseholdIncome",
                table: "DKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ICCopyFileName",
                table: "DKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MalayReading",
                table: "DKMStudents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MalaySpeaking",
                table: "DKMStudents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MalayWriting",
                table: "DKMStudents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MaritalStatus",
                table: "DKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OfficeRemarks",
                table: "DKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OtherDocumentDescription",
                table: "DKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OtherDocumentFileName",
                table: "DKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhotoFileName",
                table: "DKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReceiptDate",
                table: "DKMStudents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReceiptNo",
                table: "DKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RegistrationSubmittedDate",
                table: "DKMStudents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResultSheetFileName",
                table: "DKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SKML3CertFileName",
                table: "DKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SchoolLeavingCertFileName",
                table: "DKMStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "SponsoredAmountPerMonth",
                table: "DKMStudents",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "WantsFinancialAssistance",
                table: "DKMStudents",
                type: "bit",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "DKMStudentQualifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DKMStudentId = table.Column<int>(type: "int", nullable: false),
                    SchoolName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Exam = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    DKMStudentId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Relationship = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Age = table.Column<int>(type: "int", nullable: true),
                    SchoolOrOccupation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolOrCompanyName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MonthlyIncome = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true)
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
                    SKMStudentId = table.Column<int>(type: "int", nullable: false),
                    SchoolName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Exam = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    SKMStudentId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Relationship = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Age = table.Column<int>(type: "int", nullable: true),
                    SchoolOrOccupation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolOrCompanyName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MonthlyIncome = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true)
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
                name: "IX_DKMStudentSiblings_DKMStudentId",
                table: "DKMStudentSiblings",
                column: "DKMStudentId");

            migrationBuilder.CreateIndex(
                name: "IX_SKMStudentQualifications_SKMStudentId",
                table: "SKMStudentQualifications",
                column: "SKMStudentId");

            migrationBuilder.CreateIndex(
                name: "IX_SKMStudentSiblings_SKMStudentId",
                table: "SKMStudentSiblings",
                column: "SKMStudentId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DKMStudentQualifications");

            migrationBuilder.DropTable(
                name: "DKMStudentSiblings");

            migrationBuilder.DropTable(
                name: "SKMStudentQualifications");

            migrationBuilder.DropTable(
                name: "SKMStudentSiblings");

            migrationBuilder.DropColumn(
                name: "ChineseReading",
                table: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "ChineseSpeaking",
                table: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "ChineseWriting",
                table: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "CounselledBy",
                table: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "CounselledDate",
                table: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "Country",
                table: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "DeclarationDate",
                table: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "EmergencyAddress",
                table: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "EmergencyCountry",
                table: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "EmergencyNRIC",
                table: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "EmergencyOccupation",
                table: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "EmergencyPostcode",
                table: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "EmergencyState",
                table: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "EmergencyTitle",
                table: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "EnglishReading",
                table: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "EnglishSpeaking",
                table: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "EnglishWriting",
                table: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "EnrolledBy",
                table: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "GuardianContact",
                table: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "GuardianNRIC",
                table: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "GuardianName",
                table: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "HasHealthCondition",
                table: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "HealthConditionDetails",
                table: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "HealthDocumentFileName",
                table: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "HomeNo",
                table: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "HouseholdIncome",
                table: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "ICCopyFileName",
                table: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "MalayReading",
                table: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "MalaySpeaking",
                table: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "MalayWriting",
                table: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "MaritalStatus",
                table: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "OfficeRemarks",
                table: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "OtherDocumentDescription",
                table: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "OtherDocumentFileName",
                table: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "PhotoFileName",
                table: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "ReceiptDate",
                table: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "ReceiptNo",
                table: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "RegistrationSubmittedDate",
                table: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "ResultSheetFileName",
                table: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "SchoolLeavingCertFileName",
                table: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "SponsoredAmountPerMonth",
                table: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "WantsFinancialAssistance",
                table: "SKMStudents");

            migrationBuilder.DropColumn(
                name: "ChineseReading",
                table: "DKMStudents");

            migrationBuilder.DropColumn(
                name: "ChineseSpeaking",
                table: "DKMStudents");

            migrationBuilder.DropColumn(
                name: "ChineseWriting",
                table: "DKMStudents");

            migrationBuilder.DropColumn(
                name: "CounselledBy",
                table: "DKMStudents");

            migrationBuilder.DropColumn(
                name: "CounselledDate",
                table: "DKMStudents");

            migrationBuilder.DropColumn(
                name: "Country",
                table: "DKMStudents");

            migrationBuilder.DropColumn(
                name: "DeclarationDate",
                table: "DKMStudents");

            migrationBuilder.DropColumn(
                name: "EmergencyAddress",
                table: "DKMStudents");

            migrationBuilder.DropColumn(
                name: "EmergencyCountry",
                table: "DKMStudents");

            migrationBuilder.DropColumn(
                name: "EmergencyNRIC",
                table: "DKMStudents");

            migrationBuilder.DropColumn(
                name: "EmergencyOccupation",
                table: "DKMStudents");

            migrationBuilder.DropColumn(
                name: "EmergencyPostcode",
                table: "DKMStudents");

            migrationBuilder.DropColumn(
                name: "EmergencyState",
                table: "DKMStudents");

            migrationBuilder.DropColumn(
                name: "EmergencyTitle",
                table: "DKMStudents");

            migrationBuilder.DropColumn(
                name: "EnglishReading",
                table: "DKMStudents");

            migrationBuilder.DropColumn(
                name: "EnglishSpeaking",
                table: "DKMStudents");

            migrationBuilder.DropColumn(
                name: "EnglishWriting",
                table: "DKMStudents");

            migrationBuilder.DropColumn(
                name: "EnrolledBy",
                table: "DKMStudents");

            migrationBuilder.DropColumn(
                name: "GuardianContact",
                table: "DKMStudents");

            migrationBuilder.DropColumn(
                name: "GuardianNRIC",
                table: "DKMStudents");

            migrationBuilder.DropColumn(
                name: "GuardianName",
                table: "DKMStudents");

            migrationBuilder.DropColumn(
                name: "HasHealthCondition",
                table: "DKMStudents");

            migrationBuilder.DropColumn(
                name: "HealthConditionDetails",
                table: "DKMStudents");

            migrationBuilder.DropColumn(
                name: "HealthDocumentFileName",
                table: "DKMStudents");

            migrationBuilder.DropColumn(
                name: "HomeNo",
                table: "DKMStudents");

            migrationBuilder.DropColumn(
                name: "HouseholdIncome",
                table: "DKMStudents");

            migrationBuilder.DropColumn(
                name: "ICCopyFileName",
                table: "DKMStudents");

            migrationBuilder.DropColumn(
                name: "MalayReading",
                table: "DKMStudents");

            migrationBuilder.DropColumn(
                name: "MalaySpeaking",
                table: "DKMStudents");

            migrationBuilder.DropColumn(
                name: "MalayWriting",
                table: "DKMStudents");

            migrationBuilder.DropColumn(
                name: "MaritalStatus",
                table: "DKMStudents");

            migrationBuilder.DropColumn(
                name: "OfficeRemarks",
                table: "DKMStudents");

            migrationBuilder.DropColumn(
                name: "OtherDocumentDescription",
                table: "DKMStudents");

            migrationBuilder.DropColumn(
                name: "OtherDocumentFileName",
                table: "DKMStudents");

            migrationBuilder.DropColumn(
                name: "PhotoFileName",
                table: "DKMStudents");

            migrationBuilder.DropColumn(
                name: "ReceiptDate",
                table: "DKMStudents");

            migrationBuilder.DropColumn(
                name: "ReceiptNo",
                table: "DKMStudents");

            migrationBuilder.DropColumn(
                name: "RegistrationSubmittedDate",
                table: "DKMStudents");

            migrationBuilder.DropColumn(
                name: "ResultSheetFileName",
                table: "DKMStudents");

            migrationBuilder.DropColumn(
                name: "SKML3CertFileName",
                table: "DKMStudents");

            migrationBuilder.DropColumn(
                name: "SchoolLeavingCertFileName",
                table: "DKMStudents");

            migrationBuilder.DropColumn(
                name: "SponsoredAmountPerMonth",
                table: "DKMStudents");

            migrationBuilder.DropColumn(
                name: "WantsFinancialAssistance",
                table: "DKMStudents");
        }
    }
}
