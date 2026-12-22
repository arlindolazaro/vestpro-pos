using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Data;
using VestPro.Domain.Entities;

namespace VestPro.WPF.Converters
{
    public class CategoryColorConverter : IValueConverter
    {
        public static CategoryColorConverter Instance = new CategoryColorConverter();

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Categoria categoria)
                return GetColorForCategory(categoria.Nome);

            if (value is string nomeCategoria)
                return GetColorForCategory(nomeCategoria);

            return "#1565C0";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }

        private string GetColorForCategory(string nome)
        {
            var colorMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["Chinelos"] = "#FF6B6B",
                ["Sapatos"] = "#4ECDC4",
                ["Tênis"] = "#45B7D1",
                ["Botas"] = "#96CEB4",
                ["Sandálias"] = "#FFB347",
                ["Sapatilhas"] = "#A8E6CF",
                ["Mocassins"] = "#FF8A5C",
                ["Oxford"] = "#6C5B7B",
                ["Biqueira"] = "#F8B500",
                ["Esportivo"] = "#00B894",
                ["Social"] = "#6C5CE7",
                ["Casual"] = "#00CEC9",
                ["Praia"] = "#FDCB6E",
                ["Festa"] = "#E17055",
                ["Trabalho"] = "#0984E3"
            };

            if (colorMap.ContainsKey(nome))
                return colorMap[nome];

            var defaultColors = new[]
            {
                "#E74C3C", "#3498DB", "#2ECC71", "#F39C12",
                "#9B59B6", "#1ABC9C", "#E67E22", "#E84393"
            };

            var hash = Math.Abs(nome.GetHashCode());
            return defaultColors[hash % defaultColors.Length];
        }
    }
}