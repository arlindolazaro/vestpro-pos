using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Data;
using VestPro.Domain.Entities;

namespace VestPro.WPF.Converters;

public class SumQuantidadeConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is IEnumerable<ProdutoVariacao> variacoes)
            return variacoes.Sum(v => v.Quantidade).ToString();
        return "0";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
