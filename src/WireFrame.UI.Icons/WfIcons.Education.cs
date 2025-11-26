namespace WireFrame.UI.Icons;

public static partial class WfIcons
{
    /// <summary>
    /// Education, Science & Research icons
    /// </summary>
    public static class Education
    {
        public static string Book(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M4 19.5A2.5 2.5 0 0 1 6.5 17H20""/><path d=""M6.5 2H20v20H6.5A2.5 2.5 0 0 1 4 19.5v-15A2.5 2.5 0 0 1 6.5 2z""/>", color, size);

        public static string Books(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M4 19.5A2.5 2.5 0 0 1 6.5 17H20M6.5 2H20v20H6.5A2.5 2.5 0 0 1 4 19.5v-15A2.5 2.5 0 0 1 6.5 2z""/><path d=""M18 2v20""/><path d=""M12 2v20""/>", color, size);

        public static string GraduationCap(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M22 10v6M2 10l10-5 10 5-10 5z""/><path d=""M6 12v5c3 3 9 3 12 0v-5""/>", color, size);

        public static string School(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M3 21h18M5 21V7l7-4 7 4v14M9 9h6M9 13h6M9 17h6""/>", color, size);

        public static string Chalkboard(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""3"" y=""4"" width=""18"" height=""12"" rx=""1""/><path d=""M7 20h10M12 16v4""/>", color, size);

        public static string Teacher(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""8"" r=""5""/><path d=""M20 21a8 8 0 0 0-16 0M16 11l-4 4-4-4""/>", color, size);

        public static string Microscope(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M6 18h8M3 22h18M14 22a7 7 0 1 0 0-14h-1""/><path d=""M9 14h2M9 12a2 2 0 0 1-2-2V6h6v4a2 2 0 0 1-2 2Z""/><path d=""M12 6V3a1 1 0 0 0-1-1H9a1 1 0 0 0-1 1v3""/>", color, size);

        public static string Flask(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M10 2v7.31a2 2 0 0 0 .584 1.414L17 17.31V20a2 2 0 0 1-2 2H9a2 2 0 0 1-2-2v-2.69l6.416-6.496A2 2 0 0 0 14 9.31V2M7 2h10""/>", color, size);

        public static string Atom(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""12"" r=""1""/><path d=""M20.2 20.2c2.04-2.03.02-7.36-4.5-11.9-4.54-4.52-9.87-6.54-11.9-4.5-2.04 2.03-.02 7.36 4.5 11.9 4.54 4.52 9.87 6.54 11.9 4.5Z""/><path d=""M15.7 15.7c4.52-4.54 6.54-9.87 4.5-11.9-2.03-2.04-7.36-.02-11.9 4.5-4.52 4.54-6.54 9.87-4.5 11.9 2.03 2.04 7.36.02 11.9-4.5Z""/>", color, size);

        public static string Telescope(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""m10.065 12.493-6.18 1.318a.934.934 0 0 1-1.108-.702l-.537-2.15a1.07 1.07 0 0 1 .691-1.265l13.504-4.44""/><path d=""m13.56 11.747 4.332-.924M16 21l-3.105-6.21M22 8 9.5 13.5l-3.105-6.21""/>", color, size);

        public static string Research(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""11"" cy=""11"" r=""8""/><path d=""m21 21-4.35-4.35M11 8v6M8 11h6""/>", color, size);

        public static string Thesis(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z""/><polyline points=""14 2 14 8 20 8""/><line x1=""9"" y1=""13"" x2=""15"" y2=""13""/><line x1=""9"" y1=""17"" x2=""15"" y2=""17""/><line x1=""12"" y1=""13"" x2=""12"" y2=""17""/>", color, size);

        public static string Certificate(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""3"" y=""3"" width=""18"" height=""13"" rx=""2""/><path d=""M9 21v-6l3-2 3 2v6""/>", color, size);

        public static string Library(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M4 19.5A2.5 2.5 0 0 1 6.5 17H20M6.5 2H20v20H6.5A2.5 2.5 0 0 1 4 19.5v-15A2.5 2.5 0 0 1 6.5 2z""/><path d=""M12 2v20M8 7h.01M8 11h.01M16 7h.01M16 11h.01""/>", color, size);

        public static string Lecture(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""3"" y=""4"" width=""18"" height=""12"" rx=""1""/><path d=""M7 20h10M12 16v4M8 8h8M8 12h8""/>", color, size);
    }
}
