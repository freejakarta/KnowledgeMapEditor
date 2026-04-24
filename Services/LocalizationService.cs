using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading;

namespace KnowledgeMapEditor.Services
{
    public enum Language
    {
        Ukrainian,
        English
    }

    /// <summary>
    /// Сервіс локалізації інтерфейсу застосунку. Реалізований як синглтон
    /// для зручного доступу з XAML через прив'язку даних.
    /// </summary>
    public class LocalizationService : INotifyPropertyChanged
    {
        private static readonly LocalizationService _instance = new LocalizationService();
        public static LocalizationService Instance => _instance;

        private Language _currentLanguage = Language.Ukrainian;

        private readonly Dictionary<string, string> _ukStrings = new()
        {
            { "AppTitle", "Редактор карти знань" },
            { "File", "Файл" },
            { "NewMap", "Нова карта" },
            { "Open", "Відкрити" },
            { "Save", "Зберегти" },
            { "ExportPng", "Експорт у PNG" },
            { "Exit", "Вихід" },
            { "Edit", "Редагування" },
            { "AddNode", "Додати вузол" },
            { "DeleteNode", "Видалити вузол" },
            { "AddConnection", "Додати зв'язок" },
            { "Settings", "Налаштування" },
            { "Language", "Мова" },
            { "Theme", "Тема" },
            { "Light", "Світла" },
            { "Dark", "Темна" },
            { "Search", "Пошук..." },
            { "Title", "Назва" },
            { "Description", "Опис" },
            { "Category", "Категорія" },
            { "Cancel", "Скасувати" },
            { "OK", "Гаразд" },
            { "Concept", "Поняття" },
            { "Term", "Термін" },
            { "Question", "Питання" },
            { "Task", "Задача" },
            { "Note", "Нотатка" },
            { "Association", "Асоціація" },
            { "Hierarchy", "Ієрархія" },
            { "Dependency", "Залежність" },
            { "ConnectionType", "Тип зв'язку" },
            { "Label", "Мітка" },
            { "NodeCount", "Вузлів" },
            { "ConnectionCount", "Зв'язків" },
            { "Modified", "Остання зміна" }
        };

        private readonly Dictionary<string, string> _enStrings = new()
        {
            { "AppTitle", "Knowledge Map Editor" },
            { "File", "File" },
            { "NewMap", "New map" },
            { "Open", "Open" },
            { "Save", "Save" },
            { "ExportPng", "Export to PNG" },
            { "Exit", "Exit" },
            { "Edit", "Edit" },
            { "AddNode", "Add node" },
            { "DeleteNode", "Delete node" },
            { "AddConnection", "Add connection" },
            { "Settings", "Settings" },
            { "Language", "Language" },
            { "Theme", "Theme" },
            { "Light", "Light" },
            { "Dark", "Dark" },
            { "Search", "Search..." },
            { "Title", "Title" },
            { "Description", "Description" },
            { "Category", "Category" },
            { "Cancel", "Cancel" },
            { "OK", "OK" },
            { "Concept", "Concept" },
            { "Term", "Term" },
            { "Question", "Question" },
            { "Task", "Task" },
            { "Note", "Note" },
            { "Association", "Association" },
            { "Hierarchy", "Hierarchy" },
            { "Dependency", "Dependency" },
            { "ConnectionType", "Connection type" },
            { "Label", "Label" },
            { "NodeCount", "Nodes" },
            { "ConnectionCount", "Connections" },
            { "Modified", "Last modified" }
        };

        public Language CurrentLanguage
        {
            get => _currentLanguage;
            set
            {
                _currentLanguage = value;
                var cultureCode = value == Language.English ? "en-US" : "uk-UA";
                Thread.CurrentThread.CurrentCulture = new CultureInfo(cultureCode);
                Thread.CurrentThread.CurrentUICulture = new CultureInfo(cultureCode);
                OnPropertyChanged();
                // Сповіщуємо всі прив'язки через індексатор
                OnPropertyChanged("Item[]");
            }
        }

        /// <summary>
        /// Індексатор для отримання локалізованого рядка за ключем.
        /// Використовується для прив'язки у XAML: {Binding Localization[Title]}.
        /// </summary>
        public string this[string key]
        {
            get
            {
                var dict = _currentLanguage == Language.English ? _enStrings : _ukStrings;
                return dict.TryGetValue(key, out var value) ? value : $"[{key}]";
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
