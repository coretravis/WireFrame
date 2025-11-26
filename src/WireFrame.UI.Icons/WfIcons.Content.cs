namespace WireFrame.UI.Icons;

public static partial class WfIcons
{
    /// <summary>
    /// Content & Editing icons
    /// </summary>
    public static class Content
    {
        public static string Bold(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M6 4h8a4 4 0 0 1 4 4 4 4 0 0 1-4 4H6z""/><path d=""M6 12h9a4 4 0 0 1 4 4 4 4 0 0 1-4 4H6z""/>", color, size);

        public static string Italic(string? color = null, int size = 24) => CreateSvg(
            @"<line x1=""19"" y1=""4"" x2=""10"" y2=""4""/><line x1=""14"" y1=""20"" x2=""5"" y2=""20""/><line x1=""15"" y1=""4"" x2=""9"" y2=""20""/>", color, size);

        public static string Underline(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M6 3v7a6 6 0 0 0 6 6 6 6 0 0 0 6-6V3""/><line x1=""4"" y1=""21"" x2=""20"" y2=""21""/>", color, size);

        public static string Strikethrough(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M16 4H9a3 3 0 0 0-2.83 4""/><path d=""M14 12a4 4 0 0 1 0 8H6""/><line x1=""4"" y1=""12"" x2=""20"" y2=""12""/>", color, size);

        public static string AlignLeft(string? color = null, int size = 24) => CreateSvg(
            @"<line x1=""17"" y1=""10"" x2=""3"" y2=""10""/><line x1=""21"" y1=""6"" x2=""3"" y2=""6""/><line x1=""21"" y1=""14"" x2=""3"" y2=""14""/><line x1=""17"" y1=""18"" x2=""3"" y2=""18""/>", color, size);

        public static string AlignCenter(string? color = null, int size = 24) => CreateSvg(
            @"<line x1=""18"" y1=""10"" x2=""6"" y2=""10""/><line x1=""21"" y1=""6"" x2=""3"" y2=""6""/><line x1=""21"" y1=""14"" x2=""3"" y2=""14""/><line x1=""18"" y1=""18"" x2=""6"" y2=""18""/>", color, size);

        public static string AlignRight(string? color = null, int size = 24) => CreateSvg(
            @"<line x1=""21"" y1=""10"" x2=""7"" y2=""10""/><line x1=""21"" y1=""6"" x2=""3"" y2=""6""/><line x1=""21"" y1=""14"" x2=""3"" y2=""14""/><line x1=""21"" y1=""18"" x2=""7"" y2=""18""/>", color, size);

        public static string AlignJustify(string? color = null, int size = 24) => CreateSvg(
            @"<line x1=""21"" y1=""10"" x2=""3"" y2=""10""/><line x1=""21"" y1=""6"" x2=""3"" y2=""6""/><line x1=""21"" y1=""14"" x2=""3"" y2=""14""/><line x1=""21"" y1=""18"" x2=""3"" y2=""18""/>", color, size);

        public static string OrderedList(string? color = null, int size = 24) => CreateSvg(
            @"<line x1=""10"" y1=""6"" x2=""21"" y2=""6""/><line x1=""10"" y1=""12"" x2=""21"" y2=""12""/><line x1=""10"" y1=""18"" x2=""21"" y2=""18""/><path d=""M4 6h1v4""/><path d=""M4 10h2""/><path d=""M6 18H4c0-1 2-2 2-3s-1-1.5-2-1""/>", color, size);

        public static string UnorderedList(string? color = null, int size = 24) => CreateSvg(
            @"<line x1=""8"" y1=""6"" x2=""21"" y2=""6""/><line x1=""8"" y1=""12"" x2=""21"" y2=""12""/><line x1=""8"" y1=""18"" x2=""21"" y2=""18""/><line x1=""3"" y1=""6"" x2=""3.01"" y2=""6""/><line x1=""3"" y1=""12"" x2=""3.01"" y2=""12""/><line x1=""3"" y1=""18"" x2=""3.01"" y2=""18""/>", color, size);

        public static string IndentIncrease(string? color = null, int size = 24) => CreateSvg(
            @"<polyline points=""3 8 7 12 3 16""/><line x1=""21"" y1=""12"" x2=""11"" y2=""12""/><line x1=""21"" y1=""6"" x2=""11"" y2=""6""/><line x1=""21"" y1=""18"" x2=""11"" y2=""18""/>", color, size);

        public static string IndentDecrease(string? color = null, int size = 24) => CreateSvg(
            @"<polyline points=""7 8 3 12 7 16""/><line x1=""21"" y1=""12"" x2=""11"" y2=""12""/><line x1=""21"" y1=""6"" x2=""11"" y2=""6""/><line x1=""21"" y1=""18"" x2=""11"" y2=""18""/>", color, size);

        public static string CodeBlock(string? color = null, int size = 24) => CreateSvg(
            @"<polyline points=""16 18 22 12 16 6""/><polyline points=""8 6 2 12 8 18""/>", color, size);

        public static string Blockquote(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M3 21c3 0 7-1 7-8V5c0-1.25-.756-2.017-2-2H4c-1.25 0-2 .75-2 1.972V11c0 1.25.75 2 2 2 1 0 1 0 1 1v1c0 1-1 2-2 2s-1 .008-1 1.031V20c0 1 0 1 1 1z""/><path d=""M15 21c3 0 7-1 7-8V5c0-1.25-.757-2.017-2-2h-4c-1.25 0-2 .75-2 1.972V11c0 1.25.75 2 2 2h.75c0 2.25.25 4-2.75 4v3c0 1 0 1 1 1z""/>", color, size);

        public static string Link(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M10 13a5 5 0 0 0 7.54.54l3-3a5 5 0 0 0-7.07-7.07l-1.72 1.71""/><path d=""M14 11a5 5 0 0 0-7.54-.54l-3 3a5 5 0 0 0 7.07 7.07l1.71-1.71""/>", color, size);

        public static string Unlink(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M18.84 12.25l1.72-1.71h-.02a5.004 5.004 0 0 0-.12-7.07 5.006 5.006 0 0 0-6.95 0l-1.72 1.71""/><path d=""M5.17 11.75l-1.71 1.71a5.004 5.004 0 0 0 .12 7.07 5.006 5.006 0 0 0 6.95 0l1.71-1.71""/><line x1=""8"" y1=""2"" x2=""8"" y2=""5""/><line x1=""2"" y1=""8"" x2=""5"" y2=""8""/><line x1=""16"" y1=""19"" x2=""16"" y2=""22""/><line x1=""19"" y1=""16"" x2=""22"" y2=""16""/>", color, size);

        public static string Image(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""3"" y=""3"" width=""18"" height=""18"" rx=""2"" ry=""2""/><circle cx=""8.5"" cy=""8.5"" r=""1.5""/><polyline points=""21 15 16 10 5 21""/>", color, size);

        public static string Video(string? color = null, int size = 24) => CreateSvg(
            @"<polygon points=""23 7 16 12 23 17 23 7""/><rect x=""1"" y=""5"" width=""15"" height=""14"" rx=""2"" ry=""2""/>", color, size);

        public static string Table(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M9 3H5a2 2 0 0 0-2 2v4m6-6h10a2 2 0 0 1 2 2v4M9 3v18m0 0h10a2 2 0 0 0 2-2V9M9 21H5a2 2 0 0 1-2-2V9m0 0h18""/>", color, size);

        public static string Formula(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z""/><polyline points=""14 2 14 8 20 8""/><line x1=""9"" y1=""15"" x2=""15"" y2=""15""/><path d=""M12 12v6""/>", color, size);

        public static string Spellcheck(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""m6 16 6-12 6 12""/><path d=""M8 12h8""/><path d=""m16 20 2 2 4-4""/>", color, size);

        public static string Translate(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""m5 8 6 6""/><path d=""m4 14 6-6 2-3""/><path d=""M2 5h12""/><path d=""M7 2h1""/><path d=""m22 22-5-10-5 10""/><path d=""M14 18h6""/>", color, size);
    }
}
