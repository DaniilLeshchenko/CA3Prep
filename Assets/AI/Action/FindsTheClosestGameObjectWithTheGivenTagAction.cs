using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Finds the closest GameObject with the given tag", story: "Find [Target] closest to [Agent] with tag: [Tag]", category: "Action", id: "3a434d0611e5b905dccc314a56e38a74")]
public partial class FindsTheClosestGameObjectWithTheGivenTagAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<string> Tag;

    protected override Status OnStart()
    {
        if (Agent.Value == null)
        {
            LogFailure("Agent is null.");
            return Status.Failure;
        }

        Vector3 agentPosition = Agent.Value.transform.position;
        GameObject[] gameObjects = GameObject.FindGameObjectsWithTag(Tag.Value);
        float closestDistanceSqr = Mathf.Infinity;
        GameObject closestGameObject = null;

        foreach (GameObject gameObject in gameObjects)
        {
            float destanceSq = Vector3.SqrMagnitude(agentPosition - gameObject.transform.position);
            if (closestGameObject == null || destanceSq < closestDistanceSqr)
            {
                closestGameObject = gameObject;
                closestDistanceSqr = destanceSq;
            }
        }

        Target.Value = closestGameObject;
        return Target.Value == null ? Status.Failure : Status.Success;
    }
}

