using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace VestPro.WPF.Converters;

/// <summary>
/// Converte uma string hex (ex: "#FF5733") para System.Windows.Media.Color.
/// Devolve Colors.LightGray se o valor for nulo ou inválido.
/// </summary>
public class HexToColorConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values.Length > 0 && values[0] is string hex && !string.IsNullOrWhiteSpace(hex))
        {
            try
            {
                var color = (Color)ColorConverter.ConvertFromString(hex);
                return color;
            }
            catch { /* fallback */ }
        }
        return Colors.LightGray;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
