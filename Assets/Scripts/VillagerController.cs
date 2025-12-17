using Unity.Behavior;
using UnityEngine;

[System.Serializable]
[BlackboardEnum]
public enum VillagerState
{
    Idle,
    Working,
    Attacking,
    Investigating,
    Chasing,
    Fleeing
}

public class VillagerController : AIController
{
    protected override void HandleSensed(SenseInformation info)
    {
        switch (info.Type)
        {
            case SenseType.Sight:
                BehaviorGraphAgent.BlackboardReference
                    .SetVariableValue<bool>("HasDetectedTarget", info.HasSensed);

                Debug.Log($"Has Seen: {info.HasSensed}");
                break;
        }
    }
}
