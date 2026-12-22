using System;
using System.Globalization;
using System.Windows.Data;

namespace VestPro.WPF.Converters;

public class PercentageToWidthConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values.Length == 2 &&
            values[0] is decimal receita &&
            values[1] is decimal maximo &&
            maximo > 0)
        {
            var larguraMaxima = parameter is string s && double.TryParse(s, out var d) ? d : 220.0;
            return (double)(receita / maximo) * larguraMaxima;
        }
        return 0.0;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}