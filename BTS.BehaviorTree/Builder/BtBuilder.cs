using BTS.BehaviorTree.Generic;
using BTS.BehaviorTree.Interfaces;
using BTS.Common.Logs;

namespace BTS.BehaviorTree.Builder;

public class BtBuilder
{
    public static bool TryCreate(IBtOwner owner, IBlackBoard blackBoard, string name, string json, out IBt bt)
    {
        var items = BtBuilderCache.GetOrAddNodes(name, json);
        if (items.Length is 0)
        {
            bt = Bt.Default;
            return false;
        }
        
        bt = TryCreateInternal(owner, blackBoard, name, items);
        return bt.Active;
    }

    private static Bt TryCreateInternal(IBtOwner owner, IBlackBoard blackBoard, string name, NodeItem[] items)
    {
        var nodes = new IBtNode[items.Length];
        for (int index = 0, length = items.Length; index < length; ++index)
        {
            //컴포지트 / 액션, 컨디션
            
            var item = items[index];
            if (BtBuilderCache.TryGetType(item.Name, out var type) is false ||
                BtBuilderCache.TryGetNodeType(item.Type, out var nodeType) is false)
            {
                Log.Error($"not exists node type. Bt({name}) Name({item.Name}) Type({item.Type})");
                return Bt.Default;
            }
            
            // 만들어질 노드의 역할이 올바른지 체크. ActionNode인데 Condition으로 사용하려고 하는 등의 방지 -by looper.
            // SubClassOf 고려.
            if (nodeType!.IsAssignableFrom(type!) is false)
            {
                Log.Error($"node type miss match. Bt({name}) Name({item.Name}) Type({item.Type})");
                return Bt.Default;
            }
            
            // reflection 제거 고려 -by looper.
            if (Activator.CreateInstance(type) is not IBtNode node)
            {
                Log.Error($"cannot create node. Bt({name}) Name({item.Name})");
                return Bt.Default;
            }
            
            node.SetNodeItem(item);
            nodes[index] = node;
        }

        return new Bt(owner, blackBoard, nodes);
    }
}