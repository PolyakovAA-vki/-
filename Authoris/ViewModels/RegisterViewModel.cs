using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Authoris.Commands;
using Authoris.Models;
using Authoris.Patterns;

namespace Authoris.ViewModels
{
    public class RegisterViewModel : IScreenViewModel
    {
        private readonly MainViewModel _mainViewModel;
        private string _name = string.Empty;
        private string _phone = string.Empty;
        private string _email = string.Empty;
        private string _password1 = string.Empty;
        private string _password2 = string.Empty;
        private string _errorMessage = string.Empty;

        public string ScreenTitle => "Яндекс Еда — Регистрация клиента";

        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        public string Phone
        {
            get => _phone;
            set { _phone = value; OnPropertyChanged(); }
        }

        public string Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(); }
        }

        public string Password1
        {
            get => _password1;
            set { _password1 = value; OnPropertyChanged(); }
        }

        public string Password2
        {
            get => _password2;
            set { _password2 = value; OnPropertyChanged(); }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(); }
        }

        public ICommand RegisterCommand { get; }
        public ICommand GoToLoginCommand { get; }

        public event PropertyChangedEventHandler? PropertyChanged;

        public RegisterViewModel(MainViewModel mainViewModel)
        {
            _mainViewModel = mainViewModel;
            RegisterCommand = new RelayCommand(_ => DoRegister());
            GoToLoginCommand = new RelayCommand(_ => _mainViewModel.Navigate(new LoginScreenFactory()));
        }

        private void DoRegister()
        {
            ErrorMessage = string.Empty;

            string name = Name?.Trim() ?? string.Empty;
            string phone = Phone?.Trim() ?? string.Empty;
            string email = Email?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(phone) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(Password1) ||
                string.IsNullOrWhiteSpace(Password2))
            {
                ErrorMessage = "Заполните все поля";
                return;
            }

            if (!email.Contains('@') || !email.Contains('.'))
            {
                ErrorMessage = "Введите корректный Email";
                return;
            }

            if (Password1.Length < 4)
            {
                ErrorMessage = "Пароль должен быть не короче 4 символов";
                return;
            }

            if (Password1 != Password2)
            {
                ErrorMessage = "Пароли не совпадают";
                return;
            }

            using var context = new AppDbContext();

            if (context.Clients.Any(c => c.Email == email))
            {
                ErrorMessage = "Такой Email уже зарегистрирован";
                return;
            }

            if (context.Clients.Any(c => c.Phone == phone))
            {
                ErrorMessage = "Такой телефон уже зарегистрирован";
                return;
            }

            var client = new Client
            {
                Name = name,
                Phone = phone,
                Email = email,
                Password = Password1
            };

            context.Clients.Add(client);
            context.SaveChanges();

            _mainViewModel.CurrentCourier = null;
            _mainViewModel.CurrentClient = client;
            _mainViewModel.Navigate(new ClientScreenFactory());
        }

        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
