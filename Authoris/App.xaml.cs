using System;
using System.Windows;

namespace Authoris
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                DbInitializer.Initialize();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не удалось подключиться к базе данных или выполнить автомиграцию.\n" +
                    $"Проверьте, что запущен SQL Server (localhost, DBSRV\\ZH2026 или LocalDB).\n\nПодробности: {ex.Message}",
                    "Ошибка инициализации БД",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                Shutdown();
            }
        }
    }
}
