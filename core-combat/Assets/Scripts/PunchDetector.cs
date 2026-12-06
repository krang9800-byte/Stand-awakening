using System;
using UnityEngine;
using UnityEngine.XR;

/// Put one of these on each hand/controller transform (LeftHand Controller, RightHand Controller).
/// Measures how fast your real hand is moving and turns fast swings into punches.
public class PunchDetector : MonoBehaviour
{
    public XRNode hand = XRNode.RightHand;

    [Header("Punch tuning (meters per second)")]
    public float punchSpeed = 1.8f;       // fast enough to count as a punch
    public float heavySpeed = 3.5f;       // fast enough to count as a heavy punch
    public float hitRadius = 0.12f;       // size of the fist
    public float punchCooldown = 0.18f;   // stops one swing from hitting many times
    public LayerMask hitMask = ~0;

    [Header("Damage")]
    public float lightDamage = 8f;
    public float heavyDamage = 22f;
    public float lightForce = 4f;
    public float heavyForce = 10f;

    /// direction of the punch, speed of the punch, true if it connected with something
    public event Action<Vector3, float, bool> OnPunch;

    public float CurrentSpeed { get; private set; }
    public Vector3 CurrentVelocity { get; private set; }

    Vector3 lastPos;
    float lastPunchTime = -10f;
    readonly Collider[] hits = new Collider[8];

    void OnEnable() { lastPos = transform.position; }

    void Update()
    {
        // unscaledDeltaTime so your hands still feel normal during time stop
        float dt = Mathf.Max(Time.unscaledDeltaTime, 0.0001f);
        CurrentVelocity = (transform.position - lastPos) / dt;
        CurrentSpeed = CurrentVelocity.magnitude;
        lastPos = transform.position;

        if (CurrentSpeed < punchSpeed) return;
        if (Time.unscaledTime - lastPunchTime < punchCooldown) return;

        int count = Physics.OverlapSphereNonAlloc(transform.position, hitRadius, hits, hitMask,
            QueryTriggerInteraction.Ignore);

        bool connected = false;
        bool heavy = CurrentSpeed >= heavySpeed;
        Vector3 dir = CurrentVelocity.normalized;

        for (int i = 0; i < count; i++)
        {
            var target = hits[i].GetComponentInParent<IHittable>();
            if (target == null) continue;

            target.TakeHit(heavy ? heavyDamage : lightDamage, dir,
                heavy ? heavyForce : lightForce, transform.position);
            connected = true;
        }

        if (connected)
        {
            lastPunchTime = Time.unscaledTime;
            Haptic(heavy ? 1f : 0.5f, heavy ? 0.15f : 0.08f);
            OnPunch?.Invoke(dir, CurrentSpeed, true);
        }
    }

    /// Swing counts as a "throwing" motion even if it missed. Used by the Stand barrage.
    public bool IsSwinging => CurrentSpeed >= punchSpeed;

    public void Haptic(float amplitude, float duration)
    {
        var device = InputDevices.GetDeviceAtXRNode(hand);
        if (device.isValid) device.SendHapticImpulse(0, amplitude, duration);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, hitRadius);
    }
}
