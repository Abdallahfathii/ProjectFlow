using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
namespace ProjectManagementApp.Helpers;
/// <summary>
/// Attached behavior to two-way bind a PasswordBox to a string VM property
/// (PasswordBox.Password is not a DependencyProperty for security reasons).
///
/// Usage:  helpers:PasswordBoxHelper.BoundPassword="{Binding Password, Mode=TwoWay}"
///
/// Re-entrancy guarded: typing in the box updates the VM on EVERY keystroke
/// without needing the user to type twice or move focus.
/// </summary>
public static class PasswordBoxHelper
{
    public static readonly DependencyProperty BoundPasswordProperty =
        DependencyProperty.RegisterAttached(
            "BoundPassword",
            typeof(string),
            typeof(PasswordBoxHelper),
            new FrameworkPropertyMetadata(
                string.Empty,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                OnBoundPasswordChanged,
                null,
                false,
                UpdateSourceTrigger.PropertyChanged));
    private static readonly DependencyProperty IsHookedProperty =
        DependencyProperty.RegisterAttached("IsHooked", typeof(bool),
            typeof(PasswordBoxHelper), new PropertyMetadata(false));
    /// <summary>Guard flag while we propagate a value to avoid binding ping-pong.</summary>
    private static readonly DependencyProperty IsUpdatingProperty =
        DependencyProperty.RegisterAttached("IsUpdating", typeof(bool),
            typeof(PasswordBoxHelper), new PropertyMetadata(false));
    public static string GetBoundPassword(DependencyObject o) =>
        (string)o.GetValue(BoundPasswordProperty);
    public static void SetBoundPassword(DependencyObject o, string v) =>
        o.SetValue(BoundPasswordProperty, v);
    private static void OnBoundPasswordChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not PasswordBox pb) return;
        // Attach the PasswordChanged handler exactly once per PasswordBox
        if (!(bool)pb.GetValue(IsHookedProperty))
        {
            pb.SetValue(IsHookedProperty, true);
            pb.PasswordChanged += OnPasswordBoxPasswordChanged;
        }
        // If this DP change was caused by our own typing→VM push, ignore.
        if ((bool)pb.GetValue(IsUpdatingProperty)) return;
        var newPwd = (string)e.NewValue ?? string.Empty;
        if (pb.Password != newPwd)
        {
            pb.SetValue(IsUpdatingProperty, true);
            try { pb.Password = newPwd; }
            finally { pb.SetValue(IsUpdatingProperty, false); }
        }
    }
    private static void OnPasswordBoxPasswordChanged(object sender, RoutedEventArgs e)
    {
        if (sender is not PasswordBox pb) return;
        if ((bool)pb.GetValue(IsUpdatingProperty)) return;
        pb.SetValue(IsUpdatingProperty, true);
        try { SetBoundPassword(pb, pb.Password); }
        finally { pb.SetValue(IsUpdatingProperty, false); }
    }
}