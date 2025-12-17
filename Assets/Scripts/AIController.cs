using Unity.Behavior;
using UnityEngine;

public class AIController : MonoBehaviour
{
    protected PerceptionComponent Perception;
    protected BehaviorGraphAgent BehaviorGraphAgent;

    protected virtual void Awake()
    {
        BehaviorGraphAgent = GetComponent<BehaviorGraphAgent>();
        Perception = GetComponent<PerceptionComponent>();
    }

    protected virtual void HandleSensed(SenseInformation info)
    {

    }

    protected virtual void OnEnable()
    {
        if (Perception != null)
        {
            Perception.OnSenseUpdated += HandleSensed;
        }
    }

    protected virtual void OnDisable()
    {
        if (Perception != null)
        {
            Perception.OnSenseUpdated -= HandleSensed;
        }
    }

}
