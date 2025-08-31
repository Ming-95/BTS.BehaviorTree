namespace BTS.BehaviorTree.Generic;

internal interface INode<T>
{
    Node<T> Add(T value);
    Node<T> Find(T value);
}