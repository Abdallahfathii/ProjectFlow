using System;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using ProjectManagementApp.Models;
namespace ProjectManagementApp.Helpers;
public class BoolToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type t, object p, CultureInfo c)
        => (value is bool b && b) ? Visibility.Visible : Visibility.Collapsed;
    public object ConvertBack(object value, Type t, object p, CultureInfo c)
        => value is Visibility v && v == Visibility.Visible;
}
public class InverseBoolConverter : IValueConverter
{
    public object Convert(object value, Type t, object p, CultureInfo c)     => !(value is bool b && b);
    public object ConvertBack(object value, Type t, object p, CultureInfo c) => !(value is bool b && b);
}
public class StatusToBrushConverter : IValueConverter
{
    public object Convert(object value, Type t, object p, CultureInfo c)
    {
        return value switch
        {
            ProjectStatus.Planning    => new SolidColorBrush(Color.FromRgb(0x0E, 0xA5, 0xE9)),
            ProjectStatus.InProgress  => new SolidColorBrush(Color.FromRgb(0x63, 0x66, 0xF1)),
            ProjectStatus.Completed   => new SolidColorBrush(Color.FromRgb(0x10, 0xB9, 0x81)),
            ProjectStatus.OnHold      => new SolidColorBrush(Color.FromRgb(0xF5, 0x9E, 0x0B)),
            ProjectStatus.Cancelled   => new SolidColorBrush(Color.FromRgb(0xF4, 0x3F, 0x5E)),
            TaskItemStatus.Done       => new SolidColorBrush(Color.FromRgb(0x10, 0xB9, 0x81)),
            TaskItemStatus.InProgress => new SolidColorBrush(Color.FromRgb(0x63, 0x66, 0xF1)),
            TaskItemStatus.Review     => new SolidColorBrush(Color.FromRgb(0xF5, 0x9E, 0x0B)),
            TaskItemStatus.ToDo       => new SolidColorBrush(Color.FromRgb(0x64, 0x74, 0x8B)),
            _ => Brushes.Gray
        };
    }
    public object ConvertBack(object value, Type t, object p, CultureInfo c) => Binding.DoNothing;
}
public class PriorityToBrushConverter : IValueConverter
{
    public object Convert(object value, Type t, object p, CultureInfo c)
    {
        return value switch
        {
            Priority.Low      => new SolidColorBrush(Color.FromRgb(0x94, 0xA3, 0xB8)),
            Priority.Medium   => new SolidColorBrush(Color.FromRgb(0x0E, 0xA5, 0xE9)),
            Priority.High     => new SolidColorBrush(Color.FromRgb(0xF5, 0x9E, 0x0B)),
            Priority.Critical => new SolidColorBrush(Color.FromRgb(0xF4, 0x3F, 0x5E)),
            _ => Brushes.Gray
        };
    }
    public object ConvertBack(object value, Type t, object p, CultureInfo c) => Binding.DoNothing;
}
public class StringEmptyToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type t, object p, CultureInfo c)
        => string.IsNullOrWhiteSpace(value as string) ? Visibility.Collapsed : Visibility.Visible;
    public object ConvertBack(object value, Type t, object p, CultureInfo c) => Binding.DoNothing;
}
/// <summary>Visible when value is NOT null; Collapsed when null.</summary>
public class NullToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type t, object p, CultureInfo c)
        => value == null ? Visibility.Collapsed : Visibility.Visible;
    public object ConvertBack(object value, Type t, object p, CultureInfo c) => Binding.DoNothing;
}
/// <summary>Picks Visible only if value (object) equals parameter (string).</summary>
public class EqualsConverter : IValueConverter
{
    public object Convert(object value, Type t, object p, CultureInfo c)
        => object.Equals(value?.ToString(), p?.ToString());
    public object ConvertBack(object value, Type t, object p, CultureInfo c)
        => (value is bool b && b) ? p! : Binding.DoNothing;
}
/// <summary>Converts a file path → BitmapImage with CacheOption=OnLoad so the file isn't locked.</summary>
public class PathToImageConverter : IValueConverter
{
    public object? Convert(object value, Type t, object p, CultureInfo c)
    {
        var path = value as string;
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path)) return null;
        try
        {
            var bmp = new BitmapImage();
            bmp.BeginInit();
            bmp.CacheOption  = BitmapCacheOption.OnLoad;
            bmp.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
            bmp.UriSource = new Uri(path, UriKind.Absolute);
            bmp.EndInit();
            bmp.Freeze();
            return bmp;
        }
        catch { return null; }
    }
    public object ConvertBack(object value, Type t, object p, CultureInfo c) => Binding.DoNothing;
}
/// <summary>True for non-null reference / non-empty string. Useful with BoolToVisibility.</summary>
public class HasValueConverter : IValueConverter
{
    public object Convert(object value, Type t, object p, CultureInfo c)
    {
        if (value == null) return false;
        if (value is string s) return !string.IsNullOrWhiteSpace(s);
        return true;
    }
    public object ConvertBack(object value, Type t, object p, CultureInfo c) => Binding.DoNothing;
}
