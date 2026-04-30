using System;
using System.Collections.Generic;
using System.Text;

namespace Lab1_Task3
{
    
    // Класс узла дерева. Каждый узел хранит строковое значение и список потомков.
   
    public class TreeNode
    {
        public string Value { get; private set; }
        public List<TreeNode> Children { get; private set; }

        // Конструктор узла с заданным значением.
       
        public TreeNode(string value)
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException("Значение узла не может быть пустым или null.");
            Value = value;
            Children = new List<TreeNode>();
        }

        
        // Добавляет дочерний узел.
       
        public void AddChild(TreeNode child)
        {
            if (child == null)
                throw new ArgumentNullException(nameof(child), "Дочерний узел не может быть null.");
            Children.Add(child);
        }

        
        // Рекурсивный обход дерева в глубину (сверху вниз).
        // Последовательно выводит значение текущего узла, затем значения всех потомков.
        public void TraverseDepthFirst(int depth = 0)
        {
            // 1. Вывод значения текущего узла
            string indent = new string(' ', depth * 4);
            Console.WriteLine($"{indent}[Уровень {depth}] {Value}");

            // 2. Рекурсивный обход всех потомков
            foreach (TreeNode child in Children)
            {
                child.TraverseDepthFirst(depth + 1);
            }
        }

      
        // Возвращает строковое представление дерева (альтернативный способ вывода).
        public string BuildTreeString(int depth = 0)
        {
            StringBuilder sb = new StringBuilder();
            string indent = new string(' ', depth * 4);
            sb.AppendLine($"{indent}[{depth}] {Value}");

            foreach (TreeNode child in Children)
            {
                sb.Append(child.BuildTreeString(depth + 1));
            }
            return sb.ToString();
        }
    }

    // ================================================================
    // Демонстрационная программа
    // ================================================================
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("=== ЛАБОРАТОРНАЯ РАБОТА №1. ЗАДАНИЕ №3 ===");
            Console.WriteLine("=== Прямой рекурсивный обход дерева (Вариант 1) ===\n");

            // Построение дерева с 4 уровнями вложенности

            // Уровень 0: Корень
            TreeNode root = new TreeNode("Корень (документы)");

            // Уровень 1
            TreeNode folder1 = new TreeNode("Папка: Проекты");
            TreeNode folder2 = new TreeNode("Папка: Фото");
            TreeNode folder3 = new TreeNode("Папка: Музыка");

            root.AddChild(folder1);
            root.AddChild(folder2);
            root.AddChild(folder3);

            // Уровень 2
            TreeNode project1 = new TreeNode("Проект: Сайт");
            TreeNode project2 = new TreeNode("Проект: Бот");
            TreeNode project3 = new TreeNode("Проект: Игра");

            folder1.AddChild(project1);
            folder1.AddChild(project2);
            folder1.AddChild(project3);

            TreeNode photo1 = new TreeNode("Фото: Отпуск 2024");
            TreeNode photo2 = new TreeNode("Фото: День рождения");

            folder2.AddChild(photo1);
            folder2.AddChild(photo2);

            // Уровень 3
            project1.AddChild(new TreeNode("Файл: index.html"));
            project1.AddChild(new TreeNode("Файл: style.css"));
            project1.AddChild(new TreeNode("Файл: script.js"));

            project2.AddChild(new TreeNode("Файл: bot.py"));
            project2.AddChild(new TreeNode("Файл: config.json"));

            // Подпапка в проекте Бот
            TreeNode botModules = new TreeNode("Папка: modules");
            project2.AddChild(botModules);

            project3.AddChild(new TreeNode("Файл: main.cs"));
            project3.AddChild(new TreeNode("Файл: engine.cs"));

            // Уровень 4
            botModules.AddChild(new TreeNode("Файл: payments.py"));
            botModules.AddChild(new TreeNode("Файл: messages.py"));

            photo1.AddChild(new TreeNode("Файл: beach.jpg"));
            photo1.AddChild(new TreeNode("Файл: sunset.jpg"));

            // 1. Вывод структуры дерева (обход в глубину)
            Console.WriteLine("--- 1. Полный обход дерева (в глубину, сверху вниз) ---\n");
            root.TraverseDepthFirst();

            // 2. Динамическое добавление узла
            Console.WriteLine("\n--- 2. Добавление нового узла ---");
            Console.WriteLine("Добавляем «Фото: Новый год 2025» в папку «Фото»...\n");
            folder2.AddChild(new TreeNode("Фото: Новый год 2025"));
            root.TraverseDepthFirst();

            // 3. Обход изолированной ветви
            Console.WriteLine("\n--- 3. Обход отдельной ветви («Папка: Проекты») ---\n");
            folder1.TraverseDepthFirst();

            // 4. Строковое представление части дерева
            Console.WriteLine("\n--- 4. Строковое представление ветви «Проект: Бот» ---\n");
            string branchString = project2.BuildTreeString();
            Console.Write(branchString);

            // 5. Проверка валидации
            Console.WriteLine("--- 5. Обработка ошибок ---");
            try
            {
                TreeNode badNode = new TreeNode("");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка создания узла: {ex.Message}");
            }

            try
            {
                root.AddChild(null);
            }
            catch (ArgumentNullException ex)
            {
                Console.WriteLine($"Ошибка добавления потомка: {ex.Message}");
            }

            Console.WriteLine("\n=== ДЕМОНСТРАЦИЯ ЗАВЕРШЕНА ===");
            Console.ReadKey();
        }
    }
}