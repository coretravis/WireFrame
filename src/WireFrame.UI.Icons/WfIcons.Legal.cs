namespace WireFrame.UI.Icons;

public static partial class WfIcons
{
    /// <summary>
    /// Legal, Documents & Administration icons
    /// </summary>
    public static class Legal
    {
        public static string Document(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z""/><polyline points=""14 2 14 8 20 8""/><line x1=""16"" y1=""13"" x2=""8"" y2=""13""/><line x1=""16"" y1=""17"" x2=""8"" y2=""17""/><polyline points=""10 9 9 9 8 9""/>", color, size);

        public static string Contract(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z""/><polyline points=""14 2 14 8 20 8""/><path d=""M9 13h6M9 17h6M9 10h1""/>", color, size);

        public static string Signature(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M3 17c3.333-3.333 5-5 7-5M21 17c-3.333-3.333-5-5-7-5M7 17l-4 4M17 17l4 4M3 21h18""/>", color, size);

        public static string Stamp(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""5"" y=""2"" width=""14"" height=""8"" rx=""1""/><path d=""M5 10v3a3 3 0 0 0 3 3h8a3 3 0 0 0 3-3v-3M3 16h18M7 20h10""/>", color, size);

        public static string Gavel(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""m14 13-7.5 7.5c-.83.83-2.17.83-3 0 0 0 0 0 0 0a2.12 2.12 0 0 1 0-3L11 10M16 16l6-6M8 8l6-6M9 7 4 2M15 11l7-7""/>", color, size);

        public static string Scales(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M12 3v18M3 8l4-4 4 4M17 8l4-4 4 4""/><path d=""M3 8c0 3 2 5 4 5s4-2 4-5M17 8c0 3 2 5 4 5s4-2 4-5""/>", color, size);

        public static string LegalLaw(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""3"" y=""3"" width=""18"" height=""18"" rx=""2""/><path d=""M8 8h8M8 12h8M8 16h4""/>", color, size);

        public static string Notary(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""12"" r=""10""/><path d=""M12 6v6l4 2""/><path d=""M12 16v2""/>", color, size);

        public static string Clipboard(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""8"" y=""2"" width=""8"" height=""4"" rx=""1"" ry=""1""/><path d=""M16 4h2a2 2 0 0 1 2 2v14a2 2 0 0 1-2 2H6a2 2 0 0 1-2-2V6a2 2 0 0 1 2-2h2""/>", color, size);

        public static string Checklist(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""8"" y=""2"" width=""8"" height=""4"" rx=""1"" ry=""1""/><path d=""M16 4h2a2 2 0 0 1 2 2v14a2 2 0 0 1-2 2H6a2 2 0 0 1-2-2V6a2 2 0 0 1 2-2h2""/><path d=""M9 12l2 2 4-4M9 16h6""/>", color, size);

        public static string Policy(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z""/><polyline points=""14 2 14 8 20 8""/><path d=""M12 11v6M9 14h6""/>", color, size);

        public static string Terms(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z""/><polyline points=""14 2 14 8 20 8""/><line x1=""9"" y1=""15"" x2=""15"" y2=""15""/>", color, size);

        public static string PrivacyPolicy(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z""/><polyline points=""14 2 14 8 20 8""/><path d=""M12 11a2 2 0 1 0 0 4 2 2 0 0 0 0-4z""/><path d=""M14 16v1a2 2 0 0 1-4 0v-1""/>", color, size);

        public static string Compliance(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z""/><polyline points=""14 2 14 8 20 8""/><path d=""M9 13l2 2 4-4""/>", color, size);

        public static string License(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""3"" y=""3"" width=""18"" height=""18"" rx=""2""/><path d=""M7 7h10M7 12h10M7 17h7""/>", color, size);

        public static string Certificate(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""3"" y=""3"" width=""18"" height=""13"" rx=""2""/><path d=""M9 21v-6l3-2 3 2v6""/>", color, size);

        public static string Nda(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z""/><polyline points=""14 2 14 8 20 8""/><path d=""M12 11v6M9 14l3-3 3 3""/>", color, size);
    }
}
