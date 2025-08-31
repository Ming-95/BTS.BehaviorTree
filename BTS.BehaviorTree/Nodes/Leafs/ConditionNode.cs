namespace BTS.BehaviorTree.Nodes.Leafs;

public abstract class ConditionNode : TaskNode
{
    protected abstract bool Check();
    protected override Status OnTickTask() => OnTickTask(0);
    protected override Status OnTickTask(double dt)
        => Check() ? Status.Success : Status.Failure;
}