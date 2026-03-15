using System.Collections.Generic;
using UnityEngine;

public class NearestTargetFinder : MonoBehaviour
{
    private HashSet<Collider2D> _availableTargets = new HashSet<Collider2D>();

    public bool HasTargets => _availableTargets.Count > 0;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<IDamageable>(out _))
        {
            _availableTargets.Add(other);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (_availableTargets.Contains(other))
        {
            _availableTargets.Remove(other);
        }
    }

    public IDamageable GetNearestTarget(Vector2 center)
    {
        _availableTargets.RemoveWhere(collider => collider == null);

        if (_availableTargets.Count == 0)
            return null;

        Collider2D nearestTarget = null;
        float minSqrDistance = float.MaxValue;

        foreach (var collider in _availableTargets)
        {
            Vector2 closestPoint = collider.ClosestPoint(center);
            float distToTarget = (closestPoint - center).sqrMagnitude;

            if (distToTarget < minSqrDistance)
            {
                minSqrDistance = distToTarget;
                nearestTarget = collider;
            }
        }

        return nearestTarget?.GetComponent<IDamageable>();
    }
}