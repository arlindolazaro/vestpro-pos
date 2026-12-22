using System;
using System.Globalization;
using System.IO;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace VestPro.WPF.Converters;

public class FotoPathToImageConverter : IValueConverter
{
    public object? Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not string path || string.IsNullOrEmpty(path)) return null;
        var full = Path.Combine(App.PastaImagens, path);
        if (!File.Exists(full)) return null;
        var img = new BitmapImage();
        img.BeginInit();
        img.UriSource = new Uri(full);
        img.CacheOption = BitmapCacheOption.OnLoad;
        img.DecodePixelWidth = 320;
        img.EndInit();
        img.Freeze();
        return img;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}