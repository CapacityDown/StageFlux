using System;

namespace REPOJP.StagePhysicsEvents;

internal static class SunstoneEventPolicy
{
    internal const string RockResourcePath = "items/hazard items/rock slide rock";
    internal const float RockSpawnMargin = 0.15f;
    internal const float RockMaximumHeight = 6f;
    internal const float RockMinimumFall = 0.5f;

    // availableRise is a sphere sweep from the first non-overlapping position
    // above the floor, not a ceiling ray that ignores the rock's actual size.
    internal static bool TryRockSpawnHeight(float radius, float availableRise, out float height)
    {
        height = 0f;
        if (float.IsNaN(radius) || float.IsInfinity(radius) || radius <= 0f ||
            float.IsNaN(availableRise) || float.IsInfinity(availableRise)) return false;
        float baseHeight = radius + RockSpawnMargin;
        float rise = Math.Min(availableRise, RockMaximumHeight - baseHeight);
        if (rise < RockMinimumFall) return false;
        height = baseHeight + rise;
        return true;
    }

    internal static int WaveCapacity(int requested, int maximum, int active) =>
        Math.Min(Math.Clamp(requested, 0, 30), Math.Max(0, Math.Clamp(maximum, 1, 30) - Math.Max(0, active)));

    internal static float RollPayloadDuration(float requested, float remaining, bool player)
    {
        if (float.IsNaN(requested) || float.IsNaN(remaining) || float.IsInfinity(requested) || float.IsInfinity(remaining)) return 0f;
        float actual = Math.Max(0f, Math.Min(requested, remaining));
        return player ? actual * 0.5f : actual;
    }
}
