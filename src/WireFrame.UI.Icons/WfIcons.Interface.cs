namespace WireFrame.UI.Icons;

public static partial class WfIcons
{
    /// <summary>
    /// Interface & Navigation icons
    /// </summary>
    public static class Interface
    {
        public static string Home(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M3 9l9-7 9 7v11a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2z""/><polyline points=""9 22 9 12 15 12 15 22""/>", color, size);

        public static string Menu(string? color = null, int size = 24) => CreateSvg(
            @"<line x1=""3"" y1=""12"" x2=""21"" y2=""12""/><line x1=""3"" y1=""6"" x2=""21"" y2=""6""/><line x1=""3"" y1=""18"" x2=""21"" y2=""18""/>", color, size);

        public static string Sidebar(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""3"" y=""3"" width=""18"" height=""18"" rx=""2""/><line x1=""9"" y1=""3"" x2=""9"" y2=""21""/>", color, size);

        public static string Back(string? color = null, int size = 24) => CreateSvg(
            @"<line x1=""19"" y1=""12"" x2=""5"" y2=""12""/><polyline points=""12 19 5 12 12 5""/>", color, size);

        public static string Forward(string? color = null, int size = 24) => CreateSvg(
            @"<line x1=""5"" y1=""12"" x2=""19"" y2=""12""/><polyline points=""12 5 19 12 12 19""/>", color, size);

        public static string Up(string? color = null, int size = 24) => CreateSvg(
            @"<line x1=""12"" y1=""19"" x2=""12"" y2=""5""/><polyline points=""5 12 12 5 19 12""/>", color, size);

        public static string Down(string? color = null, int size = 24) => CreateSvg(
            @"<line x1=""12"" y1=""5"" x2=""12"" y2=""19""/><polyline points=""19 12 12 19 5 12""/>", color, size);

        public static string Close(string? color = null, int size = 24) => CreateSvg(
            @"<line x1=""18"" y1=""6"" x2=""6"" y2=""18""/><line x1=""6"" y1=""6"" x2=""18"" y2=""18""/>", color, size);

        public static string MoreVertical(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""12"" r=""1""/><circle cx=""12"" cy=""5"" r=""1""/><circle cx=""12"" cy=""19"" r=""1""/>", color, size);

        public static string MoreHorizontal(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""12"" r=""1""/><circle cx=""5"" cy=""12"" r=""1""/><circle cx=""19"" cy=""12"" r=""1""/>", color, size);

        public static string Breadcrumb(string? color = null, int size = 24) => CreateSvg(
            @"<polyline points=""9 18 15 12 9 6""/>", color, size);

        public static string Refresh(string? color = null, int size = 24) => CreateSvg(
            @"<polyline points=""23 4 23 10 17 10""/><polyline points=""1 20 1 14 7 14""/><path d=""M3.51 9a9 9 0 0 1 14.85-3.36L23 10M1 14l4.64 4.36A9 9 0 0 0 20.49 15""/>", color, size);

        public static string Expand(string? color = null, int size = 24) => CreateSvg(
            @"<polyline points=""15 3 21 3 21 9""/><polyline points=""9 21 3 21 3 15""/><line x1=""21"" y1=""3"" x2=""14"" y2=""10""/><line x1=""3"" y1=""21"" x2=""10"" y2=""14""/>", color, size);

        public static string Collapse(string? color = null, int size = 24) => CreateSvg(
            @"<polyline points=""4 14 10 14 10 20""/><polyline points=""20 10 14 10 14 4""/><line x1=""14"" y1=""10"" x2=""21"" y2=""3""/><line x1=""3"" y1=""21"" x2=""10"" y2=""14""/>", color, size);

        public static string CaretDown(string? color = null, int size = 24) => CreateSvg(
            @"<polyline points=""6 9 12 15 18 9""/>", color, size);

        public static string CaretUp(string? color = null, int size = 24) => CreateSvg(
            @"<polyline points=""18 15 12 9 6 15""/>", color, size);

        public static string CaretLeft(string? color = null, int size = 24) => CreateSvg(
            @"<polyline points=""15 18 9 12 15 6""/>", color, size);

        public static string CaretRight(string? color = null, int size = 24) => CreateSvg(
            @"<polyline points=""9 18 15 12 9 6""/>", color, size);

        public static string NavigationArrow(string? color = null, int size = 24) => CreateSvg(
            @"<polygon points=""3 11 22 2 13 21 11 13 3 11""/>", color, size);

        public static string HomeOutline(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M3 9l9-7 9 7v11a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2z""/>", color, size);

        public static string Dashboard(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""3"" y=""3"" width=""7"" height=""7""/><rect x=""14"" y=""3"" width=""7"" height=""7""/><rect x=""14"" y=""14"" width=""7"" height=""7""/><rect x=""3"" y=""14"" width=""7"" height=""7""/>", color, size);

        public static string GridView(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""3"" y=""3"" width=""7"" height=""7""/><rect x=""14"" y=""3"" width=""7"" height=""7""/><rect x=""14"" y=""14"" width=""7"" height=""7""/><rect x=""3"" y=""14"" width=""7"" height=""7""/>", color, size);

        public static string ListView(string? color = null, int size = 24) => CreateSvg(
            @"<line x1=""8"" y1=""6"" x2=""21"" y2=""6""/><line x1=""8"" y1=""12"" x2=""21"" y2=""12""/><line x1=""8"" y1=""18"" x2=""21"" y2=""18""/><line x1=""3"" y1=""6"" x2=""3.01"" y2=""6""/><line x1=""3"" y1=""12"" x2=""3.01"" y2=""12""/><line x1=""3"" y1=""18"" x2=""3.01"" y2=""18""/>", color, size);

        public static string MenuHamburger(string? color = null, int size = 24) => CreateSvg(
            @"<line x1=""3"" y1=""12"" x2=""21"" y2=""12""/><line x1=""3"" y1=""6"" x2=""21"" y2=""6""/><line x1=""3"" y1=""18"" x2=""21"" y2=""18""/>", color, size);
    }
}
