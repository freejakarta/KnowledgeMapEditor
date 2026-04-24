using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace KnowledgeMapEditor.Models
{
    /// <summary>
    /// Тип зв'язку між вузлами карти знань.
    /// </summary>
    public enum ConnectionType
    {
        Association = 0,    // Асоціація (звичайна лінія)
        Hierarchy = 1,      // Ієрархія (стрілка)
        Dependency = 2      // Залежність (пунктирна лінія зі стрілкою)
    }

    /// <summary>
    /// Зв'язок між двома вузлами карти знань.
    /// </summary>
    public class NodeConnection : INotifyPropertyChanged
    {
        private Guid _id = Guid.NewGuid();
        private Guid _sourceNodeId;
        private Guid _targetNodeId;
        private ConnectionType _type = ConnectionType.Association;
        private string _label = string.Empty;

        public Guid Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }

        public Guid SourceNodeId
        {
            get => _sourceNodeId;
            set { _sourceNodeId = value; OnPropertyChanged(); }
        }

        public Guid TargetNodeId
        {
            get => _targetNodeId;
            set { _targetNodeId = value; OnPropertyChanged(); }
        }

        public ConnectionType Type
        {
            get => _type;
            set { _type = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Текстова мітка зв'язку (необов'язкова).
        /// </summary>
        public string Label
        {
            get => _label;
            set { _label = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
