namespace WireFrame.UI.Icons;

public static partial class WfIcons
{
    /// <summary>
    /// Media & Playback icons
    /// </summary>
    public static class Media
    {
        public static string Play(string? color = null, int size = 24) => CreateSvg(
            @"<polygon points=""5 3 19 12 5 21 5 3""/>", color, size);

        public static string Pause(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""6"" y=""4"" width=""4"" height=""16""/><rect x=""14"" y=""4"" width=""4"" height=""16""/>", color, size);

        public static string Stop(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""5"" y=""5"" width=""14"" height=""14"" rx=""2"" ry=""2""/>", color, size);

        public static string Record(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""12"" r=""10"" fill=""currentColor""/>", color, size);

        public static string Rewind(string? color = null, int size = 24) => CreateSvg(
            @"<polygon points=""11 19 2 12 11 5 11 19""/><polygon points=""22 19 13 12 22 5 22 19""/>", color, size);

        public static string FastForward(string? color = null, int size = 24) => CreateSvg(
            @"<polygon points=""13 19 22 12 13 5 13 19""/><polygon points=""2 19 11 12 2 5 2 19""/>", color, size);

        public static string Previous(string? color = null, int size = 24) => CreateSvg(
            @"<polygon points=""19 20 9 12 19 4 19 20""/><line x1=""5"" y1=""19"" x2=""5"" y2=""5""/>", color, size);

        public static string Next(string? color = null, int size = 24) => CreateSvg(
            @"<polygon points=""5 4 15 12 5 20 5 4""/><line x1=""19"" y1=""5"" x2=""19"" y2=""19""/>", color, size);

        public static string VolumeOff(string? color = null, int size = 24) => CreateSvg(
            @"<polygon points=""11 5 6 9 2 9 2 15 6 15 11 19 11 5""/><line x1=""23"" y1=""9"" x2=""17"" y2=""15""/><line x1=""17"" y1=""9"" x2=""23"" y2=""15""/>", color, size);

        public static string VolumeLow(string? color = null, int size = 24) => CreateSvg(
            @"<polygon points=""11 5 6 9 2 9 2 15 6 15 11 19 11 5""/><path d=""M15.54 8.46a5 5 0 0 1 0 7.07""/>", color, size);

        public static string VolumeHigh(string? color = null, int size = 24) => CreateSvg(
            @"<polygon points=""11 5 6 9 2 9 2 15 6 15 11 19 11 5""/><path d=""M19.07 4.93a10 10 0 0 1 0 14.14M15.54 8.46a5 5 0 0 1 0 7.07""/>", color, size);

        public static string Mute(string? color = null, int size = 24) => CreateSvg(
            @"<polygon points=""11 5 6 9 2 9 2 15 6 15 11 19 11 5""/><line x1=""23"" y1=""9"" x2=""17"" y2=""15""/><line x1=""17"" y1=""9"" x2=""23"" y2=""15""/>", color, size);

        public static string Speaker(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""4"" y=""2"" width=""16"" height=""20"" rx=""2"" ry=""2""/><circle cx=""12"" cy=""14"" r=""4""/><line x1=""12"" y1=""6"" x2=""12.01"" y2=""6""/>", color, size);

        public static string Playlist(string? color = null, int size = 24) => CreateSvg(
            @"<line x1=""8"" y1=""6"" x2=""21"" y2=""6""/><line x1=""8"" y1=""12"" x2=""21"" y2=""12""/><line x1=""8"" y1=""18"" x2=""13"" y2=""18""/><line x1=""3"" y1=""6"" x2=""3.01"" y2=""6""/><line x1=""3"" y1=""12"" x2=""3.01"" y2=""12""/><line x1=""3"" y1=""18"" x2=""3.01"" y2=""18""/>", color, size);

        public static string Shuffle(string? color = null, int size = 24) => CreateSvg(
            @"<polyline points=""16 3 21 3 21 8""/><line x1=""4"" y1=""20"" x2=""21"" y2=""3""/><polyline points=""21 16 21 21 16 21""/><line x1=""15"" y1=""15"" x2=""21"" y2=""21""/><line x1=""4"" y1=""4"" x2=""9"" y2=""9""/>", color, size);

        public static string Loop(string? color = null, int size = 24) => CreateSvg(
            @"<polyline points=""17 1 21 5 17 9""/><path d=""M3 11V9a4 4 0 0 1 4-4h14""/><polyline points=""7 23 3 19 7 15""/><path d=""M21 13v2a4 4 0 0 1-4 4H3""/>", color, size);

        public static string Picture(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""3"" y=""3"" width=""18"" height=""18"" rx=""2"" ry=""2""/><circle cx=""8.5"" cy=""8.5"" r=""1.5""/><polyline points=""21 15 16 10 5 21""/>", color, size);

        public static string Image(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""3"" y=""3"" width=""18"" height=""18"" rx=""2"" ry=""2""/><circle cx=""8.5"" cy=""8.5"" r=""1.5""/><polyline points=""21 15 16 10 5 21""/>", color, size);

        public static string Gallery(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""2"" y=""7"" width=""20"" height=""15"" rx=""2"" ry=""2""/><polyline points=""17 2 12 7 7 2""/>", color, size);

        public static string Camera(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M23 19a2 2 0 0 1-2 2H3a2 2 0 0 1-2-2V8a2 2 0 0 1 2-2h4l2-3h6l2 3h4a2 2 0 0 1 2 2z""/><circle cx=""12"" cy=""13"" r=""4""/>", color, size);

        public static string Video(string? color = null, int size = 24) => CreateSvg(
            @"<polygon points=""23 7 16 12 23 17 23 7""/><rect x=""1"" y=""5"" width=""15"" height=""14"" rx=""2"" ry=""2""/>", color, size);

        public static string Subtitles(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""2"" y=""4"" width=""20"" height=""16"" rx=""2""/><line x1=""6"" y1=""14"" x2=""10"" y2=""14""/><line x1=""14"" y1=""14"" x2=""18"" y2=""14""/><line x1=""6"" y1=""18"" x2=""14"" y2=""18""/>", color, size);

        public static string Streaming(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""5"" cy=""12"" r=""1""/><circle cx=""12"" cy=""12"" r=""1""/><circle cx=""19"" cy=""12"" r=""1""/><path d=""M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z""/>", color, size);

        public static string Podcast(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""11"" r=""1""/><path d=""M11 17a1 1 0 0 1 2 0c0 .5-.34 3-.5 4.5a.5.5 0 0 1-1 0c-.16-1.5-.5-4-.5-4.5Z""/><path d=""M8 14a5 5 0 1 1 8 0""/><path d=""M17 18.5a9 9 0 1 0-10 0""/>", color, size);
    }
}
