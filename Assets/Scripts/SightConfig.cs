using UnityEngine;

[CreateAssetMenu( fileName = "Sight Config", menuName = "Data/Senses/Sight Config")]
public class SightConfig : SenseConfig
{
    [Header("Vision Settings")]
    public float ViewRadius = 5f;

    [Range(0, 360)]
    public float ViewAngle = 90f;

    public LayerMask TargetMask;
    public LayerMask ObstructionMask;
}
