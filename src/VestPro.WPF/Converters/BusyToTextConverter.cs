using System.Globalization;
using System.Windows.Data;

namespace VestPro.WPF.Converters;

public class BusyToTextConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool isBusy && isBusy)
            return "A ENTRAR...";
        return "ENTRAR";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}