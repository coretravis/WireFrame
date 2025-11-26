namespace WireFrame.UI.Icons;

public static partial class WfIcons
{
    /// <summary>
    /// Commerce & Finance icons
    /// </summary>
    public static class Commerce
    {
        public static string Cart(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""9"" cy=""21"" r=""1""/><circle cx=""20"" cy=""21"" r=""1""/><path d=""M1 1h4l2.68 13.39a2 2 0 0 0 2 1.61h9.72a2 2 0 0 0 2-1.61L23 6H6""/>", color, size);

        public static string CartPlus(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""9"" cy=""21"" r=""1""/><circle cx=""20"" cy=""21"" r=""1""/><path d=""M1 1h4l2.68 13.39a2 2 0 0 0 2 1.61h9.72a2 2 0 0 0 2-1.61L23 6H6""/><line x1=""12"" y1=""9"" x2=""12"" y2=""13""/><line x1=""10"" y1=""11"" x2=""14"" y2=""11""/>", color, size);

        public static string CartMinus(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""9"" cy=""21"" r=""1""/><circle cx=""20"" cy=""21"" r=""1""/><path d=""M1 1h4l2.68 13.39a2 2 0 0 0 2 1.61h9.72a2 2 0 0 0 2-1.61L23 6H6""/><line x1=""10"" y1=""11"" x2=""14"" y2=""11""/>", color, size);

        public static string Bag(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M6 2 3 6v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2V6l-3-4z""/><line x1=""3"" y1=""6"" x2=""21"" y2=""6""/><path d=""M16 10a4 4 0 0 1-8 0""/>", color, size);

        public static string Store(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""m2 7 4.41-4.41A2 2 0 0 1 7.83 2h8.34a2 2 0 0 1 1.42.59L22 7""/><path d=""M4 12v8a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2v-8""/><path d=""M15 22v-4a2 2 0 0 0-2-2h-2a2 2 0 0 0-2 2v4""/><path d=""M2 7h20""/><path d=""M22 7v3a2 2 0 0 1-2 2v0a2.7 2.7 0 0 1-1.59-.63.7.7 0 0 0-.82 0A2.7 2.7 0 0 1 16 12a2.7 2.7 0 0 1-1.59-.63.7.7 0 0 0-.82 0A2.7 2.7 0 0 1 12 12a2.7 2.7 0 0 1-1.59-.63.7.7 0 0 0-.82 0A2.7 2.7 0 0 1 8 12a2.7 2.7 0 0 1-1.59-.63.7.7 0 0 0-.82 0A2.7 2.7 0 0 1 4 12v0a2 2 0 0 1-2-2V7""/>", color, size);

        public static string Storefront(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""m2 7 4.41-4.41A2 2 0 0 1 7.83 2h8.34a2 2 0 0 1 1.42.59L22 7""/><path d=""M4 12v8a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2v-8""/><path d=""M15 22v-4a2 2 0 0 0-2-2h-2a2 2 0 0 0-2 2v4""/><path d=""M2 7h20""/><path d=""M22 7v3a2 2 0 0 1-2 2v0a2.7 2.7 0 0 1-1.59-.63.7.7 0 0 0-.82 0A2.7 2.7 0 0 1 16 12a2.7 2.7 0 0 1-1.59-.63.7.7 0 0 0-.82 0A2.7 2.7 0 0 1 12 12a2.7 2.7 0 0 1-1.59-.63.7.7 0 0 0-.82 0A2.7 2.7 0 0 1 8 12a2.7 2.7 0 0 1-1.59-.63.7.7 0 0 0-.82 0A2.7 2.7 0 0 1 4 12v0a2 2 0 0 1-2-2V7""/>", color, size);

        public static string Tag(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M20.59 13.41l-7.17 7.17a2 2 0 0 1-2.83 0L2 12V2h10l8.59 8.59a2 2 0 0 1 0 2.82z""/><line x1=""7"" y1=""7"" x2=""7.01"" y2=""7""/>", color, size);

        public static string Sale(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M20.59 13.41l-7.17 7.17a2 2 0 0 1-2.83 0L2 12V2h10l8.59 8.59a2 2 0 0 1 0 2.82z""/><circle cx=""7"" cy=""7"" r=""1""/><path d=""M8 16l8-8""/>", color, size);

        public static string PriceTag(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M20.59 13.41l-7.17 7.17a2 2 0 0 1-2.83 0L2 12V2h10l8.59 8.59a2 2 0 0 1 0 2.82z""/><line x1=""7"" y1=""7"" x2=""7.01"" y2=""7""/>", color, size);

        public static string Wallet(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M21 12V7H5a2 2 0 0 1 0-4h14v4""/><path d=""M3 5v14a2 2 0 0 0 2 2h16v-5""/><path d=""M18 12a2 2 0 0 0 0 4h4v-4Z""/>", color, size);

        public static string CreditCard(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""1"" y=""4"" width=""22"" height=""16"" rx=""2"" ry=""2""/><line x1=""1"" y1=""10"" x2=""23"" y2=""10""/>", color, size);

        public static string Bank(string? color = null, int size = 24) => CreateSvg(
            @"<line x1=""3"" y1=""9"" x2=""21"" y2=""9""/><path d=""M3 21h18""/><path d=""M5 9v12""/><path d=""M9 9v12""/><path d=""M15 9v12""/><path d=""M19 9v12""/><path d=""m2 9 10-7 10 7""/>", color, size);

        public static string Coin(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""12"" r=""8""/><path d=""M12 2v20""/><path d=""M2 12h20""/>", color, size);

        public static string MoneyBill(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""2"" y=""5"" width=""20"" height=""14"" rx=""2""/><circle cx=""12"" cy=""12"" r=""3""/><path d=""M2 9h.01""/><path d=""M22 9h.01""/><path d=""M2 15h.01""/><path d=""M22 15h.01""/>", color, size);

        public static string Invoice(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z""/><polyline points=""14 2 14 8 20 8""/><line x1=""16"" y1=""13"" x2=""8"" y2=""13""/><line x1=""16"" y1=""17"" x2=""8"" y2=""17""/><polyline points=""10 9 9 9 8 9""/>", color, size);

        public static string Receipt(string? color = null, int size = 24) => CreateSvg(
            @"<path d=""M4 2v20l2-1 2 1 2-1 2 1 2-1 2 1 2-1 2 1V2l-2 1-2-1-2 1-2-1-2 1-2-1-2 1-2-1z""/><line x1=""8"" y1=""8"" x2=""16"" y2=""8""/><line x1=""8"" y1=""12"" x2=""16"" y2=""12""/><line x1=""8"" y1=""16"" x2=""12"" y2=""16""/>", color, size);

        public static string Transaction(string? color = null, int size = 24) => CreateSvg(
            @"<polyline points=""17 1 21 5 17 9""/><path d=""M3 11V9a4 4 0 0 1 4-4h14""/><polyline points=""7 23 3 19 7 15""/><path d=""M21 13v2a4 4 0 0 1-4 4H3""/>", color, size);

        public static string Refund(string? color = null, int size = 24) => CreateSvg(
            @"<circle cx=""12"" cy=""12"" r=""8""/><polyline points=""12 8 8 12 12 16""/><line x1=""16"" y1=""12"" x2=""8"" y2=""12""/>", color, size);

        public static string Gift(string? color = null, int size = 24) => CreateSvg(
            @"<polyline points=""20 12 20 22 4 22 4 12""/><rect x=""2"" y=""7"" width=""20"" height=""5""/><line x1=""12"" y1=""22"" x2=""12"" y2=""7""/><path d=""M12 7H7.5a2.5 2.5 0 0 1 0-5C11 2 12 7 12 7z""/><path d=""M12 7h4.5a2.5 2.5 0 0 0 0-5C13 2 12 7 12 7z""/>", color, size);

        public static string Coupon(string? color = null, int size = 24) => CreateSvg(
            @"<rect x=""2"" y=""5"" width=""20"" height=""14"" rx=""2""/><path d=""M2 10h20""/><circle cx=""7"" cy=""15"" r=""1""/><circle cx=""12"" cy=""15"" r=""1""/><circle cx=""17"" cy=""15"" r=""1""/>", color, size);
    }
}
