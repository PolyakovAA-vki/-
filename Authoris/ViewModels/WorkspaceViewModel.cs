using System.ComponentModel;

namespace Authoris.ViewModels;

public class WorkspaceViewModel(MainViewModel mainViewModel) : Patterns.IScreenViewModel
{
    public string ScreenTitle => "Рабочее место клиента";
    public event PropertyChangedEventHandler? PropertyChanged { add { } remove { } }
}
