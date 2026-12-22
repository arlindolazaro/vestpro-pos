using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace VestPro.WPF.Converters
{
    /// <summary>
    /// Mostra o elemento quando o valor do enum (ou qualquer objecto) é IGUAL
    /// ao ConverterParameter (comparado como string). Uso:
    /// Visibility="{Binding Status, Converter={StaticResource EnumEqualsToVis}, ConverterParameter=Concluida}"
    /// </summary>
    public class EnumEqualsToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || parameter == null)
                return Visibility.Collapsed;

            return string.Equals(value.ToString(), parameter.ToString(), StringComparison.OrdinalIgnoreCase)
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}