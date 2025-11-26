namespace WireFrame.UI.Icons;

/// <summary>
/// Static icon classes for WireFrame UI. Each category contains properties that return SVG markup.
/// </summary>
public static partial class WfIcons
{
    private static string CreateSvg(string content, string? color = null, int size = 24)
    {
        var c = color ?? "currentColor";
        return $@"<svg width=""{size}"" height=""{size}"" viewBox=""0 0 24 24"" fill=""none"" stroke=""{c}"" stroke-width=""2"" stroke-linecap=""round"" stroke-linejoin=""round"">{content}</svg>";
    }
}
