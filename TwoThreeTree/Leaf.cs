using System.Numerics;

namespace TwoThreeTree
{
    internal sealed class Leaf<TKey, TValue>(TKey key, TValue value)
        : Node<TKey, TValue>
        where TKey : IComparisonOperators<TKey, TKey, bool>
    {
        public TKey Key { get; } = key;
        public TValue Value { get; set; } = value;

        internal Leaf<TKey, TValue>? Prev { get; set; }
        internal Leaf<TKey, TValue>? Next { get; set; }
    }
}