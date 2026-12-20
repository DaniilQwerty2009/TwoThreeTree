using System.Numerics;

namespace TwoThreeTree
{
    public abstract class Node<TKey, TValue>
        where TKey : IComparisonOperators<TKey, TKey, bool>
    {
    }
}