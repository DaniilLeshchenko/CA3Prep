using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Faction Definition", menuName = "Data/Faction Definition", order = 51)]
public class FactionDefinition : ScriptableObject
{
    public string FactionName;
    public int FactionID;
    public List<FactionRelationshipEntry> relations = new List<FactionRelationshipEntry>();
}

[Serializable]
public enum FactionRelation
{
    Friendly,
    Enemy,
    Neutral
}

[Serializable]
public class FactionRelationshipEntry
{
    public FactionDefinition OtherFaction;
    public FactionRelation Relation;
}

public static class FactionManager
{
    public static FactionRelation GetRelation(FactionDefinition a, FactionDefinition b)
    {
        if (a == null || b == null)
        {
           return FactionRelation.Neutral;
        }

        foreach (var entry in a.relations)
        {
            if (entry.OtherFaction == b)
            {
                return entry.Relation;
            }
        }
        return FactionRelation.Neutral;
    }

    public static bool IsEnemy(FactionDefinition a, FactionDefinition b)
    {
        return GetRelation(a, b) == FactionRelation.Enemy;
    }

    public static bool IsFriendly(FactionDefinition a, FactionDefinition b)
    {
        return GetRelation(a, b) == FactionRelation.Friendly;
    }
}
