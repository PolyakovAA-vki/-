using System.Windows;
using System.Windows.Controls;
using Authoris.ViewModels;

namespace Authoris.Views
{
    public partial class LoginView : UserControl
    {
        public LoginView()
        {
            InitializeComponent();
        }

        private void PassBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is LoginViewModel vm)
            {
                vm.Password = PassBox.Password;
            }
        }
    }
}