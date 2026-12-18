using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetingSystem : MonoBehaviour
{
    private string TargetTag = "Targetable";

    public bool IsInDistance(float aggroDistance, Vector3 position, Target target)
    {
        if(!target.IsActive())
        {
            return false;
        }

         var targetPosition = target.GetPosition();
        var distance = Vector3.Distance(targetPosition, position);
        return distance <= aggroDistance;
    }

    public Target FindTarget(float aggroDistance, Vector3 position)
    {
        var targetables = GameObject.FindGameObjectsWithTag(TargetTag);
        if(targetables == null)
        {
            return null;
        }

        var targets = new List<Target>();
        foreach(var targetable in targetables)
        {
            if(!targetable.activeSelf)
            {
                continue;
            }

            if(targetable.TryGetComponent<Target>(out var component))
            {
                targets.Add(component);
            }
        }

        foreach(var target in targets)
        {
            if(IsInDistance(aggroDistance, position, target))
            {
                return target;
            }
        }

        return null;
    }
}
