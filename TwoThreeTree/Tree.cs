using System.Numerics;

namespace TwoThreeTree
{
    public class Tree<TKey, TValue>
        where TKey : IComparisonOperators<TKey, TKey, bool>
    {
        private Node<TKey, TValue>? _root;
        private Leaf<TKey, TValue>? _head;
        private Leaf<TKey, TValue>? _tail;
        private int _height;
        private int _count;

        public int Count => _count;
        public bool IsEmpty => _count == 0;
        public int LastOperationNodesVisited { get; private set; }

        public Tree()
        {
        }

        // Конструктор копирования
        public Tree(Tree<TKey, TValue> other)
        {
            ArgumentNullException.ThrowIfNull(other);

            for (var current = other._head; current is not null; current = current.Next)
            {
                Insert(current.Key, current.Value);
            }
        }

        public void Clear()
        {
            _root = null;
            _head = null;
            _tail = null;
            _height = 0;
            _count = 0;
            LastOperationNodesVisited = 0;
        }

        // Доступ по чтению и записи по ключу
        public TValue this[TKey key]
        {
            get
            {
                var leaf = FindLeaf(key)
                    ?? throw new KeyNotFoundException($"Ключ '{key}' не найден в дереве.");
                return leaf.Value;
            }
            set => Insert(key, value);
        }

        public bool ContainsKey(TKey key) => FindLeaf(key) is not null;

        public bool TryGetValue(TKey key, out TValue value)
        {
            var leaf = FindLeaf(key);
            if (leaf is not null)
            {
                value = leaf.Value;
                return true;
            }

            value = default!;
            return false;
        }

        private Leaf<TKey, TValue>? FindLeaf(TKey key)
        {
            LastOperationNodesVisited = 0;
            if (_root is null)
                return null;

            Node<TKey, TValue> current = _root;
            LastOperationNodesVisited++;

            while (current is InnerNode<TKey, TValue> inner)
            {
                int index = 0;
                while (index < inner.Keys.Count && key >= inner.Keys[index])
                {
                    index++;
                }
                current = inner.Children[index];
                LastOperationNodesVisited++;
            }

            var leaf = (Leaf<TKey, TValue>)current;
            return leaf.Key == key ? leaf : null;
        }

        // --- ВСТАВКА ---

        public void Insert(TKey key, TValue value)
        {
            LastOperationNodesVisited = 0;

            // 1. Дерево пустое
            if (_root is null)
            {
                Leaf<TKey, TValue> firstLeaf = new(key, value);
                _root = _head = _tail = firstLeaf;
                _height = 1;
                _count = 1;
                LastOperationNodesVisited = 1;
                return;
            }

            LastOperationNodesVisited++;

            // 2. В дереве только 1 лист
            if (_root is Leaf<TKey, TValue> singleLeaf)
            {
                if (singleLeaf.Key == key)
                {
                    singleLeaf.Value = value;
                    return;
                }

                Leaf<TKey, TValue> newLeaf = new(key, value);
                InnerNode<TKey, TValue> newRoot = new();

                if (key < singleLeaf.Key)
                {
                    newRoot.Children.Add(newLeaf);
                    newRoot.Children.Add(singleLeaf);

                    newLeaf.Next = singleLeaf;
                    singleLeaf.Prev = newLeaf;
                    _head = newLeaf;
                }
                else
                {
                    newRoot.Children.Add(singleLeaf);
                    newRoot.Children.Add(newLeaf);

                    singleLeaf.Next = newLeaf;
                    newLeaf.Prev = singleLeaf;
                    _tail = newLeaf;
                }

                UpdateKeys(newRoot);
                _root = newRoot;
                _height = 2;
                _count = 2;
                return;
            }

            // 3. Общий случай (высота >= 2)
            var rootInner = (InnerNode<TKey, TValue>)_root;
            var splitRight = InsertRecursive(key, value, rootInner, level: 1);

            if (splitRight is not null)
            {
                InnerNode<TKey, TValue> newRoot = new();
                newRoot.Children.Add(rootInner);
                newRoot.Children.Add(splitRight);
                UpdateKeys(newRoot);

                _root = newRoot;
                _height++;
            }
        }

        private InnerNode<TKey, TValue>? InsertRecursive(
            TKey key,
            TValue value,
            InnerNode<TKey, TValue> current,
            int level)
        {
            int index = 0;
            while (index < current.Keys.Count && key >= current.Keys[index])
            {
                index++;
            }

            LastOperationNodesVisited++;

            if (level == _height - 1)
            {
                var targetLeaf = (Leaf<TKey, TValue>)current.Children[index];

                if (targetLeaf.Key == key)
                {
                    targetLeaf.Value = value;
                    return null;
                }

                Leaf<TKey, TValue> newLeaf = new(key, value);

                if (key < targetLeaf.Key)
                {
                    newLeaf.Next = targetLeaf;
                    newLeaf.Prev = targetLeaf.Prev;

                    if (targetLeaf.Prev is not null)
                        targetLeaf.Prev.Next = newLeaf;
                    else
                        _head = newLeaf;

                    targetLeaf.Prev = newLeaf;
                    current.Children.Insert(index, newLeaf);
                }
                else
                {
                    newLeaf.Prev = targetLeaf;
                    newLeaf.Next = targetLeaf.Next;

                    if (targetLeaf.Next is not null)
                        targetLeaf.Next.Prev = newLeaf;
                    else
                        _tail = newLeaf;

                    targetLeaf.Next = newLeaf;
                    current.Children.Insert(index + 1, newLeaf);
                }

                _count++;
            }
            else
            {
                var nextInner = (InnerNode<TKey, TValue>)current.Children[index];
                var newSibling = InsertRecursive(key, value, nextInner, level + 1);

                if (newSibling is not null)
                {
                    current.Children.Insert(index + 1, newSibling);
                }
            }

            // Переполнение (4 ребёнка) -> расщепление узла пополам
            if (current.Children.Count == 4)
            {
                InnerNode<TKey, TValue> rightNode = new();
                rightNode.Children.Add(current.Children[2]);
                rightNode.Children.Add(current.Children[3]);

                current.Children.RemoveRange(2, 2);

                UpdateKeys(current);
                UpdateKeys(rightNode);

                return rightNode;
            }

            UpdateKeys(current);
            return null;
        }

        // --- УДАЛЕНИЕ ---

        public bool Remove(TKey key)
        {
            LastOperationNodesVisited = 0;

            // 1. Дерево пустое
            if (_root is null)
                return false;

            LastOperationNodesVisited++;

            // 2. В дереве всего 1 лист
            if (_root is Leaf<TKey, TValue> singleLeaf)
            {
                if (singleLeaf.Key != key)
                    return false;

                int visited = LastOperationNodesVisited;
                Clear();
                LastOperationNodesVisited = visited;
                return true;
            }

            // 3. Общий случай (высота >= 2)
            var rootInner = (InnerNode<TKey, TValue>)_root;
            bool removed = RemoveRecursive(key, rootInner, level: 1);

            if (!removed)
                return false;

            // Если после слияний у корня остался 1 ребёнок — дерево сжимается по высоте
            if (rootInner.Children.Count == 1)
            {
                _root = rootInner.Children[0];
                _height--;
            }

            return true;
        }

        private bool RemoveRecursive(TKey key, InnerNode<TKey, TValue> current, int level)
        {
            int index = 0;
            while (index < current.Keys.Count && key >= current.Keys[index])
            {
                index++;
            }

            LastOperationNodesVisited++;

            if (level == _height - 1)
            {
                var targetLeaf = (Leaf<TKey, TValue>)current.Children[index];
                if (targetLeaf.Key != key)
                    return false;

                UnlinkLeaf(targetLeaf);
                current.Children.RemoveAt(index);
                _count--;
            }
            else
            {
                var nextInner = (InnerNode<TKey, TValue>)current.Children[index];
                if (!RemoveRecursive(key, nextInner, level + 1))
                    return false;

                // Недозаполнение (остался 1 ребёнок) -> заимствование или слияние
                if (nextInner.Children.Count < 2)
                {
                    FixUnderflow(current, index);
                }
            }

            UpdateKeys(current);
            return true;
        }

        private static void FixUnderflow(InnerNode<TKey, TValue> parent, int childIndex)
        {
            var underflowNode = (InnerNode<TKey, TValue>)parent.Children[childIndex];

            // 1. Занимаем у левого соседа, если у него 3 ребёнка
            if (childIndex > 0)
            {
                var leftSibling = (InnerNode<TKey, TValue>)parent.Children[childIndex - 1];
                if (leftSibling.Children.Count == 3)
                {
                    var borrowed = leftSibling.Children[2];
                    leftSibling.Children.RemoveAt(2);
                    underflowNode.Children.Insert(0, borrowed);

                    UpdateKeys(leftSibling);
                    UpdateKeys(underflowNode);
                    return;
                }
            }

            // 2. Занимаем у правого соседа, если у него 3 ребёнка
            if (childIndex < parent.Children.Count - 1)
            {
                var rightSibling = (InnerNode<TKey, TValue>)parent.Children[childIndex + 1];
                if (rightSibling.Children.Count == 3)
                {
                    var borrowed = rightSibling.Children[0];
                    rightSibling.Children.RemoveAt(0);
                    underflowNode.Children.Add(borrowed);

                    UpdateKeys(rightSibling);
                    UpdateKeys(underflowNode);
                    return;
                }
            }

            // 3. Слияние с левым соседом
            if (childIndex > 0)
            {
                var leftSibling = (InnerNode<TKey, TValue>)parent.Children[childIndex - 1];
                leftSibling.Children.Add(underflowNode.Children[0]);
                parent.Children.RemoveAt(childIndex);

                UpdateKeys(leftSibling);
            }
            // 4. Слияние с правым соседом
            else
            {
                var rightSibling = (InnerNode<TKey, TValue>)parent.Children[childIndex + 1];
                rightSibling.Children.Insert(0, underflowNode.Children[0]);
                parent.Children.RemoveAt(childIndex);

                UpdateKeys(rightSibling);
            }
        }

        private void UnlinkLeaf(Leaf<TKey, TValue> leaf)
        {
            if (leaf.Prev is not null)
                leaf.Prev.Next = leaf.Next;
            else
                _head = leaf.Next;

            if (leaf.Next is not null)
                leaf.Next.Prev = leaf.Prev;
            else
                _tail = leaf.Prev;
        }

        private static void UpdateKeys(InnerNode<TKey, TValue> node)
        {
            node.Keys.Clear();
            if (node.Children.Count >= 2)
                node.Keys.Add(GetMinKey(node.Children[1]));
            if (node.Children.Count == 3)
                node.Keys.Add(GetMinKey(node.Children[2]));
        }

        private static TKey GetMinKey(Node<TKey, TValue> node)
        {
            while (node is InnerNode<TKey, TValue> inner)
            {
                node = inner.Children[0];
            }
            return ((Leaf<TKey, TValue>)node).Key;
        }

        // --- ВЫВОД ---

        public void Print()
        {
            for (var current = _head; current is not null; current = current.Next)
            {
                Console.WriteLine($"{current.Key}: {current.Value}");
            }
        }

        public void PrintStructure()
        {
            if (_root is null)
            {
                Console.WriteLine("<Дерево пусто>");
                return;
            }
            Console.WriteLine($"[Размер: {_count}, Высота: {_height}]");
            PrintNode(_root, "", true);
        }

        private static void PrintNode(Node<TKey, TValue> node, string indent, bool isLast)
        {
            Console.Write(indent);
            Console.Write(isLast ? "└── " : "├── ");

            if (node is Leaf<TKey, TValue> leaf)
            {
                Console.WriteLine($"Leaf [{leaf.Key} : {leaf.Value}]");
            }
            else if (node is InnerNode<TKey, TValue> inner)
            {
                Console.WriteLine($"Inner (ключи: {string.Join(" | ", inner.Keys)}; детей: {inner.Children.Count})");
                string childIndent = indent + (isLast ? "    " : "│   ");
                for (int i = 0; i < inner.Children.Count; i++)
                {
                    PrintNode(inner.Children[i], childIndent, i == inner.Children.Count - 1);
                }
            }
        }

        // --- ИТЕРАТОРЫ ---

        public Iterator Begin() => new TreeIterator(this, _head, isReverse: false);
        public Iterator End() => new TreeIterator(this, null, isReverse: false);

        public Iterator RBegin() => new TreeIterator(this, _tail, isReverse: true);
        public Iterator REnd() => new TreeIterator(this, null, isReverse: true);

        public abstract class Iterator : IEquatable<Iterator>
        {
            public abstract TKey Key { get; }
            public abstract TValue Value { get; set; }

            protected abstract Iterator MoveNext();
            protected abstract Iterator MovePrev();

            public static Iterator operator ++(Iterator current)
            {
                ArgumentNullException.ThrowIfNull(current);
                return current.MoveNext();
            }

            public static Iterator operator --(Iterator current)
            {
                ArgumentNullException.ThrowIfNull(current);
                return current.MovePrev();
            }

            public abstract bool Equals(Iterator? other);
            public override bool Equals(object? obj) => obj is Iterator other && Equals(other);
            public abstract override int GetHashCode();

            public static bool operator ==(Iterator? left, Iterator? right)
            {
                if (ReferenceEquals(left, right))
                    return true;
                if (left is null || right is null)
                    return false;
                return left.Equals(right);
            }

            public static bool operator !=(Iterator? left, Iterator? right) => !(left == right);
        }

        private sealed class TreeIterator(
    Tree<TKey, TValue> tree,
    Leaf<TKey, TValue>? current,
    bool isReverse) : Iterator
        {
            private readonly Tree<TKey, TValue> _tree = tree;
            private readonly bool _isReverse = isReverse;
            private readonly Leaf<TKey, TValue>? _current = current;

            public override TKey Key => _current is not null
                ? _current.Key
                : throw new InvalidOperationException("Итератор указывает за пределы коллекции (End/REnd).");

            public override TValue Value
            {
                get => _current is not null
                    ? _current.Value
                    : throw new InvalidOperationException("Итератор указывает за пределы коллекции (End/REnd).");
                set
                {
                    if (_current is null)
                        throw new InvalidOperationException("Итератор указывает за пределы коллекции (End/REnd).");
                    _current.Value = value;
                }
            }

            protected override Iterator MoveNext()
            {
                var nextLeaf = _current is null
                    ? null
                    : (_isReverse ? _current.Prev : _current.Next);

                return new TreeIterator(_tree, nextLeaf, _isReverse);
            }

            protected override Iterator MovePrev()
            {
                var prevLeaf = _current is null
                    ? (_isReverse ? _tree._head : _tree._tail)
                    : (_isReverse ? _current.Next : _current.Prev);

                return new TreeIterator(_tree, prevLeaf, _isReverse);
            }

            public override bool Equals(Iterator? other) =>
                other is TreeIterator ti &&
                ReferenceEquals(_tree, ti._tree) &&
                _isReverse == ti._isReverse &&
                ReferenceEquals(_current, ti._current);

            public override int GetHashCode() => HashCode.Combine(_tree, _current, _isReverse);
        }
    }
}