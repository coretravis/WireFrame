namespace WireFrame.UI.Icons;

public static partial class WfIcons
{
    /// <summary>
    /// Weather & Nature icons
    /// </summary>
    public static class Weather
    {
        public static string Sun(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""12"" r=""5""/><line x1=""12"" y1=""1"" x2=""12"" y2=""3""/><line x1=""12"" y1=""21"" x2=""12"" y2=""23""/><line x1=""4.22"" y1=""4.22"" x2=""5.64"" y2=""5.64""/><line x1=""18.36"" y1=""18.36"" x2=""19.78"" y2=""19.78""/><line x1=""1"" y1=""12"" x2=""3"" y2=""12""/><line x1=""21"" y1=""12"" x2=""23"" y2=""12""/><line x1=""4.22"" y1=""19.78"" x2=""5.64"" y2=""18.36""/><line x1=""18.36"" y1=""5.64"" x2=""19.78"" y2=""4.22""/>", color, size);

        public static string Moon(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M21 12.79A9 9 0 1 1 11.21 3 7 7 0 0 0 21 12.79z""/>", color, size);

        public static string Cloud(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M18 10h-1.26A8 8 0 1 0 9 20h9a5 5 0 0 0 0-10z""/>", color, size);

        public static string CloudSun(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M12 2v2M4.93 4.93l1.41 1.41M2 12h2M4.93 19.07l1.41-1.41M12 22v-2M20.49 4.93l-1.41 1.41M22 12h-2M19.07 19.07l1.41-1.41""/><path d=""M11 10a4 4 0 0 1 4 4M17.5 10a3.5 3.5 0 0 0 0 7h-11a3 3 0 0 0 0-6z""/>", color, size);

        public static string CloudMoon(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M13 22H7a5 5 0 1 1 4.9-6H13a3 3 0 0 1 0 6z""/><path d=""M10.083 9A6.002 6.002 0 0 1 16 4a4.243 4.243 0 0 0 6 6c0 2.22-1.206 4.16-3 5.197""/>", color, size);

        public static string Rain(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M16 13v8m-4-3v3m-4-1v4""/><path d=""M20 16.58A5 5 0 0 0 18 7h-1.26A8 8 0 1 0 4 15.25""/>", color, size);

        public static string Thunderstorm(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M19 16.9A5 5 0 0 0 18 7h-1.26a8 8 0 1 0-11.62 9""/><path d=""M13 11l-4 6h6l-4 6""/>", color, size);

        public static string Snowflake(string? color = null, int size = 24) => CreateSvg(
            @"<line x1=""12"" y1=""2"" x2=""12"" y2=""22""/><path d=""m20 16-4-4 4-4M4 8l4 4-4 4M16 4l-4 4-4-4M16 20l-4-4-4 4""/>", color, size);

        public static string Wind(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M9.59 4.59A2 2 0 1 1 11 8H2m10.59 11.41A2 2 0 1 0 14 16H2m15.73-8.27A2.5 2.5 0 1 1 19.5 12H2""/>", color, size);

        public static string Fog(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M4 14.899A7 7 0 1 1 15.71 8h1.79a4.5 4.5 0 0 1 2.5 8.242M16 17H2m13 4H9""/>", color, size);

        public static string Drizzle(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M8 19v2m8-2v2m-4-2v2m-4-7v2m8-2v2m-4-2v2M20 16.58A5 5 0 0 0 18 7h-1.26A8 8 0 1 0 4 15.25""/>", color, size);

        public static string Tornado(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M21 4H3M18 8H6m10 4H8m6 4h-4m2 4h-2""/>", color, size);

        public static string Umbrella(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M23 12a11.05 11.05 0 0 0-22 0zm-5 7a3 3 0 0 1-6 0v-7""/>", color, size);

        public static string Humidity(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M12 2.69l5.66 5.66a8 8 0 1 1-11.31 0z""/><line x1=""12"" y1=""16"" x2=""12"" y2=""12""/><line x1=""9.5"" y1=""14"" x2=""14.5"" y2=""14""/>", color, size);

        public static string Temperature(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M14 14.76V3.5a2.5 2.5 0 0 0-5 0v11.26a4.5 4.5 0 1 0 5 0z""/>", color, size);

        public static string Leaf(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M11 20A7 7 0 0 1 9.8 6.1C15.5 5 17 4.48 19 2c1 2 2 4.18 2 8 0 5.5-4.78 10-10 10Z""/><path d=""M2 21c0-3 1.85-5.36 5.08-6C9.5 14.52 12 13 13 12""/>", color, size);

        public static string Tree(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M12 13v8M17 8c0-2.76-2.24-5-5-5S7 5.24 7 8c0 2.76 2.24 5 5 5s5-2.24 5-5z""/><path d=""M12 8v5""/>", color, size);

        public static string Fire(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M8.5 14.5A2.5 2.5 0 0 0 11 12c0-1.38-.5-2-1-3-1.072-2.143-.224-4.054 2-6 .5 2.5 2 4.9 4 6.5 2 1.6 3 3.5 3 5.5a7 7 0 1 1-14 0c0-1.153.433-2.294 1-3a2.5 2.5 0 0 0 2.5 2.5z""/>", color, size);

        public static string WaterDrop(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M12 2.69l5.66 5.66a8 8 0 1 1-11.31 0z""/>", color, size);

        public static string Mountain(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""m8 3 4 8 5-5 5 15H2L8 3z""/>", color, size);
    }
}
