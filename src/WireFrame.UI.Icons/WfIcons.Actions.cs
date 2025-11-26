namespace WireFrame.UI.Icons;

public static partial class WfIcons
{
    /// <summary>
    /// Actions / CRUD icons
    /// </summary>
    public static class Actions
    {
        public static string Add(string? color = null, int size = 24) => CreateSvg(
            @"<line x1=""12"" y1=""5"" x2=""12"" y2=""19""/><line x1=""5"" y1=""12"" x2=""19"" y2=""12""/>", color, size);

        public static string PlusCircle(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""12"" r=""10""/><line x1=""12"" y1=""8"" x2=""12"" y2=""16""/><line x1=""8"" y1=""12"" x2=""16"" y2=""12""/>", color, size);

        public static string Remove(string? color = null, int size = 24) => CreateSvg(
            @"<line x1=""5"" y1=""12"" x2=""19"" y2=""12""/>", color, size);

        public static string MinusCircle(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""12"" r=""10""/><line x1=""8"" y1=""12"" x2=""16"" y2=""12""/>", color, size);

        public static string Edit(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7""/><path d=""M18.5 2.5a2.121 2.121 0 0 1 3 3L12 15l-4 1 1-4 9.5-9.5z""/>", color, size);

        public static string Pencil(string? color = null, int size = 24) => CreateSvg(
            @"<line x1=""18"" y1=""2"" x2=""22"" y2=""6""/><path d=""M7.5 20.5 19 9l-4-4L3.5 16.5 2 22z""/>", color, size);

        public static string Trash(string? color = null, int size = 24) => CreateSvg(
            @"<polyline points=""3 6 5 6 21 6""/><path d=""M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2""/>", color, size);

        public static string DeleteForever(string? color = null, int size = 24) => CreateSvg(
            @"<polyline points=""3 6 5 6 21 6""/><path d=""M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2""/><line x1=""10"" y1=""11"" x2=""10"" y2=""17""/><line x1=""14"" y1=""11"" x2=""14"" y2=""17""/>", color, size);

        public static string Save(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M19 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h11l5 5v11a2 2 0 0 1-2 2z""/><polyline points=""17 21 17 13 7 13 7 21""/><polyline points=""7 3 7 8 15 8""/>", color, size);

        public static string Download(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4""/><polyline points=""7 10 12 15 17 10""/><line x1=""12"" y1=""15"" x2=""12"" y2=""3""/>", color, size);

        public static string Upload(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4""/><polyline points=""17 8 12 3 7 8""/><line x1=""12"" y1=""3"" x2=""12"" y2=""15""/>", color, size);

        public static string Copy(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""9"" y=""9"" width=""13"" height=""13"" rx=""2"" ry=""2""/><path d=""M5 15H4a2 2 0 0 1-2-2V4a2 2 0 0 1 2-2h9a2 2 0 0 1 2 2v1""/>", color, size);

        public static string Paste(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M16 4h2a2 2 0 0 1 2 2v14a2 2 0 0 1-2 2H6a2 2 0 0 1-2-2V6a2 2 0 0 1 2-2h2""/><rect x=""8"" y=""2"" width=""8"" height=""4"" rx=""1"" ry=""1""/>", color, size);

        public static string Cut(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""6"" cy=""6"" r=""3""/><circle cx=""6"" cy=""18"" r=""3""/><line x1=""20"" y1=""4"" x2=""8.12"" y2=""15.88""/><line x1=""14.47"" y1=""14.48"" x2=""20"" y2=""20""/><line x1=""8.12"" y1=""8.12"" x2=""12"" y2=""12""/>", color, size);

        public static string Duplicate(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""9"" y=""9"" width=""13"" height=""13"" rx=""2"" ry=""2""/><path d=""M5 15H4a2 2 0 0 1-2-2V4a2 2 0 0 1 2-2h9a2 2 0 0 1 2 2v1""/>", color, size);

        public static string Rename(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7""/><path d=""M18.5 2.5a2.121 2.121 0 0 1 3 3L12 15l-4 1 1-4 9.5-9.5z""/>", color, size);

        public static string Archive(string? color = null, int size = 24) => CreateSvg(
            @"<polyline points=""21 8 21 21 3 21 3 8""/><rect x=""1"" y=""3"" width=""22"" height=""5""/><line x1=""10"" y1=""12"" x2=""14"" y2=""12""/>", color, size);

        public static string Import(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4""/><polyline points=""7 10 12 15 17 10""/><line x1=""12"" y1=""15"" x2=""12"" y2=""3""/>", color, size);

        public static string Export(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4""/><polyline points=""17 8 12 3 7 8""/><line x1=""12"" y1=""3"" x2=""12"" y2=""15""/>", color, size);

        public static string Move(string? color = null, int size = 24) => CreateSvg(
            @"<polyline points=""5 9 2 12 5 15""/><polyline points=""9 5 12 2 15 5""/><polyline points=""15 19 12 22 9 19""/><polyline points=""19 9 22 12 19 15""/><line x1=""2"" y1=""12"" x2=""22"" y2=""12""/><line x1=""12"" y1=""2"" x2=""12"" y2=""22""/>", color, size);

        public static string Pin(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M12 2v20""/><path d=""M9 6l3-3 3 3""/><path d=""M5 10h14""/><path d=""M9 10v8l3 3 3-3v-8""/>", color, size);

        public static string Unpin(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M12 2v10""/><path d=""M9 6l3-3 3 3""/><path d=""M5 10h14""/><line x1=""2"" y1=""22"" x2=""22"" y2=""2""/>", color, size);

        public static string Favorite(string? color = null, int size = 24) => CreateSvg(
            @"<polygon points=""12 2 15.09 8.26 22 9.27 17 14.14 18.18 21.02 12 17.77 5.82 21.02 7 14.14 2 9.27 8.91 8.26 12 2"" fill=""currentColor""/>", color, size);

        public static string StarOutline(string? color = null, int size = 24) => CreateSvg(
            @"<polygon points=""12 2 15.09 8.26 22 9.27 17 14.14 18.18 21.02 12 17.77 5.82 21.02 7 14.14 2 9.27 8.91 8.26 12 2""/>", color, size);
    }
}
