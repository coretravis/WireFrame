namespace WireFrame.UI.Icons;

public static partial class WfIcons
{
    /// <summary>
    /// Development & Tools icons
    /// </summary>
    public static class Development
    {
        public static string Code(string? color = null, int size = 24) => CreateSvg(
            @"<polyline points=""16 18 22 12 16 6""/><polyline points=""8 6 2 12 8 18""/>", color, size);

        public static string CodeBranch(string? color = null, int size = 24) => CreateSvg(
            @"<line x1=""6"" y1=""3"" x2=""6"" y2=""15""/><circle cx=""18"" cy=""6"" r=""3""/><circle cx=""6"" cy=""18"" r=""3""/><path d=""M18 9a9 9 0 0 1-9 9""/>", color, size);

        public static string Terminal(string? color = null, int size = 24) => CreateSvg(
            @"<polyline points=""4 17 10 11 4 5""/><line x1=""12"" y1=""19"" x2=""20"" y2=""19""/>", color, size);

        public static string CommandLine(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""2"" y=""3"" width=""20"" height=""18"" rx=""2""/><polyline points=""6 8 10 12 6 16""/><line x1=""13"" y1=""16"" x2=""18"" y2=""16""/>", color, size);

        public static string Bug(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""8"" y=""6"" width=""8"" height=""14"" rx=""4""/><path d=""m8 10-4 4m16-4-4 4M8 14l-4 4m16-4-4 4M12 2v4m-4 0h8""/>", color, size);

        public static string BugFixed(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""8"" y=""6"" width=""8"" height=""14"" rx=""4""/><path d=""m8 10-4 4m16-4-4 4M8 14l-4 4m16-4-4 4M12 2v4m-4 0h8""/><polyline points=""9 12 11 14 15 10""/>", color, size);

        public static string Commit(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""12"" r=""4""/><line x1=""1.05"" y1=""12"" x2=""7"" y2=""12""/><line x1=""17.01"" y1=""12"" x2=""22.96"" y2=""12""/>", color, size);

        public static string GitBranch(string? color = null, int size = 24) => CreateSvg(
            @"<line x1=""6"" y1=""3"" x2=""6"" y2=""15""/><circle cx=""18"" cy=""6"" r=""3""/><circle cx=""6"" cy=""18"" r=""3""/><path d=""M18 9a9 9 0 0 1-9 9""/>", color, size);

        public static string Merge(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""18"" cy=""18"" r=""3""/><circle cx=""6"" cy=""6"" r=""3""/><path d=""M6 21V9a9 9 0 0 0 9 9""/>", color, size);

        public static string PullRequest(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""18"" cy=""18"" r=""3""/><circle cx=""6"" cy=""6"" r=""3""/><path d=""M13 6h3a2 2 0 0 1 2 2v7M6 9v12""/>", color, size);

        public static string Deploy(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M12 2L2 7l10 5 10-5-10-5z""/><path d=""M2 17l10 5 10-5M2 12l10 5 10-5""/>", color, size);

        public static string Package(string? color = null, int size = 24) => CreateSvg(
            @"<line x1=""16.5"" y1=""9.4"" x2=""7.5"" y2=""4.21""/><path d=""M21 16V8a2 2 0 0 0-1-1.73l-7-4a2 2 0 0 0-2 0l-7 4A2 2 0 0 0 3 8v8a2 2 0 0 0 1 1.73l7 4a2 2 0 0 0 2 0l7-4A2 2 0 0 0 21 16z""/><polyline points=""3.27 6.96 12 12.01 20.73 6.96""/><line x1=""12"" y1=""22.08"" x2=""12"" y2=""12""/>", color, size);

        public static string Build(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""3"" y=""3"" width=""18"" height=""18"" rx=""2""/><path d=""M7 7h10v10H7z""/><path d=""M9 9h6v6H9z""/>", color, size);

        public static string Pipeline(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""5"" r=""3""/><circle cx=""12"" cy=""19"" r=""3""/><circle cx=""6"" cy=""12"" r=""3""/><circle cx=""18"" cy=""12"" r=""3""/><path d=""M12 8v3M12 13v3M9 12H6M18 12h-3""/>", color, size);

        public static string Api(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""3"" y=""8"" width=""18"" height=""8"" rx=""1""/><path d=""M8 8V5a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v3""/><line x1=""7"" y1=""12"" x2=""7.01"" y2=""12""/><line x1=""12"" y1=""12"" x2=""12.01"" y2=""12""/><line x1=""17"" y1=""12"" x2=""17.01"" y2=""12""/>", color, size);

        public static string Endpoint(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""12"" r=""10""/><path d=""M8 14s1.5 2 4 2 4-2 4-2""/><line x1=""9"" y1=""9"" x2=""9.01"" y2=""9""/><line x1=""15"" y1=""9"" x2=""15.01"" y2=""9""/>", color, size);

        public static string Webhook(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M18 16.5a2.5 2.5 0 1 1-5 0 2.5 2.5 0 0 1 5 0z""/><path d=""M6 16.5a2.5 2.5 0 1 1-5 0 2.5 2.5 0 0 1 5 0z""/><path d=""M15 8.5a2.5 2.5 0 1 1-5 0 2.5 2.5 0 0 1 5 0z""/><path d=""M12 11v-2.5M6.5 14.5 4 16M15.5 14.5 18 16""/>", color, size);

        public static string Container(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M22 7.7c0-.6-.4-1.2-.8-1.5l-6.3-3.9a1.72 1.72 0 0 0-1.7 0l-10.3 6v1c0 .5.4 1 .9 1.2l10.3 6.1a1.72 1.72 0 0 0 1.7 0l6.3-3.9c.5-.3.9-.9.9-1.5V7.7z""/><path d=""M7.9 12.8 2.9 15c-.5.3-.9.9-.9 1.5v5c0 .6.4 1.2.8 1.5l6.3 3.9a1.72 1.72 0 0 0 1.7 0l6.3-3.9c.5-.3.9-.9.9-1.5v-5c0-.6-.4-1.2-.9-1.5l-5-3""/>", color, size);

        public static string Docker(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""5"" y=""11"" width=""3"" height=""3""/><rect x=""9"" y=""11"" width=""3"" height=""3""/><rect x=""13"" y=""11"" width=""3"" height=""3""/><rect x=""9"" y=""7"" width=""3"" height=""3""/><rect x=""13"" y=""7"" width=""3"" height=""3""/><path d=""M17 11h1.5a3.5 3.5 0 0 0 0-7H17M2 14h20""/>", color, size);

        public static string Kubernetes(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M12 2L2 7v10l10 5 10-5V7z""/><path d=""M12 12L2 7M12 12v10M12 12l10-5""/><circle cx=""12"" cy=""12"" r=""3""/>", color, size);

        public static string Serverless(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M4 6h16M4 12h16M4 18h16""/><path d=""M6 6l6 6-6 6""/>", color, size);

        public static string Schema(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""4"" y=""4"" width=""6"" height=""6"" rx=""1""/><rect x=""14"" y=""4"" width=""6"" height=""6"" rx=""1""/><rect x=""4"" y=""14"" width=""6"" height=""6"" rx=""1""/><rect x=""14"" y=""14"" width=""6"" height=""6"" rx=""1""/><path d=""M7 10v4M17 10v4M10 7h4M10 17h4""/>", color, size);
    }
}
