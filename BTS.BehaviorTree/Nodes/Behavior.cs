using BTS.BehaviorTree.Generic;
using BTS.BehaviorTree.Interfaces;

#pragma warning disable CS8618 // 생성자를 종료할 때, null이 가능하지 않은 필드에는 null이 아닌 값을 포함해야 합니다. 'required' 제어자를 추가하거나 null이 가능한 것으로 선언해 보세요.

namespace BTS.BehaviorTree.Nodes;

public abstract class Behavior : IBtNode
{
    internal string Name;
    internal string Type;
    internal int Index;
    private protected bool Execute;

    private protected int[] Child;
    private protected int ChildCount;
    private protected IBtNode[] Nodes;
    
    public abstract void Initialize(IBtOwner owner, IBlackBoard blackBoard);

    public abstract Status Tick();

    public abstract Status Tick(double dt);

    public abstract void Reset();

    void IBtNode.SetBtNode(IBtNode[] nodes) => Nodes = nodes;

    void IBtNode.SetNodeItem(NodeItem node)
    {
        Name = node.Name;
        Type = node.Type;
        Index = node.Index;   
        Child = node.Childs ?? [];
        ChildCount = node.Childs?.Length ?? 0;
    }
}