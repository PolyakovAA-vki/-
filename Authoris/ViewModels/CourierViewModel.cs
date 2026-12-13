using System.ComponentModel;

namespace Authoris.ViewModels;

public class CourierViewModel(MainViewModel mainViewModel) : Patterns.IScreenViewModel
{
    public string ScreenTitle => "Рабочее место курьера";
    public event PropertyChangedEventHandler? PropertyChanged { add { } remove { } }
}
