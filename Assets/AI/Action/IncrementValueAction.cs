using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "IncrementValue", story: "Add [Amount] to [Value]", category: "Action", id: "865dc9e5c175f7ac6f792ec435254f5c")]
public partial class IncrementValueAction : Action
{
    [SerializeReference] public BlackboardVariable<int> Amount;
    [SerializeReference] public BlackboardVariable<int> Value;

    protected override Status OnStart()
    {
        Value.Value += Amount.Value;
        return Status.Running;
    }


}

