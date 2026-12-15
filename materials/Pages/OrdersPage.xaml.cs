using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace TradePractice
{
    internal partial class OrdersPage : ShopPage
    {
        private readonly Session session;
        private readonly CatalogPage previous;

        public OrdersPage(MainWindow owner, Session session, CatalogPage previous) : base(owner)
        {
            InitializeComponent();
            this.session = session;
            this.previous = previous;
            orderActions.Visibility = session.CanManage ? Visibility.Visible : Visibility.Collapsed;
            ShowOrders();
        }

        private void Back_Click(object sender, RoutedEventArgs e) => Run(() =>
        {
            previous.ReloadCatalog();
            owner.ShowPage(previous, "Каталог товаров");
        });

        private void ItemKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) OpenItem(sender, e);
        }

        private void OpenItem(object sender, RoutedEventArgs e)
        {
            if (!session.CanManage || sender is not ListBox list || list.SelectedItem is null) return;
            e.Handled = true;
            EditOrder_Click(sender, e);
        }

        private void AddOrder_Click(object sender, RoutedEventArgs e) => Run(() => EditOrder(null));
        private void EditOrder_Click(object sender, RoutedEventArgs e) => Run(() => EditOrder(SelectedOrder()));

        private void ShowOrders()
        {
            orders.ItemsSource = store.Orders(session);
            emptyOrders.Visibility = orders.Items.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private OrderRow SelectedOrder() => orders.SelectedItem as OrderRow ??
            throw new InvalidOperationException("Выберите заказ в списке.");

        private void DeleteOrder_Click(object sender, RoutedEventArgs e) => Run(() =>
        {
            var order = SelectedOrder();
            if (!Confirm($"Удалить заказ № {order.Id} и его позиции?")) return;
            store.DeleteOrder(session, order.Id);
            ShowOrders();
            Inform("Заказ удалён.");
        });

        private void EditOrder(OrderRow? order)
        {
            var editor = new OrderEditor(owner, store, session, order);
            if (editor.ShowDialog() != true) return;
            ShowOrders();
            Inform("Заказ сохранён.");
        }
    }
}
