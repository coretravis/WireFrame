namespace WireFrame.UI.Icons;

public static partial class WfIcons
{
    /// <summary>
    /// Time & Calendar icons
    /// </summary>
    public static class Time
    {
        public static string Calendar(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""3"" y=""4"" width=""18"" height=""18"" rx=""2"" ry=""2""/><line x1=""16"" y1=""2"" x2=""16"" y2=""6""/><line x1=""8"" y1=""2"" x2=""8"" y2=""6""/><line x1=""3"" y1=""10"" x2=""21"" y2=""10""/>", color, size);

        public static string CalendarCheck(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""3"" y=""4"" width=""18"" height=""18"" rx=""2"" ry=""2""/><line x1=""16"" y1=""2"" x2=""16"" y2=""6""/><line x1=""8"" y1=""2"" x2=""8"" y2=""6""/><line x1=""3"" y1=""10"" x2=""21"" y2=""10""/><polyline points=""9 16 11 18 15 14""/>", color, size);

        public static string CalendarAdd(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""3"" y=""4"" width=""18"" height=""18"" rx=""2"" ry=""2""/><line x1=""16"" y1=""2"" x2=""16"" y2=""6""/><line x1=""8"" y1=""2"" x2=""8"" y2=""6""/><line x1=""3"" y1=""10"" x2=""21"" y2=""10""/><line x1=""12"" y1=""14"" x2=""12"" y2=""18""/><line x1=""10"" y1=""16"" x2=""14"" y2=""16""/>", color, size);

        public static string DateRange(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""3"" y=""4"" width=""18"" height=""18"" rx=""2"" ry=""2""/><line x1=""16"" y1=""2"" x2=""16"" y2=""6""/><line x1=""8"" y1=""2"" x2=""8"" y2=""6""/><line x1=""3"" y1=""10"" x2=""21"" y2=""10""/><line x1=""8"" y1=""14"" x2=""16"" y2=""14""/><line x1=""8"" y1=""18"" x2=""12"" y2=""18""/>", color, size);

        public static string Event(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""3"" y=""4"" width=""18"" height=""18"" rx=""2"" ry=""2""/><line x1=""16"" y1=""2"" x2=""16"" y2=""6""/><line x1=""8"" y1=""2"" x2=""8"" y2=""6""/><line x1=""3"" y1=""10"" x2=""21"" y2=""10""/><circle cx=""12"" cy=""16"" r=""2""/>", color, size);

        public static string Clock(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""12"" r=""10""/><polyline points=""12 6 12 12 16 14""/>", color, size);

        public static string Alarm(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""13"" r=""8""/><path d=""M5 3 2 6""/><path d=""m22 6-3-3""/><path d=""M6.38 18.7 4 21""/><path d=""M17.64 18.67 20 21""/><path d=""M12 10v3l2 1""/>", color, size);

        public static string Timer(string? color = null, int size = 24) => CreateSvg(
            @"<line x1=""10"" y1=""2"" x2=""14"" y2=""2""/><line x1=""12"" y1=""14"" x2=""15"" y2=""11""/><circle cx=""12"" cy=""14"" r=""8""/>", color, size);

        public static string Stopwatch(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""13"" r=""8""/><path d=""M12 9v4l2 2""/><path d=""m5 3 14 0""/><path d=""m9 1 6 0""/><path d=""m9 1 6 0""/>", color, size);

        public static string Hourglass(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M5 22h14""/><path d=""M5 2h14""/><path d=""M17 22v-4.172a2 2 0 0 0-.586-1.414L12 12l-4.414 4.414A2 2 0 0 0 7 17.828V22""/><path d=""M7 2v4.172a2 2 0 0 0 .586 1.414L12 12l4.414-4.414A2 2 0 0 0 17 6.172V2""/>", color, size);

        public static string Recurring(string? color = null, int size = 24) => CreateSvg(
            @"<polyline points=""17 1 21 5 17 9""/><path d=""M3 11V9a4 4 0 0 1 4-4h14""/><polyline points=""7 23 3 19 7 15""/><path d=""M21 13v2a4 4 0 0 1-4 4H3""/>", color, size);

        public static string Schedule(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""3"" y=""4"" width=""18"" height=""18"" rx=""2"" ry=""2""/><line x1=""16"" y1=""2"" x2=""16"" y2=""6""/><line x1=""8"" y1=""2"" x2=""8"" y2=""6""/><line x1=""3"" y1=""10"" x2=""21"" y2=""10""/><polyline points=""12 14 12 16 14 16""/>", color, size);

        public static string Deadline(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""12"" r=""10""/><polyline points=""12 6 12 12 16 14""/><path d=""M12 2v2""/><path d=""M12 20v2""/>", color, size);

        public static string Reminder(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M18 8A6 6 0 0 0 6 8c0 7-3 9-3 9h18s-3-2-3-9""/><path d=""M13.73 21a2 2 0 0 1-3.46 0""/><circle cx=""18"" cy=""6"" r=""3"" fill=""currentColor""/>", color, size);
    }
}
