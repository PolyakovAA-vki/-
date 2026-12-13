using System.ComponentModel;
using System.Runtime.CompilerServices;
using Authoris.Models;
using Authoris.Patterns;

namespace Authoris.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private object _currentViewModel = null!;
        private string _windowTitle = "Яндекс Еда — Отслеживание заказов";

        public Client? CurrentClient { get; set; }
        public Courier? CurrentCourier { get; set; }

        public object CurrentViewModel
        {
            get => _currentViewModel;
            set
            {
                _currentViewModel = value;
                OnPropertyChanged();
            }
        }

        public string WindowTitle
        {
            get => _windowTitle;
            set
            {
                _windowTitle = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public MainViewModel()
        {
            Navigate(new LoginScreenFactory());
        }

        public void Navigate(ScreenFactory factory)
        {
            factory.OpenScreen(this);
        }

        public void Logout()
        {
            CurrentClient = null;
            CurrentCourier = null;
            Navigate(new LoginScreenFactory());
        }

        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
