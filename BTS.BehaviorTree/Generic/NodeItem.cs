namespace BTS.BehaviorTree.Generic;

internal class NodeItem(int index, string type, string name)
{
    public readonly int Index = index;
    public readonly string Type = type;
    public readonly string Name = name;
    internal int[]? Childs;

    public static NodeItem Create(int index, string type, string name) => new(index, type, name);
}