namespace WireFrame.UI.Icons;

public static partial class WfIcons
{
    /// <summary>
    /// Brand & Social Logos icons
    /// </summary>
    public static class Brands
    {
        public static string BrandApple(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M12 20.94c1.5 0 2.75 1.06 4 1.06 3 0 6-8 6-12.22A4.91 4.91 0 0 0 17 5c-2.22 0-4 1.44-5 2-1-.56-2.78-2-5-2a4.9 4.9 0 0 0-5 4.78C2 14 5 22 8 22c1.25 0 2.5-1.06 4-1.06Z""/><path d=""M10 2c1 .5 2 2 2 5""/>", color, size);

        public static string BrandGoogle(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""12"" r=""10""/><path d=""M12 12h8M12 12v-2a4 4 0 0 1 4-4""/>", color, size);

        public static string BrandMicrosoft(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""3"" y=""3"" width=""8"" height=""8""/><rect x=""13"" y=""3"" width=""8"" height=""8""/><rect x=""3"" y=""13"" width=""8"" height=""8""/><rect x=""13"" y=""13"" width=""8"" height=""8""/>", color, size);

        public static string BrandGithub(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M15 22v-4a4.8 4.8 0 0 0-1-3.5c3 0 6-2 6-5.5.08-1.25-.27-2.48-1-3.5.28-1.15.28-2.35 0-3.5 0 0-1 0-3 1.5-2.64-.5-5.36-.5-8 0C6 2 5 2 5 2c-.3 1.15-.3 2.35 0 3.5A5.403 5.403 0 0 0 4 9c0 3.5 3 5.5 6 5.5-.39.49-.68 1.05-.85 1.65-.17.6-.22 1.23-.15 1.85v4""/><path d=""M9 18c-4.51 2-5-2-7-2""/>", color, size);

        public static string BrandGitlab(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""m22 13.29-3.33-10a.42.42 0 0 0-.14-.18.38.38 0 0 0-.22-.11.39.39 0 0 0-.23.07.42.42 0 0 0-.14.18l-2.26 6.67H8.32L6.1 3.26a.42.42 0 0 0-.1-.18.38.38 0 0 0-.26-.08.39.39 0 0 0-.23.07.42.42 0 0 0-.14.18L2 13.29a.74.74 0 0 0 .27.83L12 21l9.69-6.88a.71.71 0 0 0 .31-.83Z""/>", color, size);

        public static string BrandBitbucket(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M3.34 19a.74.74 0 0 1-.07-.34L5.11 5.11A1 1 0 0 1 6.09 4h11.82a1 1 0 0 1 1 1.11l1.84 13.59a.74.74 0 0 1-.07.3 1 1 0 0 1-1 .7H4.34a1 1 0 0 1-1-.7z""/><path d=""M14.43 14.43H9.57l-.86-5.14h6.58z""/>", color, size);

        public static string BrandAmazon(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M3 16c.5 0 9-2 9-9a5 5 0 1 0-10 0""/><path d=""M3 16a2 2 0 1 0 0 4 2 2 0 0 0 0-4zM20 17c-.5 0-9 2-9 9""/>", color, size);

        public static string BrandAws(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M3 12h18M3 6l9-4 9 4M3 18l9 4 9-4""/>", color, size);

        public static string BrandAzure(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M6 11.5 13 3l3.5 10.5L9 21z""/>", color, size);

        public static string BrandFacebook(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M18 2h-3a5 5 0 0 0-5 5v3H7v4h3v8h4v-8h3l1-4h-4V7a1 1 0 0 1 1-1h3z""/>", color, size);

        public static string BrandInstagram(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""2"" y=""2"" width=""20"" height=""20"" rx=""5"" ry=""5""/><path d=""M16 11.37A4 4 0 1 1 12.63 8 4 4 0 0 1 16 11.37z""/><line x1=""17.5"" y1=""6.5"" x2=""17.51"" y2=""6.5""/>", color, size);

        public static string BrandX(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M4 4l11.733 16h4.267L8.267 4z""/><path d=""M4 20L20 4""/>", color, size);

        public static string BrandTwitter(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M22 4s-.7 2.1-2 3.4c1.6 10-9.4 17.3-18 11.6 2.2.1 4.4-.6 6-2C3 15.5.5 9.6 3 5c2.2 2.6 5.6 4.1 9 4-.9-4.2 4-6.6 7-3.8 1.1 0 3-1.2 3-1.2z""/>", color, size);

        public static string BrandLinkedin(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M16 8a6 6 0 0 1 6 6v7h-4v-7a2 2 0 0 0-2-2 2 2 0 0 0-2 2v7h-4v-7a6 6 0 0 1 6-6z""/><rect x=""2"" y=""9"" width=""4"" height=""12""/><circle cx=""4"" cy=""4"" r=""2""/>", color, size);

        public static string BrandYoutube(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M2.5 17a24.12 24.12 0 0 1 0-10 2 2 0 0 1 1.4-1.4 49.56 49.56 0 0 1 16.2 0A2 2 0 0 1 21.5 7a24.12 24.12 0 0 1 0 10 2 2 0 0 1-1.4 1.4 49.55 49.55 0 0 1-16.2 0A2 2 0 0 1 2.5 17""/><path d=""m10 15 5-3-5-3z""/>", color, size);

        public static string BrandDiscord(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""9"" cy=""12"" r=""1""/><circle cx=""15"" cy=""12"" r=""1""/><path d=""M7.5 7.5c3.5-1 6.5-1 10 0M7 16.5c3.5 1 6.5 1 10 0""/><path d=""M15.5 17c0 1 1.5 3 2 3 1.5 0 2.833-1.667 3.5-3 .667-1.667.5-5.833-1.5-11.5-1.457-1.015-3-1.34-4.5-1.5l-1 2.5M8.5 17c0 1-1.356 3-1.832 3-1.429 0-2.698-1.667-3.333-3-.635-1.667-.476-5.833 1.428-11.5C6.151 4.485 7.545 4.16 9 4l1 2.5""/>", color, size);

        public static string BrandSlack(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""13"" y=""2"" width=""3"" height=""8"" rx=""1.5""/><rect x=""8"" y=""14"" width=""3"" height=""8"" rx=""1.5""/><rect x=""14"" y=""13"" width=""8"" height=""3"" rx=""1.5""/><rect x=""2"" y=""8"" width=""8"" height=""3"" rx=""1.5""/>", color, size);

        public static string BrandTiktok(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M9 12a4 4 0 1 0 4 4V4a5 5 0 0 0 5 5""/>", color, size);

        public static string BrandReddit(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M12 8c-2.48 0-4.5 2.02-4.5 4.5S9.52 17 12 17s4.5-2.02 4.5-4.5S14.48 8 12 8z""/><path d=""M20 12.5c0-1.5-1-3-2.5-3-.5 0-1 .2-1.5.5-1.5-1-3.5-1.5-5.5-1.5h-.5L11 4l3 1c.5-1 1.5-1.5 2.5-1.5 1.5 0 2.5 1 2.5 2.5S18 8.5 16.5 8.5c-.8 0-1.5-.4-2-.8l-2.5-.5-.5 2.5c-2 0-4 .5-5.5 1.5-.5-.3-1-.5-1.5-.5C3 11 2 12 2 13.5c0 1 .5 2 1.5 2.5 0 .5 0 1 .5 1.5C5 19.5 8 21 12 21s7-1.5 8-3.5c.5-.5.5-1 .5-1.5 1-.5 1.5-1.5 1.5-2.5z""/><circle cx=""9"" cy=""13"" r=""1""/><circle cx=""15"" cy=""13"" r=""1""/>", color, size);

        public static string BrandNpm(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""2"" y=""6"" width=""20"" height=""12""/><path d=""M6 6v12M18 6v12M10 6v12M14 6v12""/>", color, size);

        public static string BrandDocker(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""5"" y=""11"" width=""3"" height=""3""/><rect x=""9"" y=""11"" width=""3"" height=""3""/><rect x=""13"" y=""11"" width=""3"" height=""3""/><rect x=""9"" y=""7"" width=""3"" height=""3""/><rect x=""13"" y=""7"" width=""3"" height=""3""/><path d=""M17 11h1.5a3.5 3.5 0 0 0 0-7H17M2 14h20""/>", color, size);
    }
}
