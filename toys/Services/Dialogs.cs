using System.Windows;
using Microsoft.Win32;

namespace TradePractice
{
    internal static class Dialogs
    {
        public static bool Confirm(Window owner, string text) =>
            MessageBox.Show(owner, text, "Подтверждение", MessageBoxButton.YesNo,
                MessageBoxImage.Warning, MessageBoxResult.No) == MessageBoxResult.Yes;

        public static void Inform(Window owner, string text) =>
            MessageBox.Show(owner, text, "Готово", MessageBoxButton.OK, MessageBoxImage.Information);

        public static void Error(Window owner, string text) =>
            MessageBox.Show(owner, text, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

        public static string? ChoosePhoto(Window owner)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Выбор фотографии товара",
                Filter = "Изображения|*.png;*.jpg;*.jpeg;*.bmp|Все файлы|*.*"
            };
            return dialog.ShowDialog(owner) == true ? dialog.FileName : null;
        }
    }
}
