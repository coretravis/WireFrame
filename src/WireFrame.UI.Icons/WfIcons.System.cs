namespace WireFrame.UI.Icons;

public static partial class WfIcons
{
    /// <summary>
    /// System & Status icons
    /// </summary>
    public static class System
    {
        public static string Info(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""12"" r=""10""/><line x1=""12"" y1=""16"" x2=""12"" y2=""12""/><line x1=""12"" y1=""8"" x2=""12.01"" y2=""8""/>", color, size);

        public static string InfoCircle(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""12"" r=""10""/><line x1=""12"" y1=""16"" x2=""12"" y2=""12""/><line x1=""12"" y1=""8"" x2=""12.01"" y2=""8""/>", color, size);

        public static string Success(string? color = null, int size = 24) => CreateSvg(
            @"<polyline points=""20 6 9 17 4 12""/>", color, size);

        public static string CheckCircle(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M22 11.08V12a10 10 0 1 1-5.93-9.14""/><polyline points=""22 4 12 14.01 9 11.01""/>", color, size);

        public static string Error(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""12"" r=""10""/><line x1=""15"" y1=""9"" x2=""9"" y2=""15""/><line x1=""9"" y1=""9"" x2=""15"" y2=""15""/>", color, size);

        public static string XCircle(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""12"" r=""10""/><line x1=""15"" y1=""9"" x2=""9"" y2=""15""/><line x1=""9"" y1=""9"" x2=""15"" y2=""15""/>", color, size);

        public static string Warning(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""m21.73 18-8-14a2 2 0 0 0-3.48 0l-8 14A2 2 0 0 0 4 21h16a2 2 0 0 0 1.73-3Z""/><line x1=""12"" y1=""9"" x2=""12"" y2=""13""/><line x1=""12"" y1=""17"" x2=""12.01"" y2=""17""/>", color, size);

        public static string Alert(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""m21.73 18-8-14a2 2 0 0 0-3.48 0l-8 14A2 2 0 0 0 4 21h16a2 2 0 0 0 1.73-3Z""/><line x1=""12"" y1=""9"" x2=""12"" y2=""13""/><line x1=""12"" y1=""17"" x2=""12.01"" y2=""17""/>", color, size);

        public static string Bell(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M18 8A6 6 0 0 0 6 8c0 7-3 9-3 9h18s-3-2-3-9""/><path d=""M13.73 21a2 2 0 0 1-3.46 0""/>", color, size);

        public static string BellOff(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M6.26 6.26A5.86 5.86 0 0 0 6 8c0 7-3 9-3 9h14""/><path d=""M18.73 3.73A6 6 0 0 1 18 8c0 7 3 9 3 9""/><path d=""M13.73 21a2 2 0 0 1-3.46 0""/><line x1=""1"" y1=""1"" x2=""23"" y2=""23""/>", color, size);

        public static string NotificationDot(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""18"" cy=""6"" r=""3"" fill=""currentColor""/><path d=""M18 8A6 6 0 0 0 6 8c0 7-3 9-3 9h18s-3-2-3-9""/><path d=""M13.73 21a2 2 0 0 1-3.46 0""/>", color, size);

        public static string Badge(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M3.85 8.62a4 4 0 0 1 4.78-4.77 4 4 0 0 1 6.74 0 4 4 0 0 1 4.78 4.78 4 4 0 0 1 0 6.74 4 4 0 0 1-4.77 4.78 4 4 0 0 1-6.75 0 4 4 0 0 1-4.78-4.77 4 4 0 0 1 0-6.76Z""/>", color, size);

        public static string Toast(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""2"" y=""6"" width=""20"" height=""12"" rx=""2""/><path d=""M12 12h.01""/>", color, size);

        public static string ToastClose(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""2"" y=""6"" width=""20"" height=""12"" rx=""2""/><line x1=""9"" y1=""9"" x2=""15"" y2=""15""/><line x1=""15"" y1=""9"" x2=""9"" y2=""15""/>", color, size);

        public static string Unread(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""19"" cy=""5"" r=""3"" fill=""currentColor""/><path d=""M4 4h16c1.1 0 2 .9 2 2v12c0 1.1-.9 2-2 2H4c-1.1 0-2-.9-2-2V6c0-1.1.9-2 2-2z""/><polyline points=""22,6 12,13 2,6""/>", color, size);

        public static string Read(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M4 4h16c1.1 0 2 .9 2 2v12c0 1.1-.9 2-2 2H4c-1.1 0-2-.9-2-2V6c0-1.1.9-2 2-2z""/><polyline points=""22,6 12,13 2,6""/><polyline points=""7 11 10 14 15 9""/>", color, size);
    }
}
