using System;
using System.Linq;
using System.Windows;

namespace KnowledgeMapEditor.Services
{
    public enum Theme
    {
        Light,
        Dark
    }

    /// <summary>
    /// Сервіс перемикання теми оформлення застосунку.
    /// Реалізовано через підміну ресурсного словника кольорів.
    /// </summary>
    public static class ThemeService
    {
        private static Theme _current = Theme.Light;

        public static Theme Current => _current;

        public static void SetTheme(Theme theme)
        {
            var resources = Application.Current.Resources.MergedDictionaries;

            var oldTheme = resources.FirstOrDefault(d =>
                d.Source?.OriginalString.Contains("Colors") == true);
            if (oldTheme != null)
                resources.Remove(oldTheme);

            var newUri = theme == Theme.Dark
                ? new Uri("/Resources/Colors.Dark.xaml", UriKind.Relative)
                : new Uri("/Resources/Colors.xaml", UriKind.Relative);

            resources.Insert(0, new ResourceDictionary { Source = newUri });
            _current = theme;
        }
    }
}
