using System.Text.Json;
using Microsoft.JSInterop;

namespace UsersBlazorApp.Services;

/// <summary>
/// Service pour gérer le thème de l'application (clair/sombre)
/// </summary>
public class ThemeService
{
    private readonly IJSRuntime _jsRuntime;
    private bool _isDarkTheme = false;

    public event Action? OnThemeChanged;

    public ThemeService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    /// <summary>
    /// Indique si le thème sombre est activé
    /// </summary>
    public bool IsDarkTheme => _isDarkTheme;

    /// <summary>
    /// Bascule entre les thèmes clair et sombre
    /// </summary>
    public async Task ToggleThemeAsync()
    {
        _isDarkTheme = !_isDarkTheme;
        await SaveThemePreferenceAsync();
        await ApplyThemeAsync();
        OnThemeChanged?.Invoke();
    }

    /// <summary>
    /// Initialise le thème au démarrage de l'application
    /// </summary>
    public async Task InitializeThemeAsync()
    {
        await LoadThemePreferenceAsync();
        await ApplyThemeAsync();
    }

    /// <summary>
    /// Applique le thème actuel au DOM
    /// </summary>
    private async Task ApplyThemeAsync()
    {
        var themeClass = _isDarkTheme ? "dark-theme" : "";
        await _jsRuntime.InvokeVoidAsync("eval", $"document.body.className = '{themeClass}'");
    }

    /// <summary>
    /// Sauvegarde la préférence de thème dans le localStorage
    /// </summary>
    private async Task SaveThemePreferenceAsync()
    {
        await _jsRuntime.InvokeVoidAsync("eval", $"localStorage.setItem('themePreference', '{_isDarkTheme}')");
    }

    /// <summary>
    /// Charge la préférence de thème depuis le localStorage
    /// </summary>
    private async Task LoadThemePreferenceAsync()
    {
        try
        {
            var result = await _jsRuntime.InvokeAsync<string>("eval", "localStorage.getItem('themePreference')");
            if (bool.TryParse(result, out var isDark))
            {
                _isDarkTheme = isDark;
            }
        }
        catch
        {
            // En cas d'erreur, garder le thème par défaut (clair)
            _isDarkTheme = false;
        }
    }
}
