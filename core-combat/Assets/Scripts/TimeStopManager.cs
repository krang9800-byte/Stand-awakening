using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// One of these in the scene. Freezes every Hittable except the player.
/// Hook onTimeStopStart / onTimeStopEnd to your blue filter, sound effects, and music.
public class TimeStopManager : MonoBehaviour
{
    public static TimeStopManager Instance { get; private set; }
    public static bool IsStopped { get; private set; }

    public float cooldown = 12f;

    public UnityEvent onTimeStopStart;
    public UnityEvent onTimeStopEnd;

    static readonly List<Hittable> targets = new List<Hittable>();
    float readyAt;

    void Awake() { Instance = this; }

    public static void Register(Hittable h)
    {
        if (!targets.Contains(h)) targets.Add(h);
        if (IsStopped) h.Freeze(); // enemies that spawn mid-stop freeze too
    }

    public static void Unregister(Hittable h) { targets.Remove(h); }

    public bool CanStop => !IsStopped && Time.unscaledTime >= readyAt;

    public bool TryStopTime(float seconds)
    {
        if (!CanStop) return false;
        StartCoroutine(StopRoutine(seconds));
        return true;
    }

    IEnumerator StopRoutine(float seconds)
    {
        IsStopped = true;
        foreach (var t in targets) if (t != null) t.Freeze();
        onTimeStopStart?.Invoke();

        yield return new WaitForSecondsRealtime(seconds);

        IsStopped = false;
        foreach (var t in targets) if (t != null) t.Unfreeze();
        onTimeStopEnd?.Invoke();
        readyAt = Time.unscaledTime + cooldown;
    }
}
