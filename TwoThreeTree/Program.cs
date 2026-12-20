using System.Numerics;
using System.Text;

namespace TwoThreeTree
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Tree<int, string> tree = new();
            Tree<int, string>.Iterator? it = null;

            while (true)
            {
                Console.WriteLine("\n--- МЕНЮ 2-3 ДЕРЕВА ---");
                Console.WriteLine("1. Вставить (Insert)");
                Console.WriteLine("2. Удалить (Remove)");
                Console.WriteLine("3. Прочитать по ключу (tree[key])");
                Console.WriteLine("4. Записать по ключу (tree[key] = val)");
                Console.WriteLine("5. Размер и пустота (Count / IsEmpty)");
                Console.WriteLine("6. Очистить (Clear)");
                Console.WriteLine("7. Тест конструктора копирования");
                Console.WriteLine("8. Работа с итератором (Begin/RBegin/++/--/Value)");
                Console.WriteLine("9. Вывести структуру дерева");
                Console.WriteLine("10. Сравнительный анализ трудоёмкости (BST vs 2-3)");
                Console.WriteLine("0. Выход");
                Console.Write("Пункт: ");

                string? choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            Console.Write("Ключ (int): ");
                            int insKey = int.Parse(Console.ReadLine()!);
                            Console.Write("Значение: ");
                            string insVal = Console.ReadLine() ?? "";
                            tree.Insert(insKey, insVal);
                            tree.PrintStructure();
                            break;

                        case "2":
                            Console.Write("Ключ (int): ");
                            int remKey = int.Parse(Console.ReadLine()!);
                            bool removed = tree.Remove(remKey);
                            Console.WriteLine($"Результат Remove: {removed}");
                            tree.PrintStructure();
                            break;

                        case "3":
                            Console.Write("Ключ (int): ");
                            int getKey = int.Parse(Console.ReadLine()!);
                            Console.WriteLine($"Значение: {tree[getKey]}");
                            break;

                        case "4":
                            Console.Write("Ключ (int): ");
                            int setKey = int.Parse(Console.ReadLine()!);
                            Console.Write("Новое значение: ");
                            tree[setKey] = Console.ReadLine() ?? "";
                            tree.PrintStructure();
                            break;

                        case "5":
                            Console.WriteLine($"Count = {tree.Count}, IsEmpty = {tree.IsEmpty}");
                            break;

                        case "6":
                            tree.Clear();
                            it = null;
                            tree.PrintStructure();
                            break;

                        case "7":
                            Tree<int, string> copy = new(tree);
                            Console.WriteLine($"Создана копия (Count = {copy.Count}):");
                            copy.PrintStructure();
                            break;

                        case "8":
                            it = TestIteratorMenu(tree, it);
                            break;

                        case "9":
                            tree.PrintStructure();
                            break;

                        case "10":
                            RunComparativeAnalysis();
                            break;

                        case "0":
                            return;

                        default:
                            Console.WriteLine("Неизвестный пункт.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[{ex.GetType().Name}]: {ex.Message}");
                }
            }
        }

        private static Tree<int, string>.Iterator? TestIteratorMenu(
            Tree<int, string> tree,
            Tree<int, string>.Iterator? it)
        {
            while (true)
            {
                string state = it is null
                    ? "не создан"
                    : (it == tree.End() || it == tree.REnd() ? "End/REnd" : $"[{it.Key} : {it.Value}]");

                Console.WriteLine($"\n[Итератор: {state}]");
                Console.WriteLine("1. Begin()   2. RBegin()   3. End()   4. REnd()");
                Console.WriteLine("5. ++it      6. --it       7. Изменить it.Value");
                Console.WriteLine("8. Вывести весь проход     0. Назад");
                Console.Write("Действие: ");

                switch (Console.ReadLine())
                {
                    case "1": it = tree.Begin(); break;
                    case "2": it = tree.RBegin(); break;
                    case "3": it = tree.End(); break;
                    case "4": it = tree.REnd(); break;
                    case "5": it = ++it!; break;
                    case "6": it = --it!; break;
                    case "7":
                        Console.Write("Новое значение: ");
                        it!.Value = Console.ReadLine() ?? "";
                        tree.PrintStructure();
                        break;
                    case "8":
                        Console.Write("Прямой:  ");
                        for (var cur = tree.Begin(); cur != tree.End(); ++cur)
                            Console.Write($"{cur.Key} ");
                        Console.Write("\nОбратный: ");
                        for (var cur = tree.RBegin(); cur != tree.REnd(); ++cur)
                            Console.Write($"{cur.Key} ");
                        Console.WriteLine();
                        break;
                    case "0":
                        return it;
                }
            }
        }

        private static void RunComparativeAnalysis()
        {
            int[] sizes = [10, 100, 1_000, 10_000];

            Console.WriteLine("\nСЛУЧАЙНАЯ СТРУКТУРА (СРЕДНИЙ СЛУЧАЙ)");
            RunBenchmark(sizes, isDegenerate: false);

            Console.WriteLine("\nВЫРОЖДЕННАЯ СТРУКТУРА (ХУДШИЙ СЛУЧАЙ)");
            RunBenchmark(sizes, isDegenerate: true);
        }

        private static void RunBenchmark(int[] sizes, bool isDegenerate)
        {
            Console.WriteLine($"{"N",-8} | {"BST Ins",8} | {"2-3 Ins",8} | {"BST Src",8} | {"2-3 Src",8} | {"BST Del",8} | {"2-3 Del",8}");
            Console.WriteLine(new string('-', 72));

            var rng = new Random(42);

            foreach (int n in sizes)
            {
                int[] insertKeys = Enumerable.Range(0, n).ToArray();
                if (!isDegenerate)
                    Shuffle(insertKeys, rng);

                int[] queryKeys = Enumerable.Range(0, n).ToArray();
                Shuffle(queryKeys, rng);

                int[] deleteKeys = Enumerable.Range(0, n).ToArray();
                Shuffle(deleteKeys, rng);

                // Изолированные экземпляры деревьев для каждого замера
                var bst = new BenchmarkBst<int, int>();
                var tree23 = new Tree<int, int>();

                long bstIns = 0, t23Ins = 0;
                foreach (int k in insertKeys)
                {
                    bst.Insert(k, k);
                    bstIns += bst.LastOperationNodesVisited;

                    tree23.Insert(k, k);
                    t23Ins += tree23.LastOperationNodesVisited;
                }

                long bstSrc = 0, t23Src = 0;
                foreach (int k in queryKeys)
                {
                    bst.Contains(k);
                    bstSrc += bst.LastOperationNodesVisited;

                    tree23.ContainsKey(k);
                    t23Src += tree23.LastOperationNodesVisited;
                }

                long bstDel = 0, t23Del = 0;
                foreach (int k in deleteKeys)
                {
                    bst.Remove(k);
                    bstDel += bst.LastOperationNodesVisited;

                    tree23.Remove(k);
                    t23Del += tree23.LastOperationNodesVisited;
                }

                Console.WriteLine(
                    $"{n,-8} | " +
                    $"{(double)bstIns / n,8:F2} | {(double)t23Ins / n,8:F2} | " +
                    $"{(double)bstSrc / n,8:F2} | {(double)t23Src / n,8:F2} | " +
                    $"{(double)bstDel / n,8:F2} | {(double)t23Del / n,8:F2}");
            }
        }

        private static void Shuffle(int[] array, Random rng)
        {
            for (int i = array.Length - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (array[i], array[j]) = (array[j], array[i]);
            }
        }
    }

    internal sealed class BenchmarkBst<TKey, TValue>
        where TKey : IComparisonOperators<TKey, TKey, bool>
    {
        private sealed class Node(TKey key, TValue value)
        {
            public TKey Key = key;
            public TValue Value = value;
            public Node? Left;
            public Node? Right;
        }

        private Node? _root;
        public int LastOperationNodesVisited { get; private set; }

        public void Insert(TKey key, TValue value)
        {
            LastOperationNodesVisited = 0;
            if (_root is null)
            {
                _root = new Node(key, value);
                LastOperationNodesVisited = 1;
                return;
            }

            Node current = _root;
            while (true)
            {
                LastOperationNodesVisited++;
                if (key == current.Key)
                {
                    current.Value = value;
                    return;
                }

                if (key < current.Key)
                {
                    if (current.Left is null)
                    {
                        current.Left = new Node(key, value);
                        return;
                    }
                    current = current.Left;
                }
                else
                {
                    if (current.Right is null)
                    {
                        current.Right = new Node(key, value);
                        return;
                    }
                    current = current.Right;
                }
            }
        }

        public bool Contains(TKey key)
        {
            LastOperationNodesVisited = 0;
            Node? current = _root;
            while (current is not null)
            {
                LastOperationNodesVisited++;
                if (key == current.Key)
                    return true;
                current = key < current.Key ? current.Left : current.Right;
            }
            return false;
        }

        public bool Remove(TKey key)
        {
            LastOperationNodesVisited = 0;
            Node? parent = null;
            Node? current = _root;

            while (current is not null && current.Key != key)
            {
                LastOperationNodesVisited++;
                parent = current;
                current = key < current.Key ? current.Left : current.Right;
            }

            if (current is null)
                return false;

            LastOperationNodesVisited++;

            if (current.Left is not null && current.Right is not null)
            {
                Node successorParent = current;
                Node successor = current.Right;
                LastOperationNodesVisited++;

                while (successor.Left is not null)
                {
                    successorParent = successor;
                    successor = successor.Left;
                    LastOperationNodesVisited++;
                }

                current.Key = successor.Key;
                current.Value = successor.Value;
                parent = successorParent;
                current = successor;
            }

            Node? replacement = current.Left ?? current.Right;
            if (parent is null)
                _root = replacement;
            else if (parent.Left == current)
                parent.Left = replacement;
            else
                parent.Right = replacement;

            return true;
        }
    }
}