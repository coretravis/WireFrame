using Microsoft.JSInterop;

namespace WireFrame.Examples.Services;

/// <summary>
/// Responsible for managing the app theme.
/// </summary>
public class ThemeService
{
    private readonly IJSRuntime _jsRuntime;
    public string CurrentTheme { get; private set; } = "theme.neo-light.css";

    public ThemeService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public async Task InitializeAsync()
    {
        var storedTheme = await _jsRuntime.InvokeAsync<string>("themeManager.getTheme");
        if (!string.IsNullOrEmpty(storedTheme))
        {
            CurrentTheme = storedTheme;
            await ApplyThemeAsync(CurrentTheme);
        }
    }

    public async Task ApplyThemeAsync(string themeFile)
    {
        CurrentTheme = themeFile;
        await _jsRuntime.InvokeVoidAsync("themeManager.setTheme", themeFile);
    }
}
