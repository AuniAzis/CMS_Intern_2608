using ClosedXML.Excel;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace CMSWeb_Server.Helper
{
    /// <summary>
    /// Opens an uploaded .xlsx with ClosedXML. A file saved by LibreOffice (and some other apps) writes cell notes without
    /// the text box ClosedXML 0.102 expects, so opening it fails with "Sequence contains no matching element", even when
    /// the file is the page's own template (its header cells have notes). The imports never read notes, so such a file is
    /// opened again from a copy without them. The uploaded bytes are not changed.
    /// </summary>
    public static class ExcelWorkbookReader
    {
        public static XLWorkbook Open(MemoryStream upload)
        {
            try
            {
                upload.Position = 0;
                return new XLWorkbook(upload);
            }
            catch (InvalidOperationException)
            {
                var copy = WithoutNotes(upload.ToArray());
                if (copy == null)
                {
                    throw;   // the file has no notes, so they aren't the problem
                }
                return new XLWorkbook(copy);
            }
        }

        // A copy of the file with every sheet's notes (comments and their VML drawings) removed, or null when it has none.
        private static MemoryStream? WithoutNotes(byte[] file)
        {
            var copy = new MemoryStream();
            copy.Write(file, 0, file.Length);
            var removed = false;
            using (var document = SpreadsheetDocument.Open(copy, true))
            {
                foreach (var sheetPart in document.WorkbookPart?.WorksheetParts ?? Enumerable.Empty<WorksheetPart>())
                {
                    if (sheetPart.WorksheetCommentsPart != null)
                    {
                        sheetPart.DeletePart(sheetPart.WorksheetCommentsPart);
                        removed = true;
                    }
                    foreach (var drawing in sheetPart.VmlDrawingParts.ToList())
                    {
                        sheetPart.DeletePart(drawing);
                        removed = true;
                    }
                    sheetPart.Worksheet.RemoveAllChildren<LegacyDrawing>();
                    sheetPart.Worksheet.RemoveAllChildren<LegacyDrawingHeaderFooter>();
                    sheetPart.Worksheet.Save();
                }
            }
            if (!removed)
            {
                return null;
            }
            copy.Position = 0;
            return copy;
        }
    }
}
