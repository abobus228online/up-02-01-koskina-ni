using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace TradePractice
{
    internal static class Ui
    {
        public static string ImageRoot => Path.Combine(AppContext.BaseDirectory, "images");

        public static BitmapSource ReadImage(string path, bool resize = false)
        {
            var picture = new BitmapImage();
            picture.BeginInit();
            picture.UriSource = new Uri(path, UriKind.Absolute);
            picture.CacheOption = BitmapCacheOption.OnLoad;
            picture.EndInit();
            if (!resize) return picture;
            double scale = Math.Min(1, Math.Min(300.0 / picture.PixelWidth, 200.0 / picture.PixelHeight));
            return scale == 1 ? picture : new TransformedBitmap(picture, new ScaleTransform(scale, scale));
        }

        public static BitmapSource Photo(string? name)
        {
            if (!string.IsNullOrWhiteSpace(name))
            {
                try
                {
                    return ReadImage(Path.Combine(ImageRoot, name!));
                }
                catch (Exception ex) when (ex is IOException or NotSupportedException or ArgumentException or FormatException)
                {
                }
            }
            return ReadImage(Path.Combine(ImageRoot, "picture.png"));
        }

        public static void ConfigureWindow(Window window, string caption)
        {
            window.Title = $"{caption} — {Variant.Shop}";
            window.Icon = ReadImage(Path.Combine(ImageRoot, "icon.ico"));
        }
    }
}
