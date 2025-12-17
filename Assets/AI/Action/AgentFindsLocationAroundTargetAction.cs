using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Agent finds Location around Target", story: "[Agent] finds [Location] around [Target]", category: "Action", id: "b0289bc00827319df4fcb8e3fd616d8d")]
public partial class AgentFindsLocationAroundTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<Vector3> Location;
    [SerializeReference] public BlackboardVariable<GameObject> Target;

    [SerializeReference] public BlackboardVariable<float> SearchRadius;

    private Vector3 lastPosition;
    protected override Status OnStart()
    {
        if(lastPosition == null)
        {
            lastPosition = Target.Value.transform.position;
        }
        else
        {
            lastPosition = Agent.Value.transform.position;
        }
        
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        Vector3 random = UnityEngine.Random.insideUnitSphere * SearchRadius;
        random += Agent.Value.transform.position;

        NavMeshHit hit;

        if(NavMesh.SamplePosition(random, out hit, SearchRadius, LayerMask.NameToLayer("Environment")))
        {
            Location.Value = hit.position;
            return Status.Success;
        }
        return Status.Failure;
    }

    protected override void OnEnd()
    {
    }
}

