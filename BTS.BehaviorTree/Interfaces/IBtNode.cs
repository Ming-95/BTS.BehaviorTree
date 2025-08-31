using BTS.BehaviorTree.Generic;

namespace BTS.BehaviorTree.Interfaces;

// BehaviorTreeNode
internal interface IBtNode
{
    void Initialize(IBtOwner owner, IBlackBoard blackBoard);
    Status Tick();
    Status Tick(double dt);
    void Reset();
    void SetBtNode(IBtNode[] nodes);
    void SetNodeItem(NodeItem node);
}