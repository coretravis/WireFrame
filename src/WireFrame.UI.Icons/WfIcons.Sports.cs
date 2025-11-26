namespace WireFrame.UI.Icons;

public static partial class WfIcons
{
    /// <summary>
    /// Sports & Fitness icons
    /// </summary>
    public static class Sports
    {
        public static string Trophy(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M6 9H4.5a2.5 2.5 0 0 1 0-5H6M18 9h1.5a2.5 2.5 0 0 0 0-5H18""/><path d=""M4 22h16M10 14.66V17c0 .55-.47.98-.97 1.21C7.85 18.75 7 20.24 7 22M14 14.66V17c0 .55.47.98.97 1.21C16.15 18.75 17 20.24 17 22""/><path d=""M18 2H6v7a6 6 0 0 0 12 0V2Z""/>", color, size);

        public static string Medal(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""15"" r=""6""/><path d=""M15.5 8.5 12 2 8.5 8.5M12 8v7""/>", color, size);

        public static string Dumbbell(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M14.4 14.4 9.6 9.6M18.657 21.485a2 2 0 1 1-2.829-2.828l-1.767 1.768a2 2 0 1 1-2.829-2.829l1.768-1.767a2 2 0 1 1-2.828-2.829l2.828-2.828a2 2 0 1 1 2.828 2.828l1.768-1.768a2 2 0 1 1 2.828 2.829l-1.768 1.767a2 2 0 1 1 2.829 2.828l-2.829 2.829Z""/>", color, size);

        public static string Running(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""13"" cy=""5"" r=""1""/><path d=""m3 21 9-10M6 13l6-8 5 3M13 12l3 8 4-2""/>", color, size);

        public static string Cycling(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""18.5"" cy=""17.5"" r=""3.5""/><circle cx=""5.5"" cy=""17.5"" r=""3.5""/><circle cx=""15"" cy=""5"" r=""1""/><path d=""M12 17.5V14l-3-3 4-3 2 3h2""/>", color, size);

        public static string Football(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""12"" r=""10""/><path d=""M12 2a14.5 14.5 0 0 0 0 20 14.5 14.5 0 0 0 0-20M2 12h20""/>", color, size);

        public static string Basketball(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""12"" r=""10""/><path d=""M12 2a15.3 15.3 0 0 1 4 10 15.3 15.3 0 0 1-4 10 15.3 15.3 0 0 1-4-10 15.3 15.3 0 0 1 4-10z""/><path d=""M2 12h20""/>", color, size);

        public static string Tennis(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""12"" r=""10""/><path d=""M2 12a10 10 0 0 0 20 0""/>", color, size);

        public static string Boxing(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M8 2h8a2 2 0 0 1 2 2v2H6V4a2 2 0 0 1 2-2Z""/><path d=""M6 6h12v5a4 4 0 0 1-4 4h-4a4 4 0 0 1-4-4V6Z""/><path d=""M8 15v7M16 15v7""/>", color, size);

        public static string Whistle(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""12"" r=""10""/><circle cx=""12"" cy=""12"" r=""3""/><line x1=""12"" y1=""2"" x2=""12"" y2=""9""/>", color, size);

        public static string Scoreboard(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""3"" y=""4"" width=""18"" height=""12"" rx=""2""/><path d=""M8 8h2v4H8zM14 8h2v4h-2z""/><circle cx=""12"" cy=""20"" r=""1""/>", color, size);

        public static string Yoga(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""5"" r=""1""/><path d=""M7 20v-8l-2-2M17 20v-8l2-2M12 8v12""/><path d=""M7 12h10""/>", color, size);

        public static string Fitness(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M12 2v20M17 6l-5-4-5 4M7 18l5 4 5-4""/>", color, size);

        public static string RouteRun(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""5"" cy=""6"" r=""3""/><path d=""m5 9 2 12 3-3M13 5l6 6-6 1Z""/>", color, size);

        public static string StopwatchSport(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""13"" r=""8""/><path d=""M12 9v4l3 3M10 2h4""/><path d=""M12 5V2""/>", color, size);
    }
}
