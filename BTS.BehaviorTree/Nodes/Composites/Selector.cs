namespace BTS.BehaviorTree.Nodes.Composites;

internal sealed class Selector : Composite
{
    private int _current;

    public override Status Tick() => Tick(0);

    public override Status Tick(double dt)
    {
        for (var index = _current; index < ChildCount; ++index)
        {
            var current = Child[index];
            var node = Nodes[current];
            var status = node.Tick(dt);
            if (status is Status.Failure) continue;
            _current = status is Status.Success ? 0 : current;
            return status;
        }

        _current = 0;
        return Status.Failure;
    }

    public override void Reset()
    {
        base.Reset();
        _current = 0;
    }
}