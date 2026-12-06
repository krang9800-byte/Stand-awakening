using UnityEngine;

/// <summary>
/// Global slow-down applied only to enemies (the player keeps moving at full speed).
/// Enemies multiply their delta time by TimeWarp.EnemyScale.
/// </summary>
public static class TimeWarp
{
    public static float EnemyScale = 1f;
}
