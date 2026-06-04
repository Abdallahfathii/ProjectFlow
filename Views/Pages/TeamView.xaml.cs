using System.Windows;
using System.Windows.Controls;
using ProjectManagementApp.ViewModels;

namespace ProjectManagementApp.Views.Pages;

public partial class TeamView : UserControl
{
    public TeamView()
    {
        InitializeComponent();
        DataContextChanged += (_, _) =>
        {
            if (DataContext is TeamViewModel vm)
                Dispatcher.BeginInvoke(new System.Action(vm.Reload));
        };
    }

    private void PbMemberPassword_Changed(object sender, RoutedEventArgs e)
    {
        if (DataContext is TeamViewModel vm && vm.Editing != null)
            vm.Editing.Password = ((PasswordBox)sender).Password;
    }
}