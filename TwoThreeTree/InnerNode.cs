using System.Numerics;

namespace TwoThreeTree
{
    internal sealed class InnerNode<TKey, TValue>
        : Node<TKey, TValue>
        where TKey : IComparisonOperators<TKey, TKey, bool>
    {
        internal List<TKey> Keys { get; } = new(3);
        internal List<Node<TKey, TValue>> Children { get; } = new(4);
    }
}