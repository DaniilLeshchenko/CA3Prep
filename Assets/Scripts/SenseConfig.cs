using UnityEngine;

public class SenseConfig : ScriptableObject
{
    [Header("Sense Settings")]
    public SenseType Sense = SenseType.Sight;
    public float LostAfterSeconds = 3;
}
