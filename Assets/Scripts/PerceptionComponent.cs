using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[Serializable]
public enum SenseType
{
    Sight,
    Hearing
}

[Serializable]
public class SenseInformation
{
    public SenseType Type;
    public GameObject Source;
    public FactionRelation Relation;
    public bool HasSensed;
    public float LastTimeSensed;
}

[Serializable]
public sealed class DetectionEntry
{
    public GameObject Target;
    public FactionDefinition Faction;
    public FactionRelation Relation;
    public SenseType LastSense;
    public float LastSensedTime;
    public float LostAfterSeconds;
}

[RequireComponent(typeof(FactionComponent))]
public class PerceptionComponent : MonoBehaviour
{
    public Action<SenseInformation> OnSenseUpdated;

    private FactionDefinition Faction;

    [Header("Faction Settings")]
    public bool DetectEnemies = false;
    public bool DetectFriendlies = false;
    public bool DetectNeutrals = false;

    [Header("Senses")]
    public List<SenseConfig> Senses;

    private Dictionary<GameObject, DetectionEntry> Detected = new();

#if UNITY_EDITOR
    [Header("Debug")]
    public Color SightColor = Color.yellow;
#endif
    Vector3 DirFromAngle(float angleInDegrees)
    {
        angleInDegrees += transform.eulerAngles.y;

        return new Vector3(
            Mathf.Sin(angleInDegrees * Mathf.Deg2Rad),
            0,
            Mathf.Cos(angleInDegrees * Mathf.Deg2Rad)
        );
    }

    private void Awake()
    {
        Faction = GetComponent<FactionComponent>().Faction;
    }

    private void Update()
    {
        Debug.Log("Perception Update running");

        foreach (SenseConfig sense in Senses)
        {
            if (sense == null)
            {
                continue;
            }
            switch (sense.Sense)
            {
                case SenseType.Sight:
                    UpdateSight(sense as SightConfig);
                    break;

                case SenseType.Hearing:
                    break;
            }
        }
        CleanupLostDetections();
    }

    private void UpdateSight(SightConfig sightConfig)
    {
        Debug.Log("UpdateSight called");

        var hits = Physics.OverlapSphere(transform.position, sightConfig.ViewRadius, sightConfig.TargetMask);

        foreach (var hit in hits)
        {
            Debug.Log($"Overlap hit: {hit.name}");

            var factionComp = hit.GetComponent<FactionComponent>();

            if (factionComp == null)
            {
                continue;
            }

            Vector3 dirToTarget = (hit.transform.position - transform.position).normalized;
            float angleToTarget = Vector3.Angle(transform.forward, dirToTarget);

            if (angleToTarget > sightConfig.ViewAngle * 0.5f)
            {
                continue;
            }

            Vector3 origin = transform.position;
            Vector3 targetPos = hit.bounds.center;
            Vector3 dir = (targetPos - origin).normalized;

            float distance = Vector3.Distance(origin, targetPos);

            if (sightConfig.ObstructionMask.value != 0)
            {
                if (Physics.Raycast(origin, dir, out RaycastHit occlusionHit, distance, sightConfig.ObstructionMask))
                {
                    continue;
                }
            }
            RegisterDetection(sightConfig, hit.gameObject, factionComp.Faction);
        }
    }

    protected bool ShouldDetectFaction(FactionDefinition targetFaction)
    {
        FactionRelation relation = FactionManager.GetRelation(Faction, targetFaction);
        Debug.Log($"Relation with {targetFaction.name} = {relation}");

        return (relation == FactionRelation.Enemy && DetectEnemies) ||
               (relation == FactionRelation.Friendly && DetectFriendlies) ||
               (relation == FactionRelation.Neutral && DetectNeutrals);
    }

    private void RegisterDetection(SenseConfig sense, GameObject target, FactionDefinition targetFaction)
    {
        Debug.Log($"RegisterDetection CALLED for {target.name}");

        if (!ShouldDetectFaction(targetFaction))
        {
            return;
        }
       
        float now = Time.time;
        var relation = FactionManager.GetRelation(Faction, targetFaction);

        if(!Detected.TryGetValue(target, out DetectionEntry entry))
        {
            entry = new DetectionEntry
            {
                Target = target,
                Faction = targetFaction,
                Relation = relation,
                LastSense = sense.Sense,
                LastSensedTime = now,
                LostAfterSeconds = sense.LostAfterSeconds
            };

            Detected.Add(target, entry);

            OnSenseUpdated?.Invoke(new SenseInformation
            {
                Type = sense.Sense,
                Source = target,
                Relation = relation,
                HasSensed = true,
                LastTimeSensed = now
            });
            return;
        }

        entry.LastSense = sense.Sense;
        entry.LastSensedTime = now;
        entry.Relation = relation;
        entry.LostAfterSeconds = Mathf.Max(entry.LostAfterSeconds, sense.LostAfterSeconds);
    }

    private void CleanupLostDetections()
    {
        float now = Time.time;
        var key = new List<GameObject>(Detected.Keys);

        foreach (var target in key)
        {
            if (target == null)
            {
                Detected.Remove(target);
                continue;
            }

            var entry = Detected[target];

            if (now - entry.LastSensedTime > entry.LostAfterSeconds)
            {
                OnSenseUpdated?.Invoke(new SenseInformation
                {
                    Type = entry.LastSense,
                    Source = target,
                    Relation = entry.Relation,
                    HasSensed = false,
                    LastTimeSensed = now
                });
                Detected.Remove(target);
            }
        }
    }

    private void OnDrawGizmos()
    {
        foreach (SenseConfig sence in Senses)
        {
            if (sence == null)
            {
                continue;
            }

            switch (sence.Sense)
            {
                case SenseType.Sight:

                    SightConfig sightDebug = sence as SightConfig;

                    Gizmos.color = Color.yellow;
                    Gizmos.DrawWireSphere(transform.position, sightDebug.ViewRadius);

                    Handles.color = Color.yellow;
                    Handles.DrawSolidArc(
                        transform.position,
                        Vector3.up,
                        DirFromAngle(-sightDebug.ViewAngle / 2),
                        sightDebug.ViewAngle,
                        sightDebug.ViewRadius
                    );
                    break;
            }
        }
    }
}
