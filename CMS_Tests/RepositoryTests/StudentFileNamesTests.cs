using CMS_Business.Services;
using CMS_DataAccess;

namespace CMS_UnitTests.RepositoryTests
{
    // The names of the files SKM / DKM students upload on the registration form and with a leave application.
    public class StudentFileNamesTests
    {
        [Theory]
        [InlineData("Abu bin Bakar", "ABU_BIN_BAKAR")]
        [InlineData("  Muthu a/l Ramasamy ", "MUTHU_A_L_RAMASAMY")]
        [InlineData("Nur 'Aina-Sofea", "NUR_AINA_SOFEA")]
        [InlineData("", "STUDENT")]
        [InlineData(null, "STUDENT")]
        public void NamePart_IsTheNameInCapitalsJoinedByUnderscores(string? name, string expected)
        {
            StudentFileNames.NamePart(name).Should().Be(expected);
        }

        [Fact]
        public void RegistrationDocument_IsTheDocumentThenTheStudent()
        {
            using (new AssertionScope())
            {
                StudentFileNames.RegistrationDocument(StudentFileNames.Prefix_IC, "Abu bin Bakar", ".PDF").Should().Be("IC_ABU_BIN_BAKAR.pdf");
                StudentFileNames.RegistrationDocument(StudentFileNames.Prefix_SchoolLeavingCert, "Abu bin Bakar", ".jpg")
                    .Should().Be("Sijil_berhenti_sekolah_ABU_BIN_BAKAR.jpg");
            }
        }

        [Fact]
        public void LeaveDocument_IsTheLeaveTypeThenTheDateThenTheStudent()
        {
            var day = new DateTime(2026, 10, 31);
            using (new AssertionScope())
            {
                StudentFileNames.LeaveDocument(SKMConstants.LeaveType_Regular, new[] { day, day }, "Abu bin Bakar", ".pdf")
                    .Should().Be("RL_31-10-2026_ABU_BIN_BAKAR.pdf");
                StudentFileNames.LeaveDocument(DKMConstants.LeaveType_Medical, new[] { day }, "Abu bin Bakar", ".png")
                    .Should().Be("MC_31-10-2026_ABU_BIN_BAKAR.png");
                StudentFileNames.LeaveDocument(SKMConstants.LeaveType_Medical, new[] { day, day.AddDays(-1) }, "Abu bin Bakar", ".pdf")
                    .Should().Be("MC_30-10-2026_to_31-10-2026_ABU_BIN_BAKAR.pdf");
            }
        }

        [Fact]
        public void AttendanceLetter_IsTheTitleThenTheDateThenTheStudent()
        {
            var sent = new DateTime(2026, 10, 27, 15, 30, 0);

            using (new AssertionScope())
            {
                StudentFileNames.AttendanceLetter(SKMConstants.WarningLetterTitle(SKMConstants.WarningLetter_R1), sent, "Abu bin Bakar")
                    .Should().Be("First_Reminder_27-10-2026_ABU_BIN_BAKAR.pdf");
                StudentFileNames.AttendanceLetter(DKMConstants.WarningLetterTitle(DKMConstants.WarningLetter_FW), sent, "Abu bin Bakar")
                    .Should().Be("Final_Warning_27-10-2026_ABU_BIN_BAKAR.pdf");
                StudentFileNames.AttendanceLetter(null, sent, null).Should().Be("Letter_27-10-2026_STUDENT.pdf");
            }
        }

        // Blob names stay unique (the container is flat and uploads overwrite) and end with the readable name.
        [Fact]
        public void BlobName_IsUniqueAndShowsAsItsReadableName_WhileAnOlderFileShowsTheFallback()
        {
            var first = StudentFileNames.BlobName("skm_reg/abc", "IC_ABU_BIN_BAKAR.pdf");
            var second = StudentFileNames.BlobName("skm_reg/abc", "IC_ABU_BIN_BAKAR.pdf");

            using (new AssertionScope())
            {
                first.Should().NotBe(second);
                first.Should().StartWith("skm_reg/abc/").And.EndWith("/IC_ABU_BIN_BAKAR.pdf");
                StudentFileNames.DisplayName(first).Should().Be("IC_ABU_BIN_BAKAR.pdf");
                StudentFileNames.DisplayName("skm_reg_0a1b_ic_9f8e.pdf", "IC_ABU_BIN_BAKAR.pdf").Should().Be("IC_ABU_BIN_BAKAR.pdf");
                StudentFileNames.ExtensionOf("skm_reg_0a1b_ic_9f8e.PDF").Should().Be(".pdf");
                StudentFileNames.DisplayName(null).Should().BeEmpty();
            }
        }
    }
}
