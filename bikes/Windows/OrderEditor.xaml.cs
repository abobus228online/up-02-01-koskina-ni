using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace TradePractice
{
    internal sealed partial class OrderEditor : EditWindow
    {
        private readonly Store store;
        private readonly Session session;
        private readonly OrderRow? original;
        private readonly List<OrderItem> items;

        public OrderEditor(Window owner, Store store, Session session, OrderRow? order)
        {
            InitializeComponent();
            Owner = owner;
            heading.Text = order is null ? "Добавление заказа" : "Редактирование заказа";
            Ui.ConfigureWindow(this, heading.Text);
            this.store = store;
            this.session = session;
            original = order;
            if (order is not null)
            {
                idRow.Visibility = Visibility.Visible;
                recordId.Text = order.Id.ToString();
            }
            var statuses = store.Statuses();
            status.ItemsSource = statuses;
            status.SelectedValue = order?.StatusId ?? statuses.First(x => x.Name == "Новый").Id;
            pickup.ItemsSource = store.PickupPoints();
            pickup.SelectedValue = order?.PickupPointId;
            ordered.SelectedDate = order?.OrderedOn ?? DateTime.Today;
            delivery.SelectedDate = order?.DeliveryOn ?? DateTime.Today;
            customer.ItemsSource = store.Customers(order?.CustomerId);
            customer.SelectedValue = order?.CustomerId;
            pickupCode.Text = order?.PickupCode.ToString();
            items = order?.Items.ToList() ?? new List<OrderItem>();
            selector.ItemsSource = store.Products().Select(p => new
            {
                p.Article,
                ArticleLabel = $"{p.Article} | {p.Name}"
            }).ToList();
            Refresh();
        }

        private void AddPosition_Click(object sender, RoutedEventArgs e)
        {
            Run(() =>
            {
                if (selector.SelectedValue is not string article)
                    throw new InvalidOperationException("Выберите товар.");
                if (!int.TryParse(quantity.Text, out int value) || value <= 0)
                    throw new InvalidOperationException("Укажите положительное целое количество позиции.");
                items.RemoveAll(item => item.Article == article);
                items.Add(new OrderItem(article, value));
                Refresh();
            });
        }

        private void RemovePosition_Click(object sender, RoutedEventArgs e)
        {
            Run(() =>
            {
                if (positions.SelectedItem is not OrderItem chosen)
                    throw new InvalidOperationException("Выберите позицию в списке.");
                items.Remove(chosen);
                Refresh();
            });
        }

        private void PositionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (positions.SelectedItem is not OrderItem chosen) return;
            selector.SelectedValue = chosen.Article;
            quantity.Text = chosen.Quantity.ToString();
        }

        private void Refresh() => positions.ItemsSource = items.OrderBy(x => x.Article).ToArray();

        protected override void Save()
        {
            if (ordered.SelectedDate is not DateTime start || delivery.SelectedDate is not DateTime end)
                throw new InvalidOperationException("Выберите корректные даты заказа и выдачи.");
            if (end < start) throw new InvalidOperationException("Дата выдачи не может быть раньше даты заказа.");
            if (items.Count == 0) throw new InvalidOperationException("Добавьте хотя бы одну позицию заказа.");
            if (!int.TryParse(pickupCode.Text, out int code) || code <= 0)
                throw new InvalidOperationException("Введите положительное целое число в поле «Код выдачи».");
            store.SaveOrder(session, original?.Id,
                new OrderDraft(Selected(status, "Статус заказа"), Selected(pickup, "Адрес пункта выдачи"),
                    Selected(customer, "Покупатель"), code, start, end, items));
        }
    }
}
