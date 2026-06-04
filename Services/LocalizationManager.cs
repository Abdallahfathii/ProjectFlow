using System;
using System.ComponentModel;
using System.Globalization;
using System.Threading;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;
using ProjectManagementApp.Resources;
namespace ProjectManagementApp.Services;
/// <summary>
/// Singleton that drives runtime culture switching (English / Arabic) and
/// FlowDirection updates across the entire app.
/// </summary>
public sealed class LocalizationManager : INotifyPropertyChanged
{
    public static LocalizationManager Instance { get; } = new();
    private LocalizationManager() { }
    public event PropertyChangedEventHandler? PropertyChanged;
    public event EventHandler? LanguageChanged;
    private string _currentLanguage = "en";
    public string CurrentLanguage
    {
        get => _currentLanguage;
        private set { _currentLanguage = value; OnPropertyChanged(nameof(CurrentLanguage)); OnPropertyChanged(nameof(CurrentFlowDirection)); }
    }
    public FlowDirection CurrentFlowDirection =>
        CurrentLanguage == "ar" ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
    public void SetLanguage(string lang)
    {
        if (string.IsNullOrWhiteSpace(lang)) lang = "en";
        var culture = new CultureInfo(lang == "ar" ? "ar-SA" : "en-US");
        Thread.CurrentThread.CurrentCulture   = culture;
        Thread.CurrentThread.CurrentUICulture = culture;
        CultureInfo.DefaultThreadCurrentCulture   = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
        Strings.Culture = culture;
        CurrentLanguage = lang;
        // Push FlowDirection to all open windows
        foreach (Window w in Application.Current.Windows)
            w.FlowDirection = CurrentFlowDirection;
        // Indexer notification — refreshes all {loc:Translate} bindings
        OnPropertyChanged("Item[]");
        LanguageChanged?.Invoke(this, EventArgs.Empty);
    }
    /// <summary> Indexer used by {loc:Translate Key=...} bindings. </summary>
    public string this[string key] => Strings.ResourceManager.GetString(key, Strings.Culture) ?? $"[{key}]";
    private void OnPropertyChanged(string name) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
/// <summary>
/// XAML markup extension: &lt;TextBlock Text="{loc:Translate Key=LoginTitle}"/&gt;.
/// Binds to LocalizationManager.Instance[Key] so it updates live.
/// </summary>
public sealed class TranslateExtension : MarkupExtension
{
    public string Key { get; set; } = "";
    public TranslateExtension() { }
    public TranslateExtension(string key) { Key = key; }
    public override object ProvideValue(IServiceProvider serviceProvider)
    {
        var b = new Binding($"[{Key}]")
        {
            Source = LocalizationManager.Instance,
            Mode   = BindingMode.OneWay
        };
        return b.ProvideValue(serviceProvider);
    }
}
