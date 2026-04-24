using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace KnowledgeMapEditor.Models
{
    /// <summary>
    /// Карта знань. Містить набір вузлів і зв'язків між ними.
    /// </summary>
    public class KnowledgeMap : INotifyPropertyChanged
    {
        private string _title = "Нова карта";
        private string _description = string.Empty;
        private DateTime _createdAt = DateTime.Now;
        private DateTime _modifiedAt = DateTime.Now;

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

        public DateTime CreatedAt
        {
            get => _createdAt;
            set { _createdAt = value; OnPropertyChanged(); }
        }

        public DateTime ModifiedAt
        {
            get => _modifiedAt;
            set { _modifiedAt = value; OnPropertyChanged(); }
        }

        public ObservableCollection<KnowledgeNode> Nodes { get; set; }
            = new ObservableCollection<KnowledgeNode>();

        public ObservableCollection<NodeConnection> Connections { get; set; }
            = new ObservableCollection<NodeConnection>();

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
