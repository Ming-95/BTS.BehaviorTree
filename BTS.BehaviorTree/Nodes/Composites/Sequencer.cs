namespace BTS.BehaviorTree.Nodes.Composites;

internal sealed class Sequencer : Composite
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
            if (status is Status.Success) continue;
            _current = status is Status.Failure ? 0 : current;
            return status;
        }

        _current = 0;
        return Status.Success;
    }

    public override void Reset()
    {
        base.Reset();
        _current = 0;
    }
}