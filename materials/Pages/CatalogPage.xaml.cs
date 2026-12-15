using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace TradePractice
{
    internal partial class CatalogPage : ShopPage
    {
        private readonly Session session;
        private List<Product> products;

        public CatalogPage(MainWindow owner, Session session) : base(owner)
        {
            InitializeComponent();
            this.session = session;
            products = store.Products();
            tools.Visibility = session.CanBrowseOrders ? Visibility.Visible : Visibility.Collapsed;
            productActions.Visibility = session.CanManage ? Visibility.Visible : Visibility.Collapsed;
            filterLabel.Text = Variant.FilterLabel;
            var sorting = new List<string> { "По умолчанию", "Остаток ↑", "Остаток ↓", "Цена ↑", "Цена ↓" };
            sorting.AddRange(new[] { "Скидка ↑", "Скидка ↓" });
            sorter.ItemsSource = sorting;
            sorter.SelectedIndex = 0;
            ShowCatalog();
        }

        private void ShowCatalog()
        {
            var previous = filter.SelectedItem as string;
            var names = products.Select(Variant.FilterValue).Distinct().OrderBy(value => value).ToArray();
            filter.ItemsSource = names.Prepend(Variant.FilterAll).ToArray();
            filter.SelectedItem = previous != null && names.Contains(previous) ? previous : Variant.FilterAll;
            RenderProducts();
        }

        private void FiltersChanged(object sender, RoutedEventArgs e)
        {
            if (IsLoaded) RenderProducts();
        }

        private void RenderProducts()
        {
            var terms = search.Text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            var activeFilter = filter.SelectedIndex > 0 ? filter.SelectedItem as string : null;
            var rows = products.Where(product =>
            {
                string searchable = string.Join(" ", product.Article, product.Name, product.Category, product.Description,
                    product.Supplier, product.Manufacturer, product.Unit);
                return terms.All(term => searchable.IndexOf(term, StringComparison.CurrentCultureIgnoreCase) >= 0) &&
                    (activeFilter is null || activeFilter == Variant.FilterValue(product));
            });
            rows = sorter.SelectedIndex switch
            {
                1 => rows.OrderBy(p => p.Stock),
                2 => rows.OrderByDescending(p => p.Stock),
                3 => rows.OrderBy(p => p.Price),
                4 => rows.OrderByDescending(p => p.Price),
                5 => rows.OrderBy(p => p.Discount),
                6 => rows.OrderByDescending(p => p.Discount),
                _ => rows
            };
            catalog.ItemsSource = rows.ToList();
            count.Text = catalog.Items.Count == 0 ? "Товары не найдены" : $"Товаров в списке: {catalog.Items.Count}";
        }

        private void ItemKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) OpenItem(sender, e);
        }

        private void OpenItem(object sender, RoutedEventArgs e)
        {
            if (!session.CanManage || sender is not ListBox list || list.SelectedItem is null) return;
            e.Handled = true;
            EditProduct_Click(sender, e);
        }

        private void AddProduct_Click(object sender, RoutedEventArgs e) => Run(() => EditProduct(null));
        private void EditProduct_Click(object sender, RoutedEventArgs e) => Run(() => EditProduct(SelectedProduct()));
        private void DeleteProduct_Click(object sender, RoutedEventArgs e) => Run(DeleteSelectedProduct);

        private Product SelectedProduct() => catalog.SelectedItem as Product ??
            throw new InvalidOperationException("Выберите товар в списке.");

        private void EditProduct(Product? product)
        {
            var editor = new ProductEditor(owner, store, session, product);
            if (editor.ShowDialog() != true) return;
            ReloadCatalog();
            Inform("Товар сохранён.");
        }

        private void DeleteSelectedProduct()
        {
            var product = SelectedProduct();
            if (!Confirm($"Удалить товар «{product.Name}»?")) return;
            store.DeleteProduct(session, product.Article);
            ProductEditor.RemoveUnusedPhoto(store, product.Photo);
            ReloadCatalog();
            Inform("Товар удалён.");
        }

        internal void ReloadCatalog()
        {
            products = store.Products();
            ShowCatalog();
        }

        private void Orders_Click(object sender, RoutedEventArgs e) => Run(() =>
        {
            owner.ShowPage(new OrdersPage(owner, session, this), "Заказы");
        });
    }
}
