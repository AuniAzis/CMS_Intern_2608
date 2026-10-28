namespace CMSWeb_Server.Helper
{
    // Screen widths for a grid column's HideAtMedia: the column shows only while its media query matches, so a list keeps
    // its main columns on a phone and adds the others as the screen widens. The sidebar takes 250px from 641px up
    // (MainLayout.razor.css), so a grid has about 330px on a phone, 460px at Tablet, 690px at Laptop, 890px at Desktop,
    // 1090px at Wide and 1290px at Widest.
    public static class GridMedia
    {
        public const string Tablet = "(min-width: 768px)";
        public const string Laptop = "(min-width: 992px)";
        public const string Desktop = "(min-width: 1200px)";
        public const string Wide = "(min-width: 1400px)";
        public const string Widest = "(min-width: 1600px)";

        // Below Desktop: for the compact icon-only buttons that replace the labelled ones on smaller screens.
        public const string BelowDesktop = "(max-width: 1199.98px)";
    }
}
