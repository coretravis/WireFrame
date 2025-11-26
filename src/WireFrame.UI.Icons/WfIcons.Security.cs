namespace WireFrame.UI.Icons;

public static partial class WfIcons
{
    /// <summary>
    /// Security & Privacy icons
    /// </summary>
    public static class Security
    {
        public static string Lock(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""3"" y=""11"" width=""18"" height=""11"" rx=""2"" ry=""2""/><path d=""M7 11V7a5 5 0 0 1 10 0v4""/>", color, size);

        public static string Unlock(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""3"" y=""11"" width=""18"" height=""11"" rx=""2"" ry=""2""/><path d=""M7 11V7a5 5 0 0 1 9.9-1""/>", color, size);

        public static string Key(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M21 2l-2 2m-7.61 7.61a5.5 5.5 0 1 1-7.778 7.778 5.5 5.5 0 0 1 7.777-7.777zm0 0L15.5 7.5m0 0l3 3L22 7l-3-3m-3.5 3.5L19 4""/>", color, size);

        public static string Shield(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z""/>", color, size);

        public static string ShieldCheck(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z""/><polyline points=""9 12 11 14 15 10""/>", color, size);

        public static string ShieldAlert(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z""/><line x1=""12"" y1=""8"" x2=""12"" y2=""12""/><line x1=""12"" y1=""16"" x2=""12.01"" y2=""16""/>", color, size);

        public static string Fingerprint(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M2 12C2 6.5 6.5 2 12 2a10 10 0 0 1 8 4""/><path d=""M5 19.5C5.5 18 6 15 6 12c0-.7.12-1.37.34-2""/><path d=""M17.29 21.02c.12-.6.43-2.3.5-3.02""/><path d=""M12 10a2 2 0 0 0-2 2c0 1.02-.1 2.51-.26 4""/><path d=""M8.65 22c.21-.66.45-1.32.57-2""/><path d=""M14 13.12c0 2.38 0 6.38-1 8.88""/><path d=""M2 16h.01""/><path d=""M21.8 16c.2-2 .131-5.354 0-6""/><path d=""M9 6.8a6 6 0 0 1 9 5.2c0 .47 0 1.17-.02 2""/>", color, size);

        public static string FaceId(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M2 8V6a2 2 0 0 1 2-2h2""/><path d=""M2 16v2a2 2 0 0 0 2 2h2""/><path d=""M22 16v2a2 2 0 0 1-2 2h-2""/><path d=""M22 8V6a2 2 0 0 0-2-2h-2""/><path d=""M8 10h.01""/><path d=""M16 10h.01""/><path d=""M15 14c-.5.6-1.5 1-3 1s-2.5-.4-3-1""/>", color, size);

        public static string Eye(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z""/><circle cx=""12"" cy=""12"" r=""3""/>", color, size);

        public static string EyeOff(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M17.94 17.94A10.07 10.07 0 0 1 12 20c-7 0-11-8-11-8a18.45 18.45 0 0 1 5.06-5.94M9.9 4.24A9.12 9.12 0 0 1 12 4c7 0 11 8 11 8a18.5 18.5 0 0 1-2.16 3.19m-6.72-1.07a3 3 0 1 1-4.24-4.24""/><line x1=""1"" y1=""1"" x2=""23"" y2=""23""/>", color, size);

        public static string ShieldLock(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z""/><rect x=""9"" y=""11"" width=""6"" height=""5"" rx=""1""/><path d=""M10 11V9a2 2 0 0 1 4 0v2""/>", color, size);

        public static string SecurePayment(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""1"" y=""4"" width=""22"" height=""16"" rx=""2"" ry=""2""/><line x1=""1"" y1=""10"" x2=""23"" y2=""10""/><path d=""M8 14h.01""/><path d=""M12 14h.01""/><path d=""M16 14h.01""/><path d=""M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z"" opacity=""0.5""/>", color, size);

        public static string Certificate(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M15 6v12a3 3 0 1 0 3-3H6a3 3 0 1 0 3 3V6a3 3 0 1 0-3 3h12a3 3 0 1 0-3-3""/>", color, size);

        public static string Ssl(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""3"" y=""11"" width=""18"" height=""11"" rx=""2"" ry=""2""/><path d=""M7 11V7a5 5 0 0 1 10 0v4""/><line x1=""12"" y1=""16"" x2=""12"" y2=""18""/><circle cx=""12"" cy=""14"" r=""1""/>", color, size);

        public static string TwoFactor(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""5"" y=""2"" width=""14"" height=""20"" rx=""2"" ry=""2""/><line x1=""12"" y1=""18"" x2=""12.01"" y2=""18""/><path d=""M8 6h8""/><path d=""M10 10h4""/><path d=""M8 14h8""/>", color, size);

        public static string Token(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""12"" r=""10""/><path d=""M12 2v20""/><path d=""M2 12h20""/><path d=""M12 6a6 6 0 0 1 0 12""/>", color, size);
    }
}
