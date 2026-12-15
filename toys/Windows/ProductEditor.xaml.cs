using System;
using System.Globalization;
using System.Data.Entity.Core;
using System.Data.SqlClient;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace TradePractice
{
    internal sealed partial class ProductEditor : EditWindow
    {
        private readonly Store store;
        private readonly Session session;
        private readonly Product? original;
        private BitmapSource? selectedPhoto;

        public ProductEditor(Window owner, Store store, Session session, Product? product)
        {
            InitializeComponent();
            Owner = owner;
            heading.Text = product is null ? "Добавление товара" : "Редактирование товара";
            Ui.ConfigureWindow(this, heading.Text);
            this.store = store;
            this.session = session;
            original = product;
            article.IsReadOnly = product is not null;
            category.ItemsSource = store.Categories();
            manufacturer.ItemsSource = store.Manufacturers();
            supplier.ItemsSource = store.Suppliers();
            unit.ItemsSource = store.Units();
            category.SelectedValue = product?.CategoryId;
            manufacturer.SelectedValue = product?.ManufacturerId;
            supplier.SelectedValue = product?.SupplierId;
            unit.SelectedValue = product?.UnitId;
            article.Text = product?.Article;
            name.Text = product?.Name;
            description.Text = product?.Description;
            price.Text = product?.Price.ToString("0.00");
            stock.Text = (product?.Stock ?? 0).ToString();
            discount.Text = (product?.Discount ?? 0).ToString("0.##");
            image.Source = Ui.Photo(product?.Photo);
        }

        private void ChoosePhoto_Click(object sender, RoutedEventArgs e)
        {
            Run(() =>
            {
                string? path = Dialogs.ChoosePhoto(this);
                if (path == null) return;
                selectedPhoto = Ui.ReadImage(path, resize: true);
                image.Source = selectedPhoto;
            });
        }

        protected override void Save()
        {
            string articleValue = Required(article, "Артикул");
            string nameValue = Required(name, "Наименование");
            int categoryId = Selected(category, "Категория");
            int makerId = Selected(manufacturer, "Производитель");
            int supplierId = Selected(supplier, "Поставщик");
            int unitId = Selected(unit, "Единица измерения");
            decimal priceValue = ReadAmount(price, "Цена", 99999999.99m);
            if (!byte.TryParse(discount.Text, out byte discountValue) || discountValue > 100)
                throw new InvalidOperationException("Скидка должна быть целым числом от 0 до 100.");
            if (!int.TryParse(stock.Text, NumberStyles.None, CultureInfo.CurrentCulture, out int stockValue))
                throw new InvalidOperationException("Введите целое неотрицательное количество товара.");

            string? photo = original?.Photo;
            string? newPath = null;
            if (selectedPhoto is not null)
            {
                Directory.CreateDirectory(Path.Combine(Ui.ImageRoot, "custom"));
                photo = $"custom/{Guid.NewGuid():N}.png";
                newPath = Path.Combine(Ui.ImageRoot, photo);
            }
            try
            {
                if (newPath is not null)
                {
                    var encoder = new PngBitmapEncoder();
                    encoder.Frames.Add(BitmapFrame.Create(selectedPhoto!));
                    using var file = File.Create(newPath);
                    encoder.Save(file);
                }
                store.SaveProduct(session, original?.Article, new ProductDraft(articleValue, nameValue, categoryId,
                    description.Text.Trim(), makerId, supplierId, priceValue, unitId, stockValue, discountValue, photo));
            }
            catch
            {
                if (newPath is not null) TryRemove(newPath);
                throw;
            }
            if (newPath is not null) RemoveUnusedPhoto(store, original?.Photo);
        }

        private static decimal ReadAmount(TextBox input, string field, decimal maximum)
        {
            const NumberStyles style = NumberStyles.AllowDecimalPoint;
            string text = input.Text.Trim().Replace('.', ',');
            if (!decimal.TryParse(text, style, CultureInfo.CurrentCulture, out decimal amount) ||
                amount < 0 || amount > maximum || amount != decimal.Round(amount, 2))
                throw new InvalidOperationException($"Поле «{field}» должно содержать число от 0 до {maximum} с точностью до сотых.");
            return amount;
        }

        public static void RemoveUnusedPhoto(Store store, string? photo)
        {
            if (photo == null || !photo.StartsWith("custom/", StringComparison.Ordinal)) return;
            string file = photo.Substring(7);
            if (file != Path.GetFileName(file) || !file.EndsWith(".png", StringComparison.Ordinal) ||
                !Guid.TryParseExact(Path.GetFileNameWithoutExtension(file), "N", out _)) return;
            try
            {
                if (!store.IsPhotoUsed(photo)) TryRemove(Path.Combine(Ui.ImageRoot, photo));
            }
            catch (Exception ex) when (ex is EntityException or SqlException)
            {
            }
        }

        private static void TryRemove(string path)
        {
            try
            {
                File.Delete(path);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
            }
        }
    }
}
