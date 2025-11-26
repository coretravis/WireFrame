namespace WireFrame.UI.Icons;

public static partial class WfIcons
{
    /// <summary>
    /// Files & Folders icons
    /// </summary>
    public static class Files
    {
        public static string File(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z""/><polyline points=""14 2 14 8 20 8""/>", color, size);

        public static string FileOutline(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z""/><polyline points=""14 2 14 8 20 8""/>", color, size);

        public static string FileAdd(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z""/><polyline points=""14 2 14 8 20 8""/><line x1=""12"" y1=""13"" x2=""12"" y2=""19""/><line x1=""9"" y1=""16"" x2=""15"" y2=""16""/>", color, size);

        public static string FileRemove(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z""/><polyline points=""14 2 14 8 20 8""/><line x1=""9"" y1=""16"" x2=""15"" y2=""16""/>", color, size);

        public static string FileDownload(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z""/><polyline points=""14 2 14 8 20 8""/><polyline points=""9 15 12 18 15 15""/><line x1=""12"" y1=""18"" x2=""12"" y2=""12""/>", color, size);

        public static string FileUpload(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z""/><polyline points=""14 2 14 8 20 8""/><polyline points=""15 13 12 10 9 13""/><line x1=""12"" y1=""10"" x2=""12"" y2=""18""/>", color, size);

        public static string FileZip(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z""/><polyline points=""14 2 14 8 20 8""/><path d=""M10 12h4""/><path d=""M10 16h4""/><path d=""M10 20h4""/>", color, size);

        public static string FileText(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z""/><polyline points=""14 2 14 8 20 8""/><line x1=""16"" y1=""13"" x2=""8"" y2=""13""/><line x1=""16"" y1=""17"" x2=""8"" y2=""17""/><line x1=""10"" y1=""9"" x2=""8"" y2=""9""/>", color, size);

        public static string FileCode(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z""/><polyline points=""14 2 14 8 20 8""/><polyline points=""10 16 8 14 10 12""/><polyline points=""14 12 16 14 14 16""/>", color, size);

        public static string Folder(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M22 19a2 2 0 0 1-2 2H4a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h5l2 3h9a2 2 0 0 1 2 2z""/>", color, size);

        public static string FolderOpen(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M22 19a2 2 0 0 1-2 2H4a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h5l2 3h9a2 2 0 0 1 2 2z""/><path d=""M2 10h20""/>", color, size);

        public static string FolderAdd(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M22 19a2 2 0 0 1-2 2H4a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h5l2 3h9a2 2 0 0 1 2 2z""/><line x1=""12"" y1=""11"" x2=""12"" y2=""17""/><line x1=""9"" y1=""14"" x2=""15"" y2=""14""/>", color, size);

        public static string FolderLock(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M22 19a2 2 0 0 1-2 2H4a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h5l2 3h9a2 2 0 0 1 2 2z""/><rect x=""10"" y=""13"" width=""4"" height=""4"" rx=""1""/><path d=""M11 13v-1a1 1 0 0 1 2 0v1""/>", color, size);

        public static string FolderShared(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M22 19a2 2 0 0 1-2 2H4a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h5l2 3h9a2 2 0 0 1 2 2z""/><circle cx=""12"" cy=""13"" r=""2""/><path d=""M16 18v-1a2 2 0 0 0-2-2h-4a2 2 0 0 0-2 2v1""/>", color, size);

        public static string DriveCloud(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M19 18a3 3 0 0 0 0-6h-1.26A8 8 0 1 0 4 16h15z""/>", color, size);

        public static string RecentFiles(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z""/><polyline points=""14 2 14 8 20 8""/><circle cx=""12"" cy=""15"" r=""3""/><polyline points=""12 12 12 15 14 15""/>", color, size);

        public static string TrashFile(string? color = null, int size = 24) => CreateSvg(
            @"<polyline points=""3 6 5 6 21 6""/><path d=""M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2""/><line x1=""10"" y1=""11"" x2=""10"" y2=""17""/><line x1=""14"" y1=""11"" x2=""14"" y2=""17""/>", color, size);

        public static string FilePdf(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z""/><polyline points=""14 2 14 8 20 8""/><path d=""M9 14h.01M9 17h3M15 14h.01""/>", color, size);

        public static string FileDoc(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z""/><polyline points=""14 2 14 8 20 8""/><line x1=""8"" y1=""13"" x2=""16"" y2=""13""/><line x1=""8"" y1=""17"" x2=""16"" y2=""17""/>", color, size);

        public static string FileXls(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z""/><polyline points=""14 2 14 8 20 8""/><path d=""M8 12h8M8 16h8M8 20h4""/>", color, size);

        public static string FileCsv(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z""/><polyline points=""14 2 14 8 20 8""/><path d=""M8 12h8M8 16h8""/>", color, size);

        public static string FileImage(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z""/><polyline points=""14 2 14 8 20 8""/><circle cx=""10"" cy=""13"" r=""2""/><path d=""M20 17l-4-4-4 4-2-2-2 2""/>", color, size);

        public static string FileVideo(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z""/><polyline points=""14 2 14 8 20 8""/><polygon points=""10 12 10 18 16 15 10 12""/>", color, size);

        public static string FileAudio(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z""/><polyline points=""14 2 14 8 20 8""/><path d=""M14 12v6a2 2 0 1 1-2-2v-4l2-2""/>", color, size);
    }
}
