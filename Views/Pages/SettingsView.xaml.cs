using System.Windows;
using System.Windows.Controls;
using ProjectManagementApp.ViewModels;

namespace ProjectManagementApp.Views.Pages;

public partial class SettingsView : UserControl
{
    public SettingsView() { InitializeComponent(); }

    private void PbCurrent_Changed(object sender, RoutedEventArgs e)
    {
        if (DataContext is SettingsViewModel vm)
            vm.CurrentPassword = ((PasswordBox)sender).Password;
    }

    private void PbNew_Changed(object sender, RoutedEventArgs e)
    {
        if (DataContext is SettingsViewModel vm)
            vm.NewPassword = ((PasswordBox)sender).Password;
    }

    private void PbConfirm_Changed(object sender, RoutedEventArgs e)
    {
        if (DataContext is SettingsViewModel vm)
            vm.ConfirmPassword = ((PasswordBox)sender).Password;
    }
}
