
using System.Globalization;
using System.Resources;
namespace ProjectManagementApp.Resources;
public static class Strings
{
    private static ResourceManager? _rm;
    public static ResourceManager ResourceManager =>
        _rm ??= new ResourceManager("ProjectManagementApp.Resources.Strings", typeof(Strings).Assembly);
    public static CultureInfo? Culture { get; set; }
    public static string Get(string key) =>
        ResourceManager.GetString(key, Culture) ?? $"[{key}]";
}