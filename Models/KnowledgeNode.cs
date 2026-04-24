using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace KnowledgeMapEditor.Models
{
    /// <summary>
    /// Категорія (тип) вузла карти знань. Визначає кольорове оформлення.
    /// </summary>
    public enum NodeCategory
    {
        Concept = 0,    // Поняття (синій)
        Term = 1,       // Термін (зелений)
        Question = 2,   // Питання (помаранчевий)
        Task = 3,       // Задача (червоний)
        Note = 4        // Нотатка (сірий)
    }

    /// <summary>
    /// Вузол карти знань. Представляє окремий елемент інформації на карті.
    /// </summary>
    public class KnowledgeNode : INotifyPropertyChanged, IDataErrorInfo
    {
        private Guid _id = Guid.NewGuid();
        private string _title = string.Empty;
        private string _description = string.Empty;
        private NodeCategory _category = NodeCategory.Concept;
        private double _x;
        private double _y;
        private double _width = 160;
        private double _height = 80;
        private Guid? _parentId;

        public Guid Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }

        public string Title
        {
            get => _title;
            set { _title = value; OnPropertyChanged(); }
        }

        public string Description
        {
            get => _description;
            set { _description = value; OnPropertyChanged(); }
        }

        public NodeCategory Category
        {
            get => _category;
            set { _category = value; OnPropertyChanged(); }
        }

        public double X
        {
            get => _x;
            set { _x = value; OnPropertyChanged(); OnPropertyChanged(nameof(CenterX)); }
        }

        public double Y
        {
            get => _y;
            set { _y = value; OnPropertyChanged(); OnPropertyChanged(nameof(CenterY)); }
        }

        public double Width
        {
            get => _width;
            set { _width = value; OnPropertyChanged(); OnPropertyChanged(nameof(CenterX)); }
        }

        public double Height
        {
            get => _height;
            set { _height = value; OnPropertyChanged(); OnPropertyChanged(nameof(CenterY)); }
        }

        /// <summary>
        /// Ідентифікатор батьківського вузла. Null — якщо вузол кореневий.
        /// Використовується для ієрархічної структури (mind map).
        /// </summary>
        public Guid? ParentId
        {
            get => _parentId;
            set { _parentId = value; OnPropertyChanged(); }
        }

        [JsonIgnore]
        public double CenterX => X + Width / 2;

        [JsonIgnore]
        public double CenterY => Y + Height / 2;

        /// <summary>
        /// Перевірка валідності даних вузла.
        /// </summary>
        public bool IsValid()
        {
            return string.IsNullOrEmpty(this[nameof(Title)]);
        }

        public KnowledgeNode Clone()
        {
            return new KnowledgeNode
            {
                Id = Id,
                Title = Title,
                Description = Description,
                Category = Category,
                X = X,
                Y = Y,
                Width = Width,
                Height = Height,
                ParentId = ParentId
            };
        }

        public void CopyFrom(KnowledgeNode other)
        {
            Title = other.Title;
            Description = other.Description;
            Category = other.Category;
            X = other.X;
            Y = other.Y;
            Width = other.Width;
            Height = other.Height;
            ParentId = other.ParentId;
        }

        // IDataErrorInfo — валідація для Data Binding
        [JsonIgnore]
        public string Error => string.Empty;

        [JsonIgnore]
        public string this[string columnName]
        {
            get
            {
                return columnName switch
                {
                    nameof(Title) when string.IsNullOrWhiteSpace(Title)
                        => "Назва вузла є обов'язковою",
                    nameof(Title) when Title.Length > 100
                        => "Назва не може перевищувати 100 символів",
                    _ => string.Empty
                };
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
