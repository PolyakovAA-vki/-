using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Authoris.Commands;
using Authoris.Patterns;

namespace Authoris.ViewModels
{
    public class LoginViewModel : IScreenViewModel
    {
        private readonly MainViewModel _mainViewModel;
        private string _login = string.Empty;
        private string _password = string.Empty;
        private string _errorMessage = string.Empty;
        private bool _isClientRole = true;

        public string ScreenTitle => "Яндекс Еда — Вход в систему";

        public string Login
        {
            get => _login;
            set { _login = value; OnPropertyChanged(); }
        }

        public string Password
        {
            get => _password;
            set { _password = value; OnPropertyChanged(); }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(); }
        }

        public bool IsClientRole
        {
            get => _isClientRole;
            set
            {
                _isClientRole = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsCourierRole));
                OnPropertyChanged(nameof(LoginFieldLabel));
                ErrorMessage = string.Empty;
            }
        }

        public bool IsCourierRole
        {
            get => !_isClientRole;
            set => IsClientRole = !value;
        }

        public string LoginFieldLabel => IsClientRole ? "Email или телефон" : "Логин курьера";
        public string DatabaseInfo => $"База данных: {DbInitializer.CurrentServerName}";

        public ICommand LoginCommand { get; }
        public ICommand GoToRegisterCommand { get; }

        public event PropertyChangedEventHandler? PropertyChanged;

        public LoginViewModel(MainViewModel mainViewModel)
        {
            _mainViewModel = mainViewModel;
            LoginCommand = new RelayCommand(_ => DoLogin());
            GoToRegisterCommand = new RelayCommand(_ => _mainViewModel.Navigate(new RegisterScreenFactory()));
        }

        private void DoLogin()
        {
            ErrorMessage = string.Empty;
            string trimmedLogin = Login?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(trimmedLogin) || string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Заполните все поля";
                return;
            }

            using var context = new AppDbContext();

            if (IsClientRole)
            {
                var client = context.Clients.FirstOrDefault(c =>
                    (c.Email == trimmedLogin || c.Phone == trimmedLogin) && c.Password == Password);

                if (client == null)
                {
                    ErrorMessage = "Неверный Email/телефон или пароль клиента";
                    return;
                }

                _mainViewModel.CurrentCourier = null;
                _mainViewModel.CurrentClient = client;
                _mainViewModel.Navigate(new ClientScreenFactory());
            }
            else
            {
                var courier = context.Couriers.FirstOrDefault(c =>
                    c.Login == trimmedLogin && c.Password == Password);

                if (courier == null)
                {
                    ErrorMessage = "Неверный логин или пароль курьера";
                    return;
                }

                _mainViewModel.CurrentClient = null;
                _mainViewModel.CurrentCourier = courier;
                _mainViewModel.Navigate(new CourierScreenFactory());
            }
        }

        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
