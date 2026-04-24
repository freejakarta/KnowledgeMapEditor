using System;
using System.Windows;
using KnowledgeMapEditor.Models;

namespace KnowledgeMapEditor.Views
{
    public partial class NodeEditDialog : Window
    {
        private readonly KnowledgeNode _node;

        public NodeEditDialog(KnowledgeNode node, bool isNew)
        {
            InitializeComponent();

            // Заповнюємо ComboBox усіма значеннями enum NodeCategory
            CategoryComboBox.ItemsSource = Enum.GetValues(typeof(NodeCategory));

            _node = node;
            DataContext = node;
            DialogTitle.Text = isNew ? "Новий вузол" : "Редагування вузла";
            Title = DialogTitle.Text;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_node.IsValid())
            {
                MessageBox.Show(
                    "Заповніть обов'язкові поля коректно.\nНазва не може бути порожньою або перевищувати 100 символів.",
                    "Перевірка даних",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
