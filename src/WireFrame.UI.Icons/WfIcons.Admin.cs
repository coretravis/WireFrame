namespace WireFrame.UI.Icons;

public static partial class WfIcons
{
    /// <summary>
    /// Security & Admin (Ops) icons
    /// </summary>
    public static class Admin
    {
        public static string Settings(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""12"" r=""3""/><path d=""M12 1v6m0 6v10M1 12h6m6 0h10""/><path d=""M3.34 3.34l4.24 4.24m8.48 0 4.24-4.24m0 17.32-4.24-4.24m-8.48 0-4.24 4.24""/>", color, size);

        public static string Cog(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""12"" r=""3""/><path d=""M12 1v6m0 6v10M1 12h6m6 0h10""/>", color, size);

        public static string SettingsAdvanced(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M12.22 2h-.44a2 2 0 0 0-2 2v.18a2 2 0 0 1-1 1.73l-.43.25a2 2 0 0 1-2 0l-.15-.08a2 2 0 0 0-2.73.73l-.22.38a2 2 0 0 0 .73 2.73l.15.1a2 2 0 0 1 1 1.72v.51a2 2 0 0 1-1 1.74l-.15.09a2 2 0 0 0-.73 2.73l.22.38a2 2 0 0 0 2.73.73l.15-.08a2 2 0 0 1 2 0l.43.25a2 2 0 0 1 1 1.73V20a2 2 0 0 0 2 2h.44a2 2 0 0 0 2-2v-.18a2 2 0 0 1 1-1.73l.43-.25a2 2 0 0 1 2 0l.15.08a2 2 0 0 0 2.73-.73l.22-.39a2 2 0 0 0-.73-2.73l-.15-.08a2 2 0 0 1-1-1.74v-.5a2 2 0 0 1 1-1.74l.15-.09a2 2 0 0 0 .73-2.73l-.22-.38a2 2 0 0 0-2.73-.73l-.15.08a2 2 0 0 1-2 0l-.43-.25a2 2 0 0 1-1-1.73V4a2 2 0 0 0-2-2z""/><circle cx=""12"" cy=""12"" r=""3""/>", color, size);

        public static string Administrator(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M12 2L2 7l10 5 10-5-10-5z""/><path d=""M2 17l10 5 10-5M2 12l10 5 10-5""/><circle cx=""12"" cy=""12"" r=""2""/>", color, size);

        public static string Sudo(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M12 2L2 7l10 5 10-5-10-5z""/><path d=""M2 17l10 5 10-5M2 12l10 5 10-5""/><path d=""M10 10l2 2 4-4""/>", color, size);

        public static string Logs(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""3"" y=""3"" width=""18"" height=""18"" rx=""2""/><path d=""M7 7h10M7 12h10M7 17h7""/>", color, size);

        public static string Monitor(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""2"" y=""3"" width=""20"" height=""14"" rx=""2"" ry=""2""/><line x1=""8"" y1=""21"" x2=""16"" y2=""21""/><line x1=""12"" y1=""17"" x2=""12"" y2=""21""/><path d=""M7 9l2 2 4-4""/>", color, size);

        public static string EyeMonitor(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z""/><circle cx=""12"" cy=""12"" r=""3""/><path d=""M12 9v6""/>", color, size);

        public static string Audit(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z""/><polyline points=""14 2 14 8 20 8""/><path d=""M9 13l2 2 4-4""/>", color, size);

        public static string Backup(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M19 18a3 3 0 0 0 0-6h-1.26A8 8 0 1 0 4 16h15z""/><polyline points=""9 15 12 12 15 15""/><line x1=""12"" y1=""12"" x2=""12"" y2=""21""/>", color, size);

        public static string Restore(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M19 18a3 3 0 0 0 0-6h-1.26A8 8 0 1 0 4 16h15z""/><polyline points=""9 17 12 20 15 17""/><line x1=""12"" y1=""20"" x2=""12"" y2=""11""/>", color, size);

        public static string Snapshot(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""3"" y=""3"" width=""18"" height=""18"" rx=""2""/><circle cx=""8.5"" cy=""8.5"" r=""1.5""/><path d=""M20.4 14.5L16 10 4 20""/>", color, size);

        public static string ScheduleBackup(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""12"" r=""10""/><polyline points=""12 6 12 12 16 14""/><path d=""M19 18a3 3 0 0 0 0-6h-.5""/>", color, size);

        public static string Escalate(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""12"" r=""10""/><polyline points=""16 12 12 8 8 12""/><line x1=""12"" y1=""16"" x2=""12"" y2=""8""/>", color, size);

        public static string Root(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""2"" y=""7"" width=""20"" height=""14"" rx=""2"" ry=""2""/><path d=""M16 21V5a2 2 0 0 0-2-2h-4a2 2 0 0 0-2 2v16""/><circle cx=""12"" cy=""14"" r=""2""/>", color, size);

        public static string Permissions(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""3"" y=""11"" width=""18"" height=""11"" rx=""2"" ry=""2""/><path d=""M7 11V7a5 5 0 0 1 10 0v4""/><path d=""M12 17v-3""/>", color, size);

        public static string Roles(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M17 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2""/><circle cx=""9"" cy=""7"" r=""4""/><path d=""M23 21v-2a4 4 0 0 0-3-3.87M16 3.13a4 4 0 0 1 0 7.75""/>", color, size);
    }
}
