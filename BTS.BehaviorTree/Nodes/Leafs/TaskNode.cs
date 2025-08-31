namespace BTS.BehaviorTree.Nodes.Leafs;

public abstract class TaskNode : Behavior
{
    public override Status Tick() => Tick(0);

    public override Status Tick(double dt)
    {
        if (Execute)
        {
            OnExecuteTask();
            Execute = true;
        }
        
        var status = OnTickTask(dt);
        if (status is Status.Running)
        {
            return status;
        }
        
        OnAbortTask();
        Execute = false;
        return status;
    }

    protected virtual void OnExecuteTask() { }
    protected virtual Status OnTickTask() => Status.Success;
    protected virtual Status OnTickTask(double dt) => Status.Success;
    protected virtual void OnAbortTask() { }
    public override void Reset() { }
}