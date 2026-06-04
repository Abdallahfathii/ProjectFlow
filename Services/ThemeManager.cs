using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
namespace ProjectManagementApp.Services;
/// <summary>
/// A pair of light / dark color values for an accent.
/// </summary>
public record AccentColors(
    Color LightPrimary,  Color LightHover,  Color LightForeground,
    Color DarkPrimary,   Color DarkHover,   Color DarkForeground,
    Color SwatchPreview);
public class ThemeManager
{
    public string CurrentTheme  { get; private set; } = "Light";
    public string CurrentAccent { get; private set; } = "Indigo";
    /// <summary>The 5 selectable accent colors — each tuned for BOTH light and dark mode.</summary>
    public static readonly Dictionary<string, AccentColors> Accents = new()
    {
        ["Indigo"]  = new AccentColors(
            LightPrimary: C("#4F46E5"), LightHover: C("#4338CA"), LightForeground: Colors.White,
            DarkPrimary:  C("#818CF8"), DarkHover:  C("#A5B4FC"), DarkForeground:  C("#0B1220"),
            SwatchPreview: C("#6366F1")),
        ["Rose"]    = new AccentColors(
            LightPrimary: C("#E11D48"), LightHover: C("#BE123C"), LightForeground: Colors.White,
            DarkPrimary:  C("#FB7185"), DarkHover:  C("#FDA4AF"), DarkForeground:  C("#0B1220"),
            SwatchPreview: C("#F43F5E")),
        ["Emerald"] = new AccentColors(
            LightPrimary: C("#059669"), LightHover: C("#047857"), LightForeground: Colors.White,
            DarkPrimary:  C("#34D399"), DarkHover:  C("#6EE7B7"), DarkForeground:  C("#0B1220"),
            SwatchPreview: C("#10B981")),
        ["Amber"]   = new AccentColors(
            LightPrimary: C("#D97706"), LightHover: C("#B45309"), LightForeground: Colors.White,
            DarkPrimary:  C("#FBBF24"), DarkHover:  C("#FCD34D"), DarkForeground:  C("#0B1220"),
            SwatchPreview: C("#F59E0B")),
        ["Sky"]     = new AccentColors(
            LightPrimary: C("#0284C7"), LightHover: C("#0369A1"), LightForeground: Colors.White,
            DarkPrimary:  C("#38BDF8"), DarkHover:  C("#7DD3FC"), DarkForeground:  C("#0B1220"),
            SwatchPreview: C("#0EA5E9"))
    };
    private static Color C(string hex)
    {
        var c = (Color)ColorConverter.ConvertFromString(hex)!;
        return c;
    }
    /// <summary>Returns the swatch preview color for a named accent (used by the Settings page UI).</summary>
    public static Brush GetSwatch(string accent)
        => Accents.TryGetValue(accent, out var a)
           ? new SolidColorBrush(a.SwatchPreview)
           : Brushes.Gray;
    public void Apply(string theme)
    {
        CurrentTheme = theme;
        var uri = theme.Equals("Dark", StringComparison.OrdinalIgnoreCase)
            ? new Uri("Themes/DarkTheme.xaml",  UriKind.Relative)
            : new Uri("Themes/LightTheme.xaml", UriKind.Relative);
        var dict = new ResourceDictionary { Source = uri };
        var merged = Application.Current.Resources.MergedDictionaries;
        var old = merged.FirstOrDefault(d =>
            d.Source != null &&
            (d.Source.OriginalString.EndsWith("LightTheme.xaml", StringComparison.OrdinalIgnoreCase) ||
             d.Source.OriginalString.EndsWith("DarkTheme.xaml",  StringComparison.OrdinalIgnoreCase)));
        if (old != null) merged.Remove(old);
        merged.Insert(0, dict);
        // Re-apply accent on top of the new theme
        ApplyAccent(CurrentAccent);
    }
    public void Toggle() => Apply(CurrentTheme == "Light" ? "Dark" : "Light");
    public void SetAccent(string accent)
    {
        if (!Accents.ContainsKey(accent)) accent = "Indigo";
        CurrentAccent = accent;
        ApplyAccent(accent);
    }
    private void ApplyAccent(string accent)
    {
        if (!Accents.TryGetValue(accent, out var a)) a = Accents["Indigo"];
        var isDark = CurrentTheme.Equals("Dark", StringComparison.OrdinalIgnoreCase);
        var primary    = isDark ? a.DarkPrimary    : a.LightPrimary;
        var hover      = isDark ? a.DarkHover      : a.LightHover;
        var foreground = isDark ? a.DarkForeground : a.LightForeground;
        var res = Application.Current.Resources;
        res["PrimaryBrush"]           = Freeze(new SolidColorBrush(primary));
        res["PrimaryHoverBrush"]      = Freeze(new SolidColorBrush(hover));
        res["PrimaryForegroundBrush"] = Freeze(new SolidColorBrush(foreground));
        res["PrimaryColor"]           = primary;
        res["PrimaryHoverColor"]      = hover;
        res["PrimaryForegroundColor"] = foreground;
    }
    private static T Freeze<T>(T brush) where T : Freezable
    {
        if (brush.CanFreeze) brush.Freeze();
        return brush;
    }
}