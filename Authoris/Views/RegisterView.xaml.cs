using System.Windows;
using System.Windows.Controls;
using Authoris.ViewModels;

namespace Authoris.Views
{
    public partial class RegisterView : UserControl
    {
        public RegisterView()
        {
            InitializeComponent();
        }

        private void Pass1_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is RegisterViewModel vm)
                vm.Password1 = Pass1.Password;
        }

        private void Pass2_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is RegisterViewModel vm)
                vm.Password2 = Pass2.Password;
        }
    }
}