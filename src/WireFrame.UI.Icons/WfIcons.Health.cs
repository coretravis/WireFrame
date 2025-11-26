namespace WireFrame.UI.Icons;

public static partial class WfIcons
{
    /// <summary>
    /// Health, Medical & Safety icons
    /// </summary>
    public static class Health
    {
        public static string Heart(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M20.84 4.61a5.5 5.5 0 0 0-7.78 0L12 5.67l-1.06-1.06a5.5 5.5 0 0 0-7.78 7.78l1.06 1.06L12 21.23l7.78-7.78 1.06-1.06a5.5 5.5 0 0 0 0-7.78z""/>", color, size);

        public static string HeartPulse(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M20.84 4.61a5.5 5.5 0 0 0-7.78 0L12 5.67l-1.06-1.06a5.5 5.5 0 0 0-7.78 7.78l1.06 1.06L12 21.23l7.78-7.78 1.06-1.06a5.5 5.5 0 0 0 0-7.78z""/><path d=""M3.5 12h4l2-4 2 8 2-4h4""/>", color, size);

        public static string HeartBroken(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M20.42 4.58a5.4 5.4 0 0 0-7.65 0l-.77.78-.77-.78a5.4 5.4 0 0 0-7.65 0C1.46 6.7 1.33 10.28 4 13l8 8 8-8c2.67-2.72 2.54-6.3.42-8.42z""/><path d=""M12 5.36 8.87 8.5 12 11.63 15.13 8.5z""/>", color, size);

        public static string Hospital(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M12 2v20M3 12h18M19 3H5v18h14z""/><path d=""M9 9h6v6H9z""/>", color, size);

        public static string Clinic(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M3 21h18M5 21V7l7-5 7 5v14M10 9h4M10 13h4M10 17h4""/>", color, size);

        public static string Cross(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M11 2v8H3v4h8v8h4v-8h8v-4h-8V2z""/>", color, size);

        public static string Ambulance(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M10 17h4m-4-4h4""/><path d=""M5 17H3c-.6 0-1-.4-1-1V7c0-.6.4-1 1-1h11v5m6 0H8v6h10c.6 0 1-.4 1-1v-4c0-.6-.4-1-1-1z""/><circle cx=""6.5"" cy=""17.5"" r=""2.5""/><circle cx=""18.5"" cy=""17.5"" r=""2.5""/>", color, size);

        public static string Doctor(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""8"" r=""5""/><path d=""M20 21a8 8 0 0 0-16 0""/><path d=""M12 11v2m0 2v2""/>", color, size);

        public static string Nurse(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""8"" r=""5""/><path d=""M20 21a8 8 0 0 0-16 0""/><path d=""M12 13v-2h-2""/>", color, size);

        public static string Pill(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M10.5 20.5 10 21a6.5 6.5 0 1 1 0-9.2l9.2 9.2a6.5 6.5 0 1 1-9.2 0l-.5-.5Z""/><path d=""m21 21-9-9""/>", color, size);

        public static string Capsule(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M4.5 16.5c-1.5 1.26-2 5-2 5s3.74-.5 5-2c.71-.84.7-2.13-.09-2.91a2.18 2.18 0 0 0-2.91-.09z""/><path d=""m12 15-3-3a22 22 0 0 1 2-3.95A12.88 12.88 0 0 1 22 2c0 2.72-.78 7.5-6 11a22.35 22.35 0 0 1-4 2z""/><path d=""M9 12H4s.55-3.03 2-4c1.62-1.08 5 0 5 0""/><path d=""M12 15v5s3.03-.55 4-2c1.08-1.62 0-5 0-5""/>", color, size);

        public static string Syringe(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""m18 2 4 4M17.5 6.5l-1 1M22 12l-4-4-7 7-4-4-3 3v5h5l3-3 7 7 4-4Z""/>", color, size);

        public static string Bandage(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""3"" y=""8"" width=""18"" height=""8"" rx=""2"" ry=""2""/><path d=""M7 12h.01M12 12h.01M17 12h.01""/>", color, size);

        public static string Stethoscope(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M4.8 2.3A.3.3 0 1 0 5 2H4a2 2 0 0 0-2 2v5a6 6 0 0 0 6 6v0a6 6 0 0 0 6-6V4a2 2 0 0 0-2-2h-1a.2.2 0 1 0 .3.3""/><path d=""M8 15v1a6 6 0 0 0 6 6v0a6 6 0 0 0 6-6v-4""/><circle cx=""20"" cy=""10"" r=""2""/>", color, size);

        public static string Dna(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M2 15c6.667-6 13.333 0 20-6M2 9c6.667 6 13.333 0 20 6""/><path d=""M20 9v12M4 9v12""/><path d=""M12 3v2M12 19v2""/>", color, size);

        public static string TestTube(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M14.5 2v17.5c0 1.4-1.1 2.5-2.5 2.5s-2.5-1.1-2.5-2.5V2""/><path d=""M8.5 2h7M12 7v5""/>", color, size);

        public static string Lab(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M8.5 2v7.5L3 16v5h18v-5l-5.5-6.5V2""/><path d=""M10 2h4M6 16h12""/>", color, size);

        public static string FirstAid(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""3"" y=""3"" width=""18"" height=""18"" rx=""2"" ry=""2""/><path d=""M12 8v8M8 12h8""/>", color, size);

        public static string HealthRecord(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z""/><polyline points=""14 2 14 8 20 8""/><line x1=""12"" y1=""11"" x2=""12"" y2=""17""/><line x1=""9"" y1=""14"" x2=""15"" y2=""14""/>", color, size);
    }
}
