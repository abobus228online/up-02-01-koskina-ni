using System;
using System.Data.Entity.Core;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace TradePractice
{
    internal abstract class EditWindow : Window
    {
        protected EditWindow()
        {
            Height = Math.Min(795, SystemParameters.WorkArea.Height - 30);
        }

        protected void Save_Click(object sender, RoutedEventArgs e)
        {
            Run(() =>
            {
                Save();
                DialogResult = true;
            });
        }

        protected abstract void Save();

        protected void Run(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex) when (ex is InvalidOperationException or IOException or SqlException or EntityException or
                DbUpdateException or UnauthorizedAccessException or NotSupportedException or FormatException)
            {
                var message = ex is SqlException or EntityException or DbUpdateException ?
                    "Не удалось сохранить запись. Проверьте подключение и обновите данные перед повтором." : ex.Message;
                Dialogs.Error(this, message);
            }
        }

        protected static int Selected(ComboBox combo, string field) => combo.SelectedValue is int id ? id :
            throw new InvalidOperationException($"Выберите значение в поле «{field}».");

        protected static string Required(TextBox input, string field) => string.IsNullOrWhiteSpace(input.Text) ?
            throw new InvalidOperationException($"Заполните поле «{field}».") : input.Text.Trim();
    }
}
