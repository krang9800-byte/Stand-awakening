using System;
using UnityEngine;

/// <summary>
/// Global slow-down applied only to enemies (the player keeps moving at full speed).
/// Enemies multiply their delta time by TimeWarp.EnemyScale.
///   Scale 0.05 = Time Warp (near-freeze), scale 0 = Time Stop (full freeze).
/// Always change the scale with Set() so enemies hear about the moment time resumes.
/// </summary>
public static class TimeWarp
{
    public static float EnemyScale = 1f;

    /// <summary>True while time is fully stopped (hits are queued, not applied).</summary>
    public static bool Frozen => EnemyScale <= 0f;

    /// <summary>Fired when a full Time Stop ends. Enemies apply their queued hits.</summary>
    public static event Action Resumed;

    public static void Set(float scale)
    {
        bool wasFrozen = Frozen;
        EnemyScale = scale;
        if (wasFrozen && !Frozen) Resumed?.Invoke();
    }
}
