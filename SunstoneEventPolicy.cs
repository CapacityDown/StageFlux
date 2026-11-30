using System;
using System.Collections.Generic;

namespace REPOJP.StagePhysicsEvents;

internal static class SunstoneEventPolicy
{
    internal const string RockResourcePath = "items/hazard items/rock slide rock";
    internal const float RockSpawnMargin = 0.15f;
    internal const float RockMaximumHeight = 6f;
    internal const float RockMinimumFall = 0.5f;
    // Native RockSlide defaults: 1-3 showers, each 4-8 rocks over 3 seconds,
    // with 2-4 seconds between shower starts. Count settings override rocks per shower.
    internal const int RockShowersMin = 1;
    internal const int RockShowersMax = 3;
    internal const float RockShowerDuration = 3f;
    internal const int RockDefaultCountMin = 8;
    internal const int RockDefaultCountMax = 16;
    internal const int RockMaximumActive = 60;

    internal static List<T> OccupiedFirst<T>(List<T> randomizedRooms, Predicate<T> occupied)
    {
        List<T> first = new(), remaining = new();
        foreach (T room in randomizedRooms)
            (occupied(room) ? first : remaining).Add(room);
        first.AddRange(remaining);
        return first;
    }

    internal static (int Minimum, int Maximum, int Active) MigrateRockDefaults(int revision, int minimum, int maximum, int active)
    {
        if (revision < 15)
        {
            if (minimum == 4 && maximum == 8)
            { minimum = RockDefaultCountMin; maximum = RockDefaultCountMax; }
            if (active == 30) active = RockMaximumActive;
        }
        return (minimum, maximum, active);
    }

    internal static float RockSequenceScale(int showers, float firstGap, float secondGap, float interval)
    {
        float duration = RockShowerDuration + (showers >= 2 ? firstGap : 0f) + (showers >= 3 ? secondGap : 0f);
        // Finish this room before the next interval; short custom intervals compress timing only.
        return Math.Min(1f, Math.Max(0.1f, interval - 0.1f) / duration);
    }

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

    internal static int WaveCapacity(int requested, int maximum, int active, int limit = 30) =>
        Math.Min(Math.Clamp(requested, 0, limit), Math.Max(0, Math.Clamp(maximum, 1, limit) - Math.Max(0, active)));

    internal static float RollPayloadDuration(float requested, float remaining, bool player)
    {
        if (float.IsNaN(requested) || float.IsNaN(remaining) || float.IsInfinity(requested) || float.IsInfinity(remaining)) return 0f;
        float actual = Math.Max(0f, Math.Min(requested, remaining));
        return player ? actual * 0.5f : actual;
    }
}
