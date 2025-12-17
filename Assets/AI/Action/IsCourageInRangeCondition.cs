using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "IsCourageInRange", story: "Is Courage for [Character] between [Min] and [Max]", category: "Conditions", id: "d3f7f58873343a3a1d0362461282c23c")]
public partial class IsCourageInRangeCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Character;
    [SerializeReference] public BlackboardVariable<float> Min;
    [SerializeReference] public BlackboardVariable<float> Max;

    private CharacterStatsComponent characterStatsComponent;
    public override bool IsTrue()
    {
        return characterStatsComponent.Courage >= Min && characterStatsComponent.Courage <= Max;
    }

    public override void OnStart()
    {
        if (Character == null)
        {
            return;
        }
       
        characterStatsComponent = Character.Value.GetComponent<CharacterStatsComponent>();

    }

    public override void OnEnd()
    {
        characterStatsComponent = null;
    }
}
