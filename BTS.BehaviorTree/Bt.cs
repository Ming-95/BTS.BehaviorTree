using BTS.BehaviorTree.Interfaces;
using BTS.BehaviorTree.Nodes;

namespace BTS.BehaviorTree;

internal class Bt : IBt
{
    internal static readonly Bt Default = new(new DefaultBtOwner(), new DefaultBlackBoard(), [new DefaultBehavior()]);

    private readonly IBtOwner _owner;
    private readonly IBtNode[] _nodes;
    private readonly IBtNode _root;
    public bool Active => _nodes.Length > 0;

    public Bt(IBtOwner owner, IBlackBoard blackBoard, IBtNode[] nodes)
    {
        _owner = owner;
        _nodes = nodes;
        for (int index = 0, lenght = _nodes.Length; index < lenght; ++index)
        {
            var node = _nodes[index];
            node.SetBtNode(_nodes);
            node.Initialize(owner, blackBoard);
        }

        _root = _nodes.First();
    }

    public Status OnTick() => OnTick(0);

    public Status OnTick(double dt) => _root.Tick(dt);

    public void OnReset()
    {
        foreach (var node in _nodes)
        {
            node.Reset();
        }
    }
}