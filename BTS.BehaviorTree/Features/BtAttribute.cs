namespace BTS.BehaviorTree.Features;

[AttributeUsage(AttributeTargets.Class)]
public class BtAttribute(string name) : Attribute
{
    public readonly string Name = name;
}