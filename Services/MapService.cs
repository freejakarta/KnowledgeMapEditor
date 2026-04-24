using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using KnowledgeMapEditor.Models;

namespace KnowledgeMapEditor.Services
{
    /// <summary>
    /// Сервіс управління картою знань: додавання/редагування/видалення вузлів і зв'язків,
    /// збереження у файл JSON та завантаження з нього.
    /// </summary>
    public class MapService
    {
        private readonly string _dataFilePath;
        private readonly JsonSerializerOptions _jsonOptions;

        public KnowledgeMap CurrentMap { get; private set; } = new KnowledgeMap();

        public MapService()
        {
            var appDataDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "KnowledgeMapEditor");
            Directory.CreateDirectory(appDataDir);
            _dataFilePath = Path.Combine(appDataDir, "map.json");

            _jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                Converters = { new JsonStringEnumConverter() }
            };

            Load();
        }

        // ========== Операції над вузлами ==========

        public void AddNode(KnowledgeNode node)
        {
            if (node == null) throw new ArgumentNullException(nameof(node));
            if (!node.IsValid())
                throw new InvalidOperationException("Дані вузла є некоректними");

            CurrentMap.Nodes.Add(node);
            TouchModified();
            Save();
        }

        public void UpdateNode(KnowledgeNode updated)
        {
            var existing = CurrentMap.Nodes.FirstOrDefault(n => n.Id == updated.Id);
            if (existing == null)
                throw new InvalidOperationException("Вузол не знайдено");

            existing.CopyFrom(updated);
            TouchModified();
            Save();
        }

        public void DeleteNode(KnowledgeNode node)
        {
            // Видаляємо також усі пов'язані зв'язки
            var related = CurrentMap.Connections
                .Where(c => c.SourceNodeId == node.Id || c.TargetNodeId == node.Id)
                .ToList();

            foreach (var conn in related)
                CurrentMap.Connections.Remove(conn);

            // Передаємо дочірні вузли «вгору» — до батька видаленого
            foreach (var child in CurrentMap.Nodes.Where(n => n.ParentId == node.Id).ToList())
                child.ParentId = node.ParentId;

            CurrentMap.Nodes.Remove(node);
            TouchModified();
            Save();
        }

        public void MoveNode(KnowledgeNode node, double newX, double newY)
        {
            node.X = newX;
            node.Y = newY;
            TouchModified();
            Save();
        }

        // ========== Операції над зв'язками ==========

        public void AddConnection(NodeConnection connection)
        {
            if (connection == null) throw new ArgumentNullException(nameof(connection));
            if (connection.SourceNodeId == connection.TargetNodeId)
                throw new InvalidOperationException("Вузол не може бути зв'язаним сам із собою");

            // Перевіряємо, що обидва вузли існують
            var hasSource = CurrentMap.Nodes.Any(n => n.Id == connection.SourceNodeId);
            var hasTarget = CurrentMap.Nodes.Any(n => n.Id == connection.TargetNodeId);
            if (!hasSource || !hasTarget)
                throw new InvalidOperationException("Один із вузлів зв'язку не знайдений");

            // Перевіряємо дублювання зв'язку
            var duplicate = CurrentMap.Connections.Any(c =>
                c.SourceNodeId == connection.SourceNodeId &&
                c.TargetNodeId == connection.TargetNodeId);
            if (duplicate)
                throw new InvalidOperationException("Такий зв'язок уже існує");

            CurrentMap.Connections.Add(connection);
            TouchModified();
            Save();
        }

        public void DeleteConnection(NodeConnection connection)
        {
            CurrentMap.Connections.Remove(connection);
            TouchModified();
            Save();
        }

        // ========== Пошук ==========

        public IEnumerable<KnowledgeNode> SearchNodes(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return CurrentMap.Nodes;

            var q = query.ToLowerInvariant();
            return CurrentMap.Nodes.Where(n =>
                n.Title.ToLowerInvariant().Contains(q) ||
                (n.Description?.ToLowerInvariant().Contains(q) ?? false));
        }

        // ========== Нова карта ==========

        /// <summary>
        /// Очищає поточну карту, зберігаючи екземпляр KnowledgeMap
        /// (щоб усі підписки на колекції Nodes/Connections продовжували працювати).
        /// </summary>
        public void CreateNewMap(string title)
        {
            CurrentMap.Nodes.Clear();
            CurrentMap.Connections.Clear();
            CurrentMap.Title = title;
            CurrentMap.Description = string.Empty;
            CurrentMap.CreatedAt = DateTime.Now;
            CurrentMap.ModifiedAt = DateTime.Now;
            Save();
        }

        // ========== Персистенція ==========

        public void Save()
        {
            try
            {
                var json = JsonSerializer.Serialize(CurrentMap, _jsonOptions);
                File.WriteAllText(_dataFilePath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Помилка збереження: {ex.Message}");
                throw;
            }
        }

        public void Load()
        {
            try
            {
                if (!File.Exists(_dataFilePath))
                {
                    CreateSampleMap();
                    return;
                }

                var json = File.ReadAllText(_dataFilePath);
                var loaded = JsonSerializer.Deserialize<KnowledgeMap>(json, _jsonOptions);
                if (loaded != null)
                    CurrentMap = loaded;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Помилка завантаження: {ex.Message}");
                CreateSampleMap();
            }
        }

        private void CreateSampleMap()
        {
            CurrentMap = new KnowledgeMap
            {
                Title = "Структури даних",
                Description = "Приклад карти знань з предметної області"
            };

            var central = new KnowledgeNode
            {
                Title = "Структури даних",
                Category = NodeCategory.Concept,
                X = 400, Y = 220, Width = 180, Height = 80
            };

            var linear = new KnowledgeNode
            {
                Title = "Лінійні",
                Category = NodeCategory.Term,
                X = 150, Y = 80, Width = 140, Height = 70,
                ParentId = central.Id
            };

            var tree = new KnowledgeNode
            {
                Title = "Дерева",
                Category = NodeCategory.Term,
                X = 650, Y = 80, Width = 140, Height = 70,
                ParentId = central.Id
            };

            var hash = new KnowledgeNode
            {
                Title = "Хеш-таблиці",
                Category = NodeCategory.Term,
                X = 400, Y = 400, Width = 160, Height = 70,
                ParentId = central.Id
            };

            var stack = new KnowledgeNode
            {
                Title = "Стек",
                Description = "LIFO — Last In First Out",
                Category = NodeCategory.Note,
                X = 30, Y = 10, Width = 120, Height = 60,
                ParentId = linear.Id
            };

            CurrentMap.Nodes.Add(central);
            CurrentMap.Nodes.Add(linear);
            CurrentMap.Nodes.Add(tree);
            CurrentMap.Nodes.Add(hash);
            CurrentMap.Nodes.Add(stack);

            CurrentMap.Connections.Add(new NodeConnection
            {
                SourceNodeId = central.Id,
                TargetNodeId = linear.Id,
                Type = ConnectionType.Hierarchy
            });
            CurrentMap.Connections.Add(new NodeConnection
            {
                SourceNodeId = central.Id,
                TargetNodeId = tree.Id,
                Type = ConnectionType.Hierarchy
            });
            CurrentMap.Connections.Add(new NodeConnection
            {
                SourceNodeId = central.Id,
                TargetNodeId = hash.Id,
                Type = ConnectionType.Hierarchy
            });
            CurrentMap.Connections.Add(new NodeConnection
            {
                SourceNodeId = linear.Id,
                TargetNodeId = stack.Id,
                Type = ConnectionType.Hierarchy
            });

            Save();
        }

        private void TouchModified()
        {
            CurrentMap.ModifiedAt = DateTime.Now;
        }
    }
}
