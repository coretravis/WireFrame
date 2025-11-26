namespace WireFrame.UI.Icons;

public static partial class WfIcons
{
    /// <summary>
    /// Data & Analytics icons
    /// </summary>
    public static class Data
    {
        public static string ChartLine(string? color = null, int size = 24) => CreateSvg(
            @"<line x1=""18"" y1=""20"" x2=""18"" y2=""10""/><line x1=""12"" y1=""20"" x2=""12"" y2=""4""/><line x1=""6"" y1=""20"" x2=""6"" y2=""14""/>", color, size);

        public static string ChartArea(string? color = null, int size = 24) => CreateSvg(
            @"<polyline points=""3 17 9 11 13 15 21 7""/><path d=""M3 21h18""/>", color, size);

        public static string ChartBar(string? color = null, int size = 24) => CreateSvg(
            @"<line x1=""18"" y1=""20"" x2=""18"" y2=""10""/><line x1=""12"" y1=""20"" x2=""12"" y2=""4""/><line x1=""6"" y1=""20"" x2=""6"" y2=""14""/>", color, size);

        public static string ChartPie(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M21.21 15.89A10 10 0 1 1 8 2.83""/><path d=""M22 12A10 10 0 0 0 12 2v10z""/>", color, size);

        public static string ChartDonut(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M21.21 15.89A10 10 0 1 1 8 2.83""/><path d=""M22 12A10 10 0 0 0 12 2v10z""/><circle cx=""12"" cy=""12"" r=""4""/>", color, size);

        public static string ScatterPlot(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""7"" cy=""7"" r=""2""/><circle cx=""17"" cy=""7"" r=""2""/><circle cx=""7"" cy=""17"" r=""2""/><circle cx=""17"" cy=""17"" r=""2""/><circle cx=""12"" cy=""12"" r=""2""/>", color, size);

        public static string Histogram(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""3"" y=""3"" width=""4"" height=""18""/><rect x=""9"" y=""7"" width=""4"" height=""14""/><rect x=""15"" y=""11"" width=""4"" height=""10""/>", color, size);

        public static string TrendUp(string? color = null, int size = 24) => CreateSvg(
            @"<polyline points=""22 7 13.5 15.5 8.5 10.5 2 17""/><polyline points=""16 7 22 7 22 13""/>", color, size);

        public static string TrendDown(string? color = null, int size = 24) => CreateSvg(
            @"<polyline points=""22 17 13.5 8.5 8.5 13.5 2 7""/><polyline points=""16 17 22 17 22 11""/>", color, size);

        public static string Aggregate(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M12 2v20M17 7l-5-5-5 5M17 17l-5 5-5-5""/>", color, size);

        public static string Table(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M9 3H5a2 2 0 0 0-2 2v4m6-6h10a2 2 0 0 1 2 2v4M9 3v18m0 0h10a2 2 0 0 0 2-2V9M9 21H5a2 2 0 0 1-2-2V9m0 0h18""/>", color, size);

        public static string Pivot(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M21 16V8a2 2 0 0 0-2-2H5a2 2 0 0 0-2 2v8a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2z""/><polyline points=""7 10 12 15 17 10""/>", color, size);

        public static string Dashboard(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""3"" y=""3"" width=""7"" height=""7""/><rect x=""14"" y=""3"" width=""7"" height=""7""/><rect x=""14"" y=""14"" width=""7"" height=""7""/><rect x=""3"" y=""14"" width=""7"" height=""7""/>", color, size);

        public static string Metrics(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M3 3v18h18""/><path d=""M7 16l4-7 4 7 4-14""/>", color, size);

        public static string Datapoint(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""12"" r=""3""/><path d=""M12 1v6m0 6v10M1 12h6m6 0h10""/>", color, size);

        public static string Heatmap(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""3"" y=""3"" width=""4"" height=""4""/><rect x=""9"" y=""3"" width=""4"" height=""4""/><rect x=""15"" y=""3"" width=""4"" height=""4""/><rect x=""3"" y=""9"" width=""4"" height=""4""/><rect x=""9"" y=""9"" width=""4"" height=""4""/><rect x=""15"" y=""9"" width=""4"" height=""4""/><rect x=""3"" y=""15"" width=""4"" height=""4""/><rect x=""9"" y=""15"" width=""4"" height=""4""/><rect x=""15"" y=""15"" width=""4"" height=""4""/>", color, size);

        public static string Funnel(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M22 3H2l8 9.46V19l4 2v-8.54z""/>", color, size);

        public static string Query(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""11"" cy=""11"" r=""8""/><path d=""m21 21-4.35-4.35""/><path d=""M11 8v6""/><path d=""M8 11h6""/>", color, size);

        public static string Database(string? color = null, int size = 24) => CreateSvg(
            @"<ellipse cx=""12"" cy=""5"" rx=""9"" ry=""3""/><path d=""M21 12c0 1.66-4 3-9 3s-9-1.34-9-3""/><path d=""M3 5v14c0 1.66 4 3 9 3s9-1.34 9-3V5""/>", color, size);

        public static string Dataset(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""2"" y=""6"" width=""20"" height=""12"" rx=""2""/><path d=""M6 12h.01M10 12h.01M14 12h.01M18 12h.01""/>", color, size);

        public static string ConnectData(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""18"" cy=""18"" r=""3""/><circle cx=""6"" cy=""6"" r=""3""/><path d=""M13 6h3a2 2 0 0 1 2 2v7""/><path d=""M6 9v3a2 2 0 0 0 2 2h7""/>", color, size);

        public static string ExportData(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4""/><polyline points=""17 8 12 3 7 8""/><line x1=""12"" y1=""3"" x2=""12"" y2=""15""/>", color, size);

        public static string ImportData(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4""/><polyline points=""7 10 12 15 17 10""/><line x1=""12"" y1=""15"" x2=""12"" y2=""3""/>", color, size);
    }
}
