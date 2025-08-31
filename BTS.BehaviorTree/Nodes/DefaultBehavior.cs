using BTS.BehaviorTree.Interfaces;

namespace BTS.BehaviorTree.Nodes;

internal sealed class DefaultBehavior : Behavior
{
    public override void Initialize(IBtOwner owner, IBlackBoard blackBoard)
    {
        
    }

    public override Status Tick() => Status.Success;

    public override Status Tick(double dt) => Status.Success;

    public override void Reset()
    {
        
    }
}