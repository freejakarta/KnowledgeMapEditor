using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace KnowledgeMapEditor.Converters
{
    /// <summary>
    /// Перетворює bool у Visibility (true -> Visible, false -> Collapsed).
    /// </summary>
    public class BoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool invert = parameter?.ToString() == "Invert";
            bool flag = value is bool b && b;
            if (invert) flag = !flag;
            return flag ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => value is Visibility v && v == Visibility.Visible;
    }
}
