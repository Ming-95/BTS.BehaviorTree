namespace BTS.BehaviorTree.Generic;

internal class Node<T>(T? value) : INode<T>
{
    private static readonly Node<T> Empty = new(default);
    
    public readonly T? Value = value;
    public readonly List<Node<T>> Items = [];
    internal bool IsEmpty => Value is null && Items.Count is 0;

    public Node<T> Add(T value)
    {
        var child = new Node<T>(value);
        Items.Add(child);
        return child;
    }

    public Node<T> Find(T value) => InternalFind(this, value);

    public Node<T> Find(Predicate<T> predicate) => InternalFind(this, predicate);

    private static Node<T> InternalFind(Node<T> element, T value)
    {
        if (element.Value is not null && element.Value.Equals(value))
            return element;

        foreach (var node in element.Items)
        {
            var findNode = InternalFind(node, value);
            if (findNode.IsEmpty is false)
                return findNode;
        }

        return Empty;
    }

    private static Node<T> InternalFind(Node<T> element, Predicate<T> predicate)
    {
        if (element.Value != null && predicate.Invoke(element.Value))
        {
            return element;
        }

        foreach (var item in element.Items)
        {
            var findNode = InternalFind(item, predicate);
            if (findNode.IsEmpty is false)
                return findNode;
        }

        return Empty;
    }
}