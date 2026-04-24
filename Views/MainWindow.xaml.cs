using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using KnowledgeMapEditor.Models;
using KnowledgeMapEditor.ViewModels;

namespace KnowledgeMapEditor.Views
{
    public partial class MainWindow : Window
    {
        private readonly MainViewModel _viewModel;

        // Стан drag-and-drop
        private bool _isDragging;
        private Point _dragStartPoint;
        private KnowledgeNode? _draggedNode;
        private double _dragOffsetX;
        private double _dragOffsetY;

        public MainWindow()
        {
            InitializeComponent();
            _viewModel = new MainViewModel();
            DataContext = _viewModel;

            // Перемальовуємо зв'язки при будь-яких змінах колекцій або позицій
            _viewModel.CurrentMap.Nodes.CollectionChanged += OnMapChanged;
            _viewModel.CurrentMap.Connections.CollectionChanged += OnMapChanged;
            foreach (var node in _viewModel.CurrentMap.Nodes)
                node.PropertyChanged += OnNodePropertyChanged;

            Loaded += (_, _) => RedrawConnections();
        }

        private void OnMapChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.NewItems != null)
            {
                foreach (var item in e.NewItems.OfType<KnowledgeNode>())
                    item.PropertyChanged += OnNodePropertyChanged;
            }
            if (e.OldItems != null)
            {
                foreach (var item in e.OldItems.OfType<KnowledgeNode>())
                    item.PropertyChanged -= OnNodePropertyChanged;
            }
            RedrawConnections();
        }

        private void OnNodePropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName is nameof(KnowledgeNode.X)
                or nameof(KnowledgeNode.Y)
                or nameof(KnowledgeNode.Width)
                or nameof(KnowledgeNode.Height))
            {
                RedrawConnections();
            }
        }

        /// <summary>
        /// Перемальовує усі зв'язки між вузлами як лінії на канвасі.
        /// </summary>
        private void RedrawConnections()
        {
            if (MapCanvas == null || _viewModel?.CurrentMap == null)
                return;

            // Видаляємо старі лінії (які ми додавали раніше)
            var oldLines = MapCanvas.Children.OfType<Shape>().ToList();
            foreach (var line in oldLines)
                MapCanvas.Children.Remove(line);

            // Пошук пензля з ресурсів — з fallback на сірий, якщо ресурс не знайдений
            Brush connectionBrush;
            try
            {
                connectionBrush = (Brush)FindResource("ConnectionBrush");
            }
            catch
            {
                connectionBrush = Brushes.Gray;
            }

            foreach (var conn in _viewModel.CurrentMap.Connections)
            {
                var source = _viewModel.CurrentMap.Nodes.FirstOrDefault(n => n.Id == conn.SourceNodeId);
                var target = _viewModel.CurrentMap.Nodes.FirstOrDefault(n => n.Id == conn.TargetNodeId);
                if (source == null || target == null) continue;

                var line = new Line
                {
                    X1 = source.CenterX,
                    Y1 = source.CenterY,
                    X2 = target.CenterX,
                    Y2 = target.CenterY,
                    Stroke = connectionBrush,
                    StrokeThickness = 2,
                    IsHitTestVisible = false
                };

                if (conn.Type == ConnectionType.Dependency)
                    line.StrokeDashArray = new DoubleCollection { 4, 3 };

                // Вставляємо лінію як нижній шар, щоб вузли були зверху
                MapCanvas.Children.Insert(0, line);
            }
        }

        // ========== Drag-and-drop вузла ==========

        private void Node_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is not Border border || border.DataContext is not KnowledgeNode node)
                return;

            // Виділяємо обраний вузол
            _viewModel.SelectedNode = node;

            // У режимі зв'язків — обробляємо клік як вибір для зв'язку
            if (_viewModel.IsConnectionMode)
            {
                _viewModel.HandleConnectionClick(node);
                e.Handled = true;
                return;
            }

            _isDragging = true;
            _draggedNode = node;
            _dragStartPoint = e.GetPosition(MapCanvas);
            _dragOffsetX = _dragStartPoint.X - node.X;
            _dragOffsetY = _dragStartPoint.Y - node.Y;
            border.CaptureMouse();
            e.Handled = true;
        }

        private void Node_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_isDragging || _draggedNode == null || sender is not Border border)
                return;

            var pos = e.GetPosition(MapCanvas);
            var newX = Math.Max(0, pos.X - _dragOffsetX);
            var newY = Math.Max(0, pos.Y - _dragOffsetY);

            _draggedNode.X = newX;
            _draggedNode.Y = newY;
        }

        private void Node_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (_isDragging && _draggedNode != null && sender is Border border)
            {
                border.ReleaseMouseCapture();

                // Зберігаємо фінальну позицію
                _viewModel.MapService.Save();
            }

            _isDragging = false;
            _draggedNode = null;
        }

        private void Node_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is not Border border || border.DataContext is not KnowledgeNode node)
                return;

            _viewModel.SelectedNode = node;
            _viewModel.EditNodeCommand.Execute(null);
            e.Handled = true;
        }

        private void Canvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            // Клік по вільній області канвасу — знімає виділення
            _viewModel.SelectedNode = null;
        }

        private void ExitMenu_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
