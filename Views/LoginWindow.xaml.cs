using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ProjectManagementApp.ViewModels;

namespace ProjectManagementApp.Views;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
    }

    private void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is LoginViewModel vm && PwdBox is PasswordBox box)
            vm.Password = box.Password;
    }

    private void PwdBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            if (DataContext is LoginViewModel vm && PwdBox is PasswordBox box)
            {
                vm.Password = box.Password;
                if (vm.LoginCommand.CanExecute(null))
                    vm.LoginCommand.Execute(null);
            }
        }
    }
}
