namespace WireFrame.UI.Icons;

public static partial class WfIcons
{
    /// <summary>
    /// Devices & Connectivity icons
    /// </summary>
    public static class Devices
    {
        public static string Computer(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""2"" y=""3"" width=""20"" height=""14"" rx=""2"" ry=""2""/><line x1=""8"" y1=""21"" x2=""16"" y2=""21""/><line x1=""12"" y1=""17"" x2=""12"" y2=""21""/>", color, size);

        public static string Laptop(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""4"" y=""4"" width=""16"" height=""12"" rx=""2""/><line x1=""2"" y1=""20"" x2=""22"" y2=""20""/>", color, size);

        public static string Monitor(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""2"" y=""3"" width=""20"" height=""14"" rx=""2"" ry=""2""/><line x1=""8"" y1=""21"" x2=""16"" y2=""21""/><line x1=""12"" y1=""17"" x2=""12"" y2=""21""/>", color, size);

        public static string Tablet(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""5"" y=""2"" width=""14"" height=""20"" rx=""2"" ry=""2""/><line x1=""12"" y1=""18"" x2=""12.01"" y2=""18""/>", color, size);

        public static string Phone(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""5"" y=""2"" width=""14"" height=""20"" rx=""2"" ry=""2""/><line x1=""12"" y1=""18"" x2=""12.01"" y2=""18""/>", color, size);

        public static string Smartwatch(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""7"" y=""7"" width=""10"" height=""10"" rx=""2""/><path d=""M9 3v4M15 3v4M9 17v4M15 17v4""/>", color, size);

        public static string Headphone(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M3 18v-6a9 9 0 0 1 18 0v6""/><path d=""M21 19a2 2 0 0 1-2 2h-1a2 2 0 0 1-2-2v-3a2 2 0 0 1 2-2h3zM3 19a2 2 0 0 0 2 2h1a2 2 0 0 0 2-2v-3a2 2 0 0 0-2-2H3z""/>", color, size);

        public static string Keyboard(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""2"" y=""4"" width=""20"" height=""16"" rx=""2""/><path d=""M6 8h.01M10 8h.01M14 8h.01M18 8h.01M6 12h.01M10 12h.01M14 12h.01M18 12h.01M8 16h8""/>", color, size);

        public static string Mouse(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M12 3a7 7 0 0 0-7 7v6a7 7 0 0 0 14 0v-6a7 7 0 0 0-7-7z""/><line x1=""12"" y1=""7"" x2=""12"" y2=""11""/>", color, size);

        public static string Printer(string? color = null, int size = 24) => CreateSvg(
            @"<polyline points=""6 9 6 2 18 2 18 9""/><path d=""M6 18H4a2 2 0 0 1-2-2v-5a2 2 0 0 1 2-2h16a2 2 0 0 1 2 2v5a2 2 0 0 1-2 2h-2""/><rect x=""6"" y=""14"" width=""12"" height=""8""/>", color, size);

        public static string Server(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""2"" y=""2"" width=""20"" height=""8"" rx=""2"" ry=""2""/><rect x=""2"" y=""14"" width=""20"" height=""8"" rx=""2"" ry=""2""/><line x1=""6"" y1=""6"" x2=""6.01"" y2=""6""/><line x1=""6"" y1=""18"" x2=""6.01"" y2=""18""/>", color, size);

        public static string Router(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""3"" y=""10"" width=""18"" height=""10"" rx=""2""/><path d=""M7 10V8a1 1 0 0 1 1-1h8a1 1 0 0 1 1 1v2""/><line x1=""8"" y1=""14"" x2=""8.01"" y2=""14""/><line x1=""12"" y1=""14"" x2=""12.01"" y2=""14""/><line x1=""16"" y1=""14"" x2=""16.01"" y2=""14""/>", color, size);

        public static string Cloud(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M18 10h-1.26A8 8 0 1 0 9 20h9a5 5 0 0 0 0-10z""/>", color, size);

        public static string CloudUpload(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M18 10h-1.26A8 8 0 1 0 9 20h9a5 5 0 0 0 0-10z""/><polyline points=""12 16 12 10""/><polyline points=""9 13 12 10 15 13""/>", color, size);

        public static string CloudDownload(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M18 10h-1.26A8 8 0 1 0 9 20h9a5 5 0 0 0 0-10z""/><polyline points=""12 14 12 20""/><polyline points=""9 17 12 20 15 17""/>", color, size);

        public static string Network(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""12"" r=""2""/><path d=""M12 2v4M12 18v4M4.93 4.93l2.83 2.83M16.24 16.24l2.83 2.83M2 12h4M18 12h4M4.93 19.07l2.83-2.83M16.24 7.76l2.83-2.83""/>", color, size);

        public static string Wifi(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M5 12.55a11 11 0 0 1 14.08 0""/><path d=""M1.42 9a16 16 0 0 1 21.16 0""/><path d=""M8.53 16.11a6 6 0 0 1 6.95 0""/><line x1=""12"" y1=""20"" x2=""12.01"" y2=""20""/>", color, size);

        public static string Bluetooth(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M6.5 6.5l11 11-5 5V2l5 5-11 11""/>", color, size);

        public static string Usb(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""10"" cy=""7"" r=""1""/><circle cx=""4"" cy=""20"" r=""1""/><path d=""M4.7 19.3L19 5l-3.5 7h5L6 20z""/><path d=""M10 8v13""/><path d=""M4 20v-6""/>", color, size);

        public static string Lan(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M4.5 3h15M4.5 21h15""/><path d=""M12 3v4M12 17v4""/><rect x=""8"" y=""7"" width=""8"" height=""10"" rx=""1""/><line x1=""10"" y1=""10"" x2=""14"" y2=""10""/><line x1=""10"" y1=""14"" x2=""14"" y2=""14""/>", color, size);

        public static string Hotspot(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M12 12h.01""/><path d=""M8.5 8.5a5 5 0 0 1 7 0""/><path d=""M5 5a10 10 0 0 1 14 0""/><path d=""M1.5 1.5a16 16 0 0 1 21 0""/>", color, size);
    }
}
