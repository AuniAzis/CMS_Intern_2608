using CMS_Business.Services;

namespace CMS_UnitTests.RepositoryTests
{
    // Sending an SKM / DKM registration form back for correction: what the registry asks to correct, kept as lines of
    // StatusRemarks, and found again under each section of the student's form.
    public class SKMDKMRegistrationCorrectionsTests
    {
        [Fact]
        public void Compose_GivesOneLinePerSectionInTheFormsOrder_ThenTheGeneralRemark()
        {
            var remarks = SKMDKMRegistrationCorrections.Compose(new Dictionary<string, string?>
            {
                ["Section 4"] = "The contact number is missing a digit.",
                ["Section 1"] = "The IC number doesn't match\nthe IC copy.",
                ["Section 2"] = "   ",                                    // ticked but blank: left out
                ["Section 99"] = "Not a section of the form."
            }, "Please also bring the original IC.");

            remarks.Should().Be(
                "Section 1 | Personal Information: The IC number doesn't match the IC copy.\n" +
                "Section 4 | Emergency Contact: The contact number is missing a digit.\n" +
                "Please also bring the original IC.");
        }

        [Fact]
        public void Compose_IsEmptyWhenThereIsNothingToSend()
        {
            SKMDKMRegistrationCorrections.Compose(new Dictionary<string, string?>(), "  ").Should().BeEmpty();
        }

        [Fact]
        public void NoteFor_FindsEachSectionsNote_AndNothingForTheOthers()
        {
            var remarks = SKMDKMRegistrationCorrections.Compose(new Dictionary<string, string?>
            {
                [SKMDKMRegistrationCorrections.Key_Documents] = "The photo is blurry.",
                ["Section 1"] = "Wrong date of birth."
            }, "General remark.");

            using (new AssertionScope())
            {
                SKMDKMRegistrationCorrections.NoteFor(remarks, SKMDKMRegistrationCorrections.Key_Documents).Should().Be("The photo is blurry.");
                SKMDKMRegistrationCorrections.NoteFor(remarks, "Section 1").Should().Be("Wrong date of birth.");
                SKMDKMRegistrationCorrections.NoteFor(remarks, "Section 2").Should().BeNull();
                SKMDKMRegistrationCorrections.NoteFor(null, "Section 1").Should().BeNull();
                SKMDKMRegistrationCorrections.Lines(remarks).Should().HaveCount(3);
            }
        }

        [Fact]
        public void AnOlderOneLineReason_IsOneGeneralLine()
        {
            using (new AssertionScope())
            {
                SKMDKMRegistrationCorrections.Lines("Wrong IC copy").Should().Equal("Wrong IC copy");
                SKMDKMRegistrationCorrections.NoteFor("Wrong IC copy", "Section 1").Should().BeNull();
            }
        }
    }
}
