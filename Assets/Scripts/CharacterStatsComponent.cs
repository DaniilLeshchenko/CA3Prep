using UnityEngine;

public class CharacterStatsComponent : MonoBehaviour
{
    [Header("Character Stats")]

    [SerializeField]
    [Tooltip("Courage value of the character")]
    private float courage = 0.5f;
    public float Courage => courage;
}
