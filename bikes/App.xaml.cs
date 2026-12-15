using System.Globalization;
using System.Windows;

namespace TradePractice
{
    internal partial class App : Application
    {
        partial void OnWindowCreated(MainWindow window);

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");
            CultureInfo.CurrentUICulture = CultureInfo.CurrentCulture;
            var window = new MainWindow();
            OnWindowCreated(window);
            window.Show();
        }
    }
}
