namespace WireFrame.UI.Icons;

public static partial class WfIcons
{
    /// <summary>
    /// Travel, Transport & Location icons
    /// </summary>
    public static class Travel
    {
        public static string Map(string? color = null, int size = 24) => CreateSvg(
            @"<polygon points=""1 6 1 22 8 18 16 22 23 18 23 2 16 6 8 2 1 6""/><line x1=""8"" y1=""2"" x2=""8"" y2=""18""/><line x1=""16"" y1=""6"" x2=""16"" y2=""22""/>", color, size);

        public static string MapPin(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M21 10c0 7-9 13-9 13s-9-6-9-13a9 9 0 0 1 18 0z""/><circle cx=""12"" cy=""10"" r=""3""/>", color, size);

        public static string MapMarker(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M21 10c0 7-9 13-9 13s-9-6-9-13a9 9 0 0 1 18 0z""/><circle cx=""12"" cy=""10"" r=""3""/>", color, size);

        public static string Location(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""12"" r=""10""/><circle cx=""12"" cy=""12"" r=""3""/>", color, size);

        public static string LocationOutline(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""12"" r=""10""/><path d=""M16.24 7.76A6 6 0 0 1 8.77 16.24M12 18l0 0""/>", color, size);

        public static string Directions(string? color = null, int size = 24) => CreateSvg(
            @"<polygon points=""3 11 22 2 13 21 11 13 3 11""/>", color, size);

        public static string Compass(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""12"" r=""10""/><polygon points=""16.24 7.76 14.12 14.12 7.76 16.24 9.88 9.88 16.24 7.76""/>", color, size);

        public static string Navigation(string? color = null, int size = 24) => CreateSvg(
            @"<polygon points=""3 11 22 2 13 21 11 13 3 11""/>", color, size);

        public static string Route(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""6"" cy=""19"" r=""3""/><path d=""M9 19h8.5a3.5 3.5 0 0 0 0-7h-11a3.5 3.5 0 0 1 0-7H15""/><circle cx=""18"" cy=""5"" r=""3""/>", color, size);

        public static string Car(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M19 17h2c.6 0 1-.4 1-1v-3c0-.9-.7-1.7-1.5-1.9C18.7 10.6 16 10 16 10s-1.3-1.4-2.2-2.3c-.5-.4-1.1-.7-1.8-.7H5c-.6 0-1.1.4-1.4.9l-1.4 2.9A3.7 3.7 0 0 0 2 12v4c0 .6.4 1 1 1h2""/><circle cx=""7"" cy=""17"" r=""2""/><path d=""M9 17h6""/><circle cx=""17"" cy=""17"" r=""2""/>", color, size);

        public static string Taxi(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M10 2h4M19 17h2c.6 0 1-.4 1-1v-3c0-.9-.7-1.7-1.5-1.9C18.7 10.6 16 10 16 10s-1.3-1.4-2.2-2.3c-.5-.4-1.1-.7-1.8-.7H5c-.6 0-1.1.4-1.4.9l-1.4 2.9A3.7 3.7 0 0 0 2 12v4c0 .6.4 1 1 1h2""/><circle cx=""7"" cy=""17"" r=""2""/><path d=""M9 17h6""/><circle cx=""17"" cy=""17"" r=""2""/>", color, size);

        public static string Bus(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M8 6v6M16 6v6""/><path d=""M2 12h19.6M18 18h3s.5-1.7.8-2.8c.1-.4.2-.8.2-1.2v-2.4c0-.3 0-.5-.1-.8-.1-.5-.2-1-.4-1.5-.3-.8-.7-1.3-1.5-1.3H4c-.8 0-1.2.5-1.5 1.3-.2.5-.3 1-.4 1.5C2 11.5 2 11.7 2 12v2.4c0 .4.1.8.2 1.2.3 1.1.8 2.8.8 2.8h3""/><circle cx=""7"" cy=""18"" r=""2""/><circle cx=""17"" cy=""18"" r=""2""/>", color, size);

        public static string Train(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""4"" y=""4"" width=""16"" height=""16"" rx=""2""/><path d=""M4 11h16M8 4v7M16 4v7""/><line x1=""8"" y1=""15"" x2=""8"" y2=""15.01""/><line x1=""16"" y1=""15"" x2=""16"" y2=""15.01""/><path d=""M8 19l-2 3M16 19l2 3""/>", color, size);

        public static string Subway(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""5"" y=""4"" width=""14"" height=""16"" rx=""2""/><path d=""M5 10h14""/><circle cx=""9"" cy=""16"" r=""1""/><circle cx=""15"" cy=""16"" r=""1""/><path d=""M9 20l-2 2M15 20l2 2""/>", color, size);

        public static string Bike(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""5.5"" cy=""17.5"" r=""3.5""/><circle cx=""18.5"" cy=""17.5"" r=""3.5""/><path d=""M15 6a1 1 0 1 0 0-2 1 1 0 0 0 0 2zm-3 11.5V14l-3-3 4-3 2 3h2""/>", color, size);

        public static string Scooter(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""5"" cy=""18"" r=""3""/><circle cx=""19"" cy=""18"" r=""3""/><path d=""M15 4a1 1 0 1 0 0-2 1 1 0 0 0 0 2zM5 15l4-9h6l4 9M8 18h8""/>", color, size);

        public static string Plane(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M17.8 19.2 16 11l3.5-3.5C21 6 21.5 4 21 3c-1-.5-3 0-4.5 1.5L13 8 4.8 6.2c-.5-.1-.9.1-1.1.5l-.3.5c-.2.5-.1 1 .3 1.3L9 12l-2 3H4l-1 1 3 2 2 3 1-1v-3l3-2 3.5 5.3c.3.4.8.5 1.3.3l.5-.2c.4-.3.6-.7.5-1.2z""/>", color, size);

        public static string Ship(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M2 21c.6.5 1.2 1 2.5 1 2.5 0 2.5-2 5-2 1.3 0 1.9.5 2.5 1 .6.5 1.2 1 2.5 1 2.5 0 2.5-2 5-2 1.3 0 1.9.5 2.5 1M19.38 20A11.6 11.6 0 0 0 21 14l-9-4-9 4c0 2.9.94 5.34 2.81 7.76""/><path d=""M19 13V7a2 2 0 0 0-2-2H7a2 2 0 0 0-2 2v6M12 10v4M12 2v3""/>", color, size);

        public static string Ferry(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M2 21c.6.5 1.2 1 2.5 1 2.5 0 2.5-2 5-2 1.3 0 1.9.5 2.5 1 .6.5 1.2 1 2.5 1 2.5 0 2.5-2 5-2 1.3 0 1.9.5 2.5 1M19.38 20A11.6 11.6 0 0 0 21 14l-9-4-9 4c0 2.9.94 5.34 2.81 7.76""/><path d=""M19 13V7a2 2 0 0 0-2-2H7a2 2 0 0 0-2 2v6""/>", color, size);

        public static string Parking(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""3"" y=""3"" width=""18"" height=""18"" rx=""2""/><path d=""M9 17V7h4a3 3 0 0 1 0 6H9""/>", color, size);

        public static string GasStation(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M3 2h10v18H3z""/><path d=""M7 2v18M3 8h10M20 8h-2.76a2 2 0 0 0-1.79 1.11L12 18h8l4-7.5V10a2 2 0 0 0-4-2z""/>", color, size);

        public static string TrafficLight(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""6"" y=""2"" width=""12"" height=""20"" rx=""2""/><circle cx=""12"" cy=""7"" r=""2""/><circle cx=""12"" cy=""12"" r=""2""/><circle cx=""12"" cy=""17"" r=""2""/>", color, size);
    }
}
