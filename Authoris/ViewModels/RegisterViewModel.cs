using System.ComponentModel;

namespace Authoris.ViewModels;

public class RegisterViewModel(MainViewModel mainViewModel) : Patterns.IScreenViewModel
{
    public string ScreenTitle => "Регистрация";
    public event PropertyChangedEventHandler? PropertyChanged { add { } remove { } }
}
