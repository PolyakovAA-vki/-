using System.ComponentModel;
using Authoris.ViewModels;

namespace Authoris.Patterns
{
    public interface IScreenViewModel : INotifyPropertyChanged
    {
        string ScreenTitle { get; }
    }
    public abstract class ScreenFactory
    {
        protected abstract IScreenViewModel CreateViewModel(MainViewModel mainViewModel);

        public void OpenScreen(MainViewModel mainViewModel)
        {
            IScreenViewModel viewModel = CreateViewModel(mainViewModel);
            mainViewModel.WindowTitle = viewModel.ScreenTitle;
            mainViewModel.CurrentViewModel = viewModel;
        }
    }

    public class LoginScreenFactory : ScreenFactory
    {
        protected override IScreenViewModel CreateViewModel(MainViewModel mainViewModel)
        {
            return new LoginViewModel(mainViewModel);
        }
    }

    public class RegisterScreenFactory : ScreenFactory
    {
        protected override IScreenViewModel CreateViewModel(MainViewModel mainViewModel)
        {
            return new RegisterViewModel(mainViewModel);
        }
    }

    public class ClientScreenFactory : ScreenFactory
    {
        protected override IScreenViewModel CreateViewModel(MainViewModel mainViewModel)
        {
            return new WorkspaceViewModel(mainViewModel);
        }
    }

    public class CourierScreenFactory : ScreenFactory
    {
        protected override IScreenViewModel CreateViewModel(MainViewModel mainViewModel)
        {
            return new CourierViewModel(mainViewModel);
        }
    }
}
