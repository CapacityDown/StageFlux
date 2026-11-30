using System.Collections.Generic;
using UnityEngine;

namespace REPOJP.StagePhysicsEvents;

internal static class RockfallPlacement
{
    internal static bool TryGetRadius(GameObject prefab, out float radius)
    {
        radius = 0f;
        // Prefab Collider.bounds can be empty. Measure serialized collider geometry
        // in root space instead; a sphere covers every random launch orientation.
        foreach (Collider collider in prefab.GetComponentsInChildren<Collider>(true))
        {
            if (!collider.enabled || collider.isTrigger) continue;
            Bounds bounds;
            if (collider is BoxCollider box) bounds = new Bounds(box.center, box.size);
            else if (collider is SphereCollider sphere) bounds = new Bounds(sphere.center, Vector3.one * (2f * sphere.radius));
            else if (collider is CapsuleCollider capsule)
            {
                Vector3 size = Vector3.one * (2f * capsule.radius);
                size[capsule.direction] = Mathf.Max(capsule.height, 2f * capsule.radius);
                bounds = new Bounds(capsule.center, size);
            }
            else if (collider is MeshCollider mesh && mesh.sharedMesh != null) bounds = mesh.sharedMesh.bounds;
            else return false; // Unknown solid geometry must not bypass placement checks.
            Matrix4x4 toRoot = prefab.transform.worldToLocalMatrix * collider.transform.localToWorldMatrix;
            for (int corner = 0; corner < 8; corner++)
            {
                Vector3 offset = Vector3.Scale(bounds.extents, new Vector3(
                    (corner & 1) == 0 ? -1f : 1f, (corner & 2) == 0 ? -1f : 1f, (corner & 4) == 0 ? -1f : 1f));
                Vector3 point = Vector3.Scale(toRoot.MultiplyPoint3x4(bounds.center + offset), prefab.transform.localScale);
                radius = Mathf.Max(radius, point.magnitude);
            }
        }
        return radius > 0f && !float.IsNaN(radius) && !float.IsInfinity(radius);
    }

    internal static bool TryGetPosition(Vector3 floor, float radius, RockfallRoom room,
        List<(Vector3 Position, float Radius)> used, out Vector3 position)
    {
        position = default;
        float baseHeight = radius + SunstoneEventPolicy.RockSpawnMargin;
        float maximumRise = SunstoneEventPolicy.RockMaximumHeight - baseHeight;
        if (!SunstoneEventPolicy.TryRockSpawnHeight(radius, maximumRise, out _)) return false;
        Vector3 start = floor + Vector3.up * baseHeight;
        int mask = Physics.DefaultRaycastLayers;
        if (Physics.CheckSphere(start, radius, mask, QueryTriggerInteraction.Ignore)) return false;
        float availableRise = Physics.SphereCast(start, radius, Vector3.up, out RaycastHit ceiling,
            maximumRise, mask, QueryTriggerInteraction.Ignore)
            ? ceiling.distance - SunstoneEventPolicy.RockSpawnMargin : maximumRise;
        if (!SunstoneEventPolicy.TryRockSpawnHeight(radius, availableRise, out float height)) return false;
        position = floor + Vector3.up * height;
        // Outdoor room volumes can end below the 6 m height cap even without a
        // physical ceiling. Lower the spawn within this room, never switch rooms.
        while (!room.Contains(position))
        {
            height -= 0.25f;
            if (height < baseHeight + SunstoneEventPolicy.RockMinimumFall) return false;
            position = floor + Vector3.up * height;
        }
        foreach (var previous in used)
            if (Vector3.Distance(position, previous.Position) < radius + previous.Radius + SunstoneEventPolicy.RockSpawnMargin)
                return false;
        return !Physics.CheckSphere(position, radius, mask, QueryTriggerInteraction.Ignore);
    }
}
