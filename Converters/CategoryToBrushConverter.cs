using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using KnowledgeMapEditor.Models;

namespace KnowledgeMapEditor.Converters
{
    /// <summary>
    /// Перетворює значення NodeCategory у відповідний Brush з ресурсів.
    /// </summary>
    public class CategoryToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is not NodeCategory category)
                return Application.Current.Resources["NoteBrush"];

            var key = category switch
            {
                NodeCategory.Concept => "ConceptBrush",
                NodeCategory.Term => "TermBrush",
                NodeCategory.Question => "QuestionBrush",
                NodeCategory.Task => "TaskBrush",
                NodeCategory.Note => "NoteBrush",
                _ => "NoteBrush"
            };

            return Application.Current.Resources[key] ?? Brushes.Gray;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
