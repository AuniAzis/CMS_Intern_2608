using System;
using System.Collections.Generic;
using System.Linq;

namespace CMS_Business.Services
{
    // Sending an SKM / DKM registration form back to the student for correction (since 2026-11-04). The registry ticks the
    // parts of the form that are wrong and says what to correct in each. The notes are kept, one per line, in the
    // enrollment's StatusRemarks ("Section 1 | Personal Information: The IC number doesn't match the IC copy."), so the
    // student's form shows each note under its own section while emails and lists show the same text. A line without a
    // section is a general remark. The student's answers stay on the form, so they only correct what is listed.
    public static class SKMDKMRegistrationCorrections
    {
        public class Section
        {
            public Section(string key, string title)
            {
                Key = key;
                Title = title;
            }

            public string Key { get; }     // what the form passes to NoteFor: "Documents", "Section 1"...
            public string Title { get; }   // as the form's heading says it, and as the remark line starts
        }

        public const string Key_Documents = "Documents";

        // The parts of both registration forms (SKMRegistration / DKMRegistration) a student can be asked to correct.
        // Section 8 (Terms and Conditions) has nothing to fill in.
        public static readonly IReadOnlyList<Section> Sections = new List<Section>
        {
            new Section(Key_Documents, "Programme, Intake & Documents"),
            new Section("Section 1", "Section 1 | Personal Information"),
            new Section("Section 2", "Section 2 | Academic Qualifications"),
            new Section("Section 3", "Section 3 | Language Proficiency"),
            new Section("Section 4", "Section 4 | Emergency Contact"),
            new Section("Section 5", "Section 5 | Health Information"),
            new Section("Section 6", "Section 6 | Details of Siblings"),
            new Section("Section 7", "Section 7 | Details of Employed Company"),
            new Section("Section 9", "Section 9 | Declaration by Applicant (Parent / Guardian)")
        };

        /// <summary>
        /// The remark for StatusRemarks: one "Title: note" line per section with a note (in the form's order), then the
        /// general remark. Empty when there is nothing to send.
        /// </summary>
        public static string Compose(IReadOnlyDictionary<string, string?> notesBySectionKey, string? generalRemark)
        {
            var lines = Sections
                .Where(s => notesBySectionKey.TryGetValue(s.Key, out var note) && !string.IsNullOrWhiteSpace(note))
                .Select(s => $"{s.Title}: {OneLine(notesBySectionKey[s.Key])}")
                .ToList();
            if (!string.IsNullOrWhiteSpace(generalRemark))
            {
                lines.Add(OneLine(generalRemark));
            }
            return string.Join("\n", lines);
        }

        /// <summary>What the registry asked to correct in one part of the form, or null.</summary>
        public static string? NoteFor(string? remarks, string sectionKey)
        {
            var section = Sections.FirstOrDefault(s => s.Key == sectionKey);
            if (section == null)
            {
                return null;
            }
            var prefix = section.Title + ":";
            var notes = Lines(remarks)
                .Where(l => l.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                .Select(l => l.Substring(prefix.Length).Trim())
                .ToList();
            return notes.Any() ? string.Join(" ", notes) : null;
        }

        /// <summary>The remark's lines, for showing it as a list (an older one-line reason is one line).</summary>
        public static List<string> Lines(string? remarks) =>
            (remarks ?? string.Empty).Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0).ToList();

        private static string OneLine(string? text) =>
            string.Join(" ", (text ?? string.Empty).Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Select(l => l.Trim())).Trim();
    }
}
