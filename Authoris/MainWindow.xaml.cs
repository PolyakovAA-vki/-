using System.Windows;
using Authoris.ViewModels;

namespace Authoris
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}
