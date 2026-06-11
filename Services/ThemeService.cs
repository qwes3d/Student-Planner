using Microsoft.JSInterop;

public class ThemeService
{
    private readonly IJSRuntime _js;

    public ThemeService(IJSRuntime js)
    {
        _js = js;
    }

    public async Task<bool> GetThemeAsync()
    {
        var value = await _js.InvokeAsync<string>("localStorage.getItem", "darkMode");

        return value == "true";
    }

    public async Task SetThemeAsync(bool isDark)
    {
        await _js.InvokeVoidAsync(
            "localStorage.setItem",
            "darkMode",
            isDark ? "true" : "false"
        );
    }
}