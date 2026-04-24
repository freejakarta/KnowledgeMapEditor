using System.Globalization;
using System.Threading;
using System.Windows;

namespace KnowledgeMapEditor
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            // Встановлюємо українську культуру за замовчуванням
            Thread.CurrentThread.CurrentCulture = new CultureInfo("uk-UA");
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("uk-UA");

            // Обробник необроблених виключень
            DispatcherUnhandledException += (sender, args) =>
            {
                MessageBox.Show(
                    $"Виникла непередбачувана помилка:\n{args.Exception.Message}",
                    "Помилка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                args.Handled = true;
            };

            base.OnStartup(e);
        }
    }
}
