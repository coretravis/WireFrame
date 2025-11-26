namespace WireFrame.UI.Icons;

public static partial class WfIcons
{
    /// <summary>
    /// Communication & Social icons
    /// </summary>
    public static class Communication
    {
        public static string Chat(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M21 15a2 2 0 0 1-2 2H7l-4 4V5a2 2 0 0 1 2-2h14a2 2 0 0 1 2 2z""/>", color, size);

        public static string ChatBubble(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M21 15a2 2 0 0 1-2 2H7l-4 4V5a2 2 0 0 1 2-2h14a2 2 0 0 1 2 2z""/>", color, size);

        public static string Comment(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M21 15a2 2 0 0 1-2 2H7l-4 4V5a2 2 0 0 1 2-2h14a2 2 0 0 1 2 2z""/>", color, size);

        public static string CommentAdd(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M21 15a2 2 0 0 1-2 2H7l-4 4V5a2 2 0 0 1 2-2h14a2 2 0 0 1 2 2z""/><line x1=""9"" y1=""10"" x2=""15"" y2=""10""/><line x1=""12"" y1=""7"" x2=""12"" y2=""13""/>", color, size);

        public static string Message(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M4 4h16c1.1 0 2 .9 2 2v12c0 1.1-.9 2-2 2H4c-1.1 0-2-.9-2-2V6c0-1.1.9-2 2-2z""/><polyline points=""22,6 12,13 2,6""/>", color, size);

        public static string Send(string? color = null, int size = 24) => CreateSvg(
            @"<line x1=""22"" y1=""2"" x2=""11"" y2=""13""/><polygon points=""22 2 15 22 11 13 2 9 22 2""/>", color, size);

        public static string Inbox(string? color = null, int size = 24) => CreateSvg(
            @"<polyline points=""22 12 16 12 14 15 10 15 8 12 2 12""/><path d=""M5.45 5.11 2 12v6a2 2 0 0 0 2 2h16a2 2 0 0 0 2-2v-6l-3.45-6.89A2 2 0 0 0 16.76 4H7.24a2 2 0 0 0-1.79 1.11z""/>", color, size);

        public static string Outbox(string? color = null, int size = 24) => CreateSvg(
            @"<polyline points=""22 12 16 12 14 15 10 15 8 12 2 12""/><path d=""M5.45 5.11 2 12v6a2 2 0 0 0 2 2h16a2 2 0 0 0 2-2v-6l-3.45-6.89A2 2 0 0 0 16.76 4H7.24a2 2 0 0 0-1.79 1.11z""/><line x1=""12"" y1=""7"" x2=""12"" y2=""12""/><polyline points=""8 9 12 5 16 9""/>", color, size);

        public static string Mail(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M4 4h16c1.1 0 2 .9 2 2v12c0 1.1-.9 2-2 2H4c-1.1 0-2-.9-2-2V6c0-1.1.9-2 2-2z""/><polyline points=""22,6 12,13 2,6""/>", color, size);

        public static string MailOpen(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M4 4h16c1.1 0 2 .9 2 2v12c0 1.1-.9 2-2 2H4c-1.1 0-2-.9-2-2V6c0-1.1.9-2 2-2z""/><polyline points=""22,6 12,13 2,6""/>", color, size);

        public static string MailRead(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M4 4h16c1.1 0 2 .9 2 2v12c0 1.1-.9 2-2 2H4c-1.1 0-2-.9-2-2V6c0-1.1.9-2 2-2z""/><polyline points=""22,6 12,13 2,6""/><polyline points=""8 10 12 14 16 10""/>", color, size);

        public static string Phone(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M22 16.92v3a2 2 0 0 1-2.18 2 19.79 19.79 0 0 1-8.63-3.07 19.5 19.5 0 0 1-6-6 19.79 19.79 0 0 1-3.07-8.67A2 2 0 0 1 4.11 2h3a2 2 0 0 1 2 1.72 12.84 12.84 0 0 0 .7 2.81 2 2 0 0 1-.45 2.11L8.09 9.91a16 16 0 0 0 6 6l1.27-1.27a2 2 0 0 1 2.11-.45 12.84 12.84 0 0 0 2.81.7A2 2 0 0 1 22 16.92z""/>", color, size);

        public static string Call(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M22 16.92v3a2 2 0 0 1-2.18 2 19.79 19.79 0 0 1-8.63-3.07 19.5 19.5 0 0 1-6-6 19.79 19.79 0 0 1-3.07-8.67A2 2 0 0 1 4.11 2h3a2 2 0 0 1 2 1.72 12.84 12.84 0 0 0 .7 2.81 2 2 0 0 1-.45 2.11L8.09 9.91a16 16 0 0 0 6 6l1.27-1.27a2 2 0 0 1 2.11-.45 12.84 12.84 0 0 0 2.81.7A2 2 0 0 1 22 16.92z""/>", color, size);

        public static string VideoCall(string? color = null, int size = 24) => CreateSvg(
            @"<polygon points=""23 7 16 12 23 17 23 7""/><rect x=""1"" y=""5"" width=""15"" height=""14"" rx=""2"" ry=""2""/>", color, size);

        public static string Megaphone(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""m3 11 18-5v12L3 14v-3z""/><path d=""M11.6 16.8a3 3 0 1 1-5.8-1.6""/>", color, size);

        public static string Announcement(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""m3 11 18-5v12L3 14v-3z""/><path d=""M11.6 16.8a3 3 0 1 1-5.8-1.6""/>", color, size);

        public static string Mention(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M12 8v5l3 3""/><path d=""M3.05 11a9 9 0 1 1 .5 4m-.5 5v-5h5""/>", color, size);

        public static string Reply(string? color = null, int size = 24) => CreateSvg(
            @"<polyline points=""9 17 4 12 9 7""/><path d=""M20 18v-2a4 4 0 0 0-4-4H4""/>", color, size);

        public static string ReplyAll(string? color = null, int size = 24) => CreateSvg(
            @"<polyline points=""7 17 2 12 7 7""/><polyline points=""12 17 7 12 12 7""/><path d=""M22 18v-2a4 4 0 0 0-4-4H7""/>", color, size);

        public static string Forward(string? color = null, int size = 24) => CreateSvg(
            @"<polyline points=""15 17 20 12 15 7""/><path d=""M4 18v-2a4 4 0 0 1 4-4h12""/>", color, size);

        public static string Share(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""18"" cy=""5"" r=""3""/><circle cx=""6"" cy=""12"" r=""3""/><circle cx=""18"" cy=""19"" r=""3""/><line x1=""8.59"" y1=""13.51"" x2=""15.42"" y2=""17.49""/><line x1=""15.41"" y1=""6.51"" x2=""8.59"" y2=""10.49""/>", color, size);

        public static string Broadcast(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""12"" r=""2""/><path d=""M16.24 7.76a6 6 0 0 1 0 8.49m-8.48-.01a6 6 0 0 1 0-8.49m11.31-2.82a10 10 0 0 1 0 14.14m-14.14 0a10 10 0 0 1 0-14.14""/>", color, size);

        public static string Rss(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M4 11a9 9 0 0 1 9 9""/><path d=""M4 4a16 16 0 0 1 16 16""/><circle cx=""5"" cy=""19"" r=""1""/>", color, size);
    }
}
