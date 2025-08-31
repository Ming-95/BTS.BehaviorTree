using System.Reflection;
using BTS.BehaviorTree.Features;
using BTS.BehaviorTree.Generic;
using BTS.BehaviorTree.Interfaces;
using BTS.BehaviorTree.Nodes.Composites;
using BTS.BehaviorTree.Nodes.Leafs;
using Newtonsoft.Json;

namespace BTS.BehaviorTree.Builder;

internal static class BtBuilderCache
{
    private static readonly NodeItem[] _empty = [];

    static BtBuilderCache()
    {
        var types = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(x => x.GetTypes());
        
        // Composite 타입 가져오기

        var attribute = typeof(BtAttribute);
        var composite = typeof(Composite);
        var nodeInterface = typeof(IBtNode);

        _typeCache = types
            .Where(t => t.IsClass && (
                t.GetCustomAttributes(attribute, inherit: false).Length != 0 ||
                (composite.IsAssignableFrom(t) && t != composite) // Composite 자신은 제외하고 상속받은 클래스만
            ))
            .ToDictionary(x => x.Name);

        // 클래스 이름으로 상위 클래스 타입을 가져오는 사전 구성
        // 예: IsStatusEffect 클래스 이름으로 ConditionNode 타입을 가져올 수 있음
        _leafCache = _typeCache.Values
            .Where(t => t is { IsClass: true, IsAbstract: false } && nodeInterface.IsAssignableFrom(t))
            .DistinctBy(t=> t.BaseType!.Name)
            .ToDictionary(t=> _LeafRename(t.BaseType!.Name), t=> t.BaseType!);

        Console.WriteLine();
        return;

        string _LeafRename(string name)
            => name switch
            {
                nameof(ActionNode) => "Action",
                nameof(ConditionNode) => "Condition",
                _ => name
            };
    }

    private static readonly Dictionary<string, Type> _typeCache;
    
    private static readonly Dictionary<string, Type> _leafCache;

    private static readonly Dictionary<string, NodeItem?[]> _nodeCache = [];
    
    internal static bool TryGetType(string name, out Type? type) => _typeCache.TryGetValue(name, out type);

    internal static bool TryGetNodeType(string name, out Type? type) => _leafCache.TryGetValue(name, out type);
    
    internal static NodeItem[] GetOrAddNodes(string name, string json)
    {
        if (_nodeCache.TryGetValue(name, out var items))
            return items!;
        
        var nodes = JsonConvert.DeserializeObject<Node<NodeItem>>(json);
        if (nodes?.IsEmpty ?? true)
            return _empty;
        
        items = ToSortedArray(nodes);
        if (items.Length is 0 || items.Any(item => item is null))
            return _empty;
        
        _nodeCache.Add(name, items);
        return items!;
    }
    
    private static NodeItem?[] ToSortedArray(Node<NodeItem> root)
    {
        var result = new List<Node<NodeItem>>();
        Traverse(root, result);
        return result
            .Select(n => n.Value)
            .OrderBy(n => n?.Index) // Index 기준 정렬
            .ToArray();
    }

    private static void Traverse(Node<NodeItem> node, List<Node<NodeItem>> result)
    {
        if (node.Value is null)
        {
            return;
        }
     
        result.Add(node);
        var count = node.Items.Count;
        node.Value.Childs = new int[count];

        for (var index = 0; index < count; ++index)
        {
            var child = node.Items[index];
            if (child.Value is null)
            {
                continue;
            }

            node.Value.Childs[index] = child.Value.Index;
            Traverse(child, result);
        }
    }
}