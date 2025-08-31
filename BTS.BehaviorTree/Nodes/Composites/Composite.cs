using BTS.BehaviorTree.Interfaces;

namespace BTS.BehaviorTree.Nodes.Composites;

internal abstract class Composite : Behavior
{
    public override void Initialize(IBtOwner owner, IBlackBoard blackBoard) { }
    public override Status Tick() => Status.Success;
    public override Status Tick(double dt) => Status.Success;
    public override void Reset()
    {
        for (var index = 0; index < ChildCount; ++index)
        {
            var current = Child[index];
            var node = Nodes[current];
            node.Reset();
        }
    }
}