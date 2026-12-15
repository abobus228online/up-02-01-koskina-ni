using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace TradePractice
{
    internal partial class MainWindow : Window
    {
        internal Store Store { get; } = new Store();

        public MainWindow()
        {
            InitializeComponent();
            Ui.ConfigureWindow(this, "Вход");
            logo.Source = Ui.ReadImage(Path.Combine(Ui.ImageRoot, "icon.png"));
            ShowLogin();
        }

        private void ShowLogin()
        {
            fullName.Text = "";
            account.Visibility = Visibility.Collapsed;
            ShowPage(new AuthPage(this), Variant.Shop);
        }

        private void Logout_Click(object sender, RoutedEventArgs e) => ShowLogin();

        internal void OpenCatalog(Session session)
        {
            var page = new CatalogPage(this, session);
            fullName.Text = session.FullName;
            account.Visibility = Visibility.Visible;
            ShowPage(page, "Каталог товаров");
        }

        internal void ShowPage(Page page, string title)
        {
            Title = $"{title} — {Variant.Shop}";
            caption.Text = title;
            logo.Visibility = page is OrdersPage ? Visibility.Collapsed : Visibility.Visible;
            MainFrame.Navigate(page);
        }

        private void Frame_Navigated(object sender, NavigationEventArgs e)
        {
            while (MainFrame.CanGoBack) MainFrame.RemoveBackEntry();
        }
    }
}
