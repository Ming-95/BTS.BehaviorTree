namespace BTS.BehaviorTree.Interfaces;

public interface IBt
{
    bool Active { get; }
    Status OnTick();
    Status OnTick(double dt);
    void OnReset();
}