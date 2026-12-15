using System;
using System.Windows;
using System.Windows.Controls;

namespace TradePractice
{
    internal partial class AuthPage : ShopPage
    {
        public AuthPage(MainWindow owner) : base(owner)
        {
            InitializeComponent();
            Loaded += (_, _) => login.Focus();
        }

        private void Login_Click(object sender, RoutedEventArgs e) => Run(() =>
        {
            if (string.IsNullOrWhiteSpace(login.Text) || password.Password.Length == 0)
                throw new InvalidOperationException("Введите логин и пароль.");
            var identity = store.Authenticate(login.Text.Trim(), password.Password);
            if (identity is null)
                throw new InvalidOperationException("Логин или пароль указан неверно. Проверьте данные и повторите вход.");
            owner.OpenCatalog(identity);
        });

        private void Guest_Click(object sender, RoutedEventArgs e) =>
            Run(() => owner.OpenCatalog(new Session(Role.Guest, "Гость")));
    }
}
