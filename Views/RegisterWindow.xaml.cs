using System.Windows;
using System.Windows.Controls;
using ProjectManagementApp.ViewModels;

namespace ProjectManagementApp.Views;

public partial class RegisterWindow : Window
{
    public RegisterWindow() { InitializeComponent(); }

    private void PbPassword_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (DataContext is RegisterViewModel vm)
            vm.Password = ((PasswordBox)sender).Password;
    }

    private void PbConfirm_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (DataContext is RegisterViewModel vm)
            vm.Confirm = ((PasswordBox)sender).Password;
    }
}
