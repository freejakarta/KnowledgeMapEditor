using System;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using KnowledgeMapEditor.Models;
using KnowledgeMapEditor.Services;

namespace KnowledgeMapEditor.ViewModels
{
    /// <summary>
    /// Головна ViewModel застосунку. Відповідає за стан поточної карти,
    /// виділений вузол, команди CRUD-операцій, пошук та фільтрацію.
    /// </summary>
    public class MainViewModel : ViewModelBase
    {
        public MapService MapService { get; }
        public LocalizationService Localization => LocalizationService.Instance;

        private KnowledgeNode? _selectedNode;
        private NodeConnection? _selectedConnection;
        private string _searchText = string.Empty;
        private bool _isConnectionMode;
        private KnowledgeNode? _connectionStartNode;

        public KnowledgeMap CurrentMap => MapService.CurrentMap;

        public ICollectionView NodesView { get; }

        public KnowledgeNode? SelectedNode
        {
            get => _selectedNode;
            set
            {
                if (SetProperty(ref _selectedNode, value))
                {
                    OnPropertyChanged(nameof(HasSelectedNode));
                }
            }
        }

        public NodeConnection? SelectedConnection
        {
            get => _selectedConnection;
            set => SetProperty(ref _selectedConnection, value);
        }

        public bool HasSelectedNode => _selectedNode != null;

        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                    NodesView.Refresh();
            }
        }

        public bool IsConnectionMode
        {
            get => _isConnectionMode;
            set
            {
                if (SetProperty(ref _isConnectionMode, value) && !value)
                    _connectionStartNode = null;
            }
        }

        // ========== Команди ==========

        public RelayCommand AddNodeCommand { get; }
        public RelayCommand EditNodeCommand { get; }
        public RelayCommand DeleteNodeCommand { get; }
        public RelayCommand ToggleConnectionModeCommand { get; }
        public RelayCommand DeleteConnectionCommand { get; }
        public RelayCommand NewMapCommand { get; }
        public RelayCommand SetUkrainianCommand { get; }
        public RelayCommand SetEnglishCommand { get; }
        public RelayCommand SetLightThemeCommand { get; }
        public RelayCommand SetDarkThemeCommand { get; }

        public MainViewModel()
        {
            MapService = new MapService();
            NodesView = CollectionViewSource.GetDefaultView(MapService.CurrentMap.Nodes);
            NodesView.Filter = FilterNode;

            // Оновлюємо статистику при зміні колекцій
            MapService.CurrentMap.Nodes.CollectionChanged += (_, _) =>
                OnPropertyChanged(nameof(CurrentMap));
            MapService.CurrentMap.Connections.CollectionChanged += (_, _) =>
                OnPropertyChanged(nameof(CurrentMap));

            AddNodeCommand = new RelayCommand(_ => ExecuteAddNode());
            EditNodeCommand = new RelayCommand(_ => ExecuteEditNode(), _ => HasSelectedNode);
            DeleteNodeCommand = new RelayCommand(_ => ExecuteDeleteNode(), _ => HasSelectedNode);
            ToggleConnectionModeCommand = new RelayCommand(_ => IsConnectionMode = !IsConnectionMode);
            DeleteConnectionCommand = new RelayCommand(
                _ => ExecuteDeleteConnection(),
                _ => SelectedConnection != null);

            NewMapCommand = new RelayCommand(_ => ExecuteNewMap());

            SetUkrainianCommand = new RelayCommand(
                _ => Localization.CurrentLanguage = Language.Ukrainian);
            SetEnglishCommand = new RelayCommand(
                _ => Localization.CurrentLanguage = Language.English);
            SetLightThemeCommand = new RelayCommand(_ => ThemeService.SetTheme(Theme.Light));
            SetDarkThemeCommand = new RelayCommand(_ => ThemeService.SetTheme(Theme.Dark));
        }

        // ========== Реалізація дій ==========

        private bool FilterNode(object item)
        {
            if (string.IsNullOrWhiteSpace(SearchText)) return true;
            if (item is not KnowledgeNode node) return false;
            var q = SearchText.ToLowerInvariant();
            return node.Title.ToLowerInvariant().Contains(q) ||
                (node.Description?.ToLowerInvariant().Contains(q) ?? false);
        }

        private void ExecuteAddNode()
        {
            var newNode = new KnowledgeNode
            {
                Title = "Новий вузол",
                X = 200,
                Y = 200,
                Category = NodeCategory.Concept
            };

            var dialog = new Views.NodeEditDialog(newNode, isNew: true)
            {
                Owner = Application.Current.MainWindow
            };

            if (dialog.ShowDialog() == true)
            {
                MapService.AddNode(newNode);
                SelectedNode = newNode;
            }
        }

        private void ExecuteEditNode()
        {
            if (SelectedNode == null) return;

            var copy = SelectedNode.Clone();
            var dialog = new Views.NodeEditDialog(copy, isNew: false)
            {
                Owner = Application.Current.MainWindow
            };

            if (dialog.ShowDialog() == true)
            {
                MapService.UpdateNode(copy);
            }
        }

        private void ExecuteDeleteNode()
        {
            if (SelectedNode == null) return;

            var confirm = MessageBox.Show(
                $"Видалити вузол «{SelectedNode.Title}»? Пов'язані зв'язки також будуть видалені.",
                "Підтвердження видалення",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirm == MessageBoxResult.Yes)
            {
                MapService.DeleteNode(SelectedNode);
                SelectedNode = null;
            }
        }

        private void ExecuteDeleteConnection()
        {
            if (SelectedConnection == null) return;
            MapService.DeleteConnection(SelectedConnection);
            SelectedConnection = null;
        }

        private void ExecuteNewMap()
        {
            var confirm = MessageBox.Show(
                "Створити нову карту? Усі незбережені зміни будуть втрачені.",
                "Підтвердження",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirm == MessageBoxResult.Yes)
            {
                MapService.CreateNewMap("Нова карта");
                OnPropertyChanged(nameof(CurrentMap));
            }
        }

        /// <summary>
        /// Обробляє клік по вузлу у режимі створення зв'язку.
        /// </summary>
        public void HandleConnectionClick(KnowledgeNode node)
        {
            if (!IsConnectionMode) return;

            if (_connectionStartNode == null)
            {
                _connectionStartNode = node;
                return;
            }

            if (_connectionStartNode.Id == node.Id)
            {
                _connectionStartNode = null;
                return;
            }

            try
            {
                MapService.AddConnection(new NodeConnection
                {
                    SourceNodeId = _connectionStartNode.Id,
                    TargetNodeId = node.Id,
                    Type = ConnectionType.Association
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            finally
            {
                _connectionStartNode = null;
                IsConnectionMode = false;
            }
        }
    }
}
