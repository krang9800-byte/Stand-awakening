using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

/// Star Platinum: floats beside you, joins your punches, goes into an ORA barrage
/// when you throw punches quickly, and stops time when you hold both grips.
///
/// Setup: add to an empty object. Drag in your Main Camera (head), both PunchDetectors,
/// and your Stand model. Optional: assign two fist transforms for the barrage animation.
public class StarPlatinum : MonoBehaviour
{
    [Header("References")]
    public Transform head;
    public PunchDetector leftHand;
    public PunchDetector rightHand;
    public Transform standModel;
    public Transform standLeftFist;
    public Transform standRightFist;

    [Header("Following")]
    public Vector3 offset = new Vector3(0.6f, 0.1f, -0.7f); // right and behind you
    public float followSpeed = 6f;

    [Header("ORA Barrage")]
    public int punchesToTrigger = 3;      // punches within the window
    public float triggerWindow = 1.0f;
    public float barrageReach = 3.5f;
    public float barrageCone = 50f;       // degrees in front of you
    public float tickInterval = 0.06f;    // time between barrage hits
    public float tickDamage = 2.5f;
    public float tickForce = 0.6f;
    public float finisherDamage = 25f;
    public float finisherForce = 14f;
    public float keepAliveTime = 0.45f;   // stop swinging this long and the barrage ends

    [Header("Time Stop")]
    public float timeStopSeconds = 5f;
    public float gripHoldTime = 0.8f;

    [Header("Effects (optional)")]
    public AudioSource oraAudio;
    public ParticleSystem impactParticles;

    readonly Queue<float> punchTimes = new Queue<float>();
    bool barraging;
    float barrageLastSwing, nextTick;
    Hittable barrageTarget;
    float gripHeld;

    void OnEnable()
    {
        if (leftHand) leftHand.OnPunch += OnPlayerPunch;
        if (rightHand) rightHand.OnPunch += OnPlayerPunch;
    }

    void OnDisable()
    {
        if (leftHand) leftHand.OnPunch -= OnPlayerPunch;
        if (rightHand) rightHand.OnPunch -= OnPlayerPunch;
    }

    void Update()
    {
        FollowPlayer();
        UpdateBarrage();
        UpdateTimeStopGesture();
    }

    // ---------- following ----------
    void FollowPlayer()
    {
        if (head == null || standModel == null) return;

        Quaternion yaw = Quaternion.Euler(0f, head.eulerAngles.y, 0f);
        Vector3 target = head.position + yaw * offset;
        float t = 1f - Mathf.Exp(-followSpeed * Time.unscaledDeltaTime);

        standModel.position = Vector3.Lerp(standModel.position, target, t);
        standModel.rotation = Quaternion.Slerp(standModel.rotation, yaw, t);
    }

    // ---------- barrage ----------
    void OnPlayerPunch(Vector3 dir, float speed, bool connected)
    {
        punchTimes.Enqueue(Time.unscaledTime);
        while (punchTimes.Count > 0 && Time.unscaledTime - punchTimes.Peek() > triggerWindow)
            punchTimes.Dequeue();

        if (!barraging && punchTimes.Count >= punchesToTrigger)
            StartBarrage();
    }

    void StartBarrage()
    {
        barrageTarget = FindTarget();
        if (barrageTarget == null) return;

        barraging = true;
        barrageLastSwing = Time.unscaledTime;
        nextTick = Time.unscaledTime;
        if (oraAudio) oraAudio.Play();
    }

    void UpdateBarrage()
    {
        if (!barraging) return;

        bool swinging = (leftHand && leftHand.IsSwinging) || (rightHand && rightHand.IsSwinging);
        if (swinging) barrageLastSwing = Time.unscaledTime;

        // Keep punching to keep the barrage going
        if (Time.unscaledTime - barrageLastSwing > keepAliveTime || barrageTarget == null || barrageTarget.IsDead)
        {
            EndBarrage();
            return;
        }

        AnimateFists();

        if (Time.unscaledTime >= nextTick)
        {
            nextTick = Time.unscaledTime + tickInterval;
            Vector3 dir = (barrageTarget.transform.position - standModel.position).normalized;
            barrageTarget.TakeHit(tickDamage, dir, tickForce, barrageTarget.transform.position);
            if (impactParticles)
            {
                impactParticles.transform.position = barrageTarget.transform.position;
                impactParticles.Emit(2);
            }
            if (leftHand) leftHand.Haptic(0.25f, 0.04f);
            if (rightHand) rightHand.Haptic(0.25f, 0.04f);
        }
    }

    void EndBarrage()
    {
        barraging = false;
        punchTimes.Clear();
        if (oraAudio) oraAudio.Stop();

        // Big finishing punch
        if (barrageTarget != null && !barrageTarget.IsDead)
        {
            Vector3 dir = (barrageTarget.transform.position - standModel.position).normalized;
            barrageTarget.TakeHit(finisherDamage, dir + Vector3.up * 0.2f, finisherForce,
                barrageTarget.transform.position);
            if (leftHand) leftHand.Haptic(1f, 0.2f);
            if (rightHand) rightHand.Haptic(1f, 0.2f);
        }
        barrageTarget = null;
    }

    void AnimateFists()
    {
        if (standLeftFist == null || standRightFist == null || barrageTarget == null) return;
        Vector3 from = standModel.position + Vector3.up * 0.2f;
        Vector3 to = barrageTarget.transform.position;
        float a = Mathf.Abs(Mathf.Sin(Time.unscaledTime * 40f));
        float b = Mathf.Abs(Mathf.Cos(Time.unscaledTime * 40f));
        standLeftFist.position = Vector3.Lerp(from, to, a) + standModel.right * -0.12f;
        standRightFist.position = Vector3.Lerp(from, to, b) + standModel.right * 0.12f;
    }

    Hittable FindTarget()
    {
        if (head == null) return null;
        Hittable best = null;
        float bestScore = float.MaxValue;
        Vector3 origin = head.position;

        foreach (var col in Physics.OverlapSphere(origin, barrageReach))
        {
            var h = col.GetComponentInParent<Hittable>();
            if (h == null || h.IsDead) continue;

            Vector3 to = h.transform.position - origin;
            float angle = Vector3.Angle(head.forward, to);
            if (angle > barrageCone) continue;

            float score = angle + to.magnitude * 5f; // prefer what you're looking at, then close
            if (score < bestScore) { bestScore = score; best = h; }
        }
        return best;
    }

    // ---------- time stop ----------
    void UpdateTimeStopGesture()
    {
        bool leftGrip = Grip(XRNode.LeftHand);
        bool rightGrip = Grip(XRNode.RightHand);

        if (leftGrip && rightGrip) gripHeld += Time.unscaledDeltaTime;
        else gripHeld = 0f;

        if (gripHeld >= gripHoldTime && TimeStopManager.Instance != null)
        {
            if (TimeStopManager.Instance.TryStopTime(timeStopSeconds))
            {
                if (leftHand) leftHand.Haptic(1f, 0.4f);
                if (rightHand) rightHand.Haptic(1f, 0.4f);
            }
            gripHeld = 0f;
        }
    }

    static bool Grip(XRNode node)
    {
        var device = InputDevices.GetDeviceAtXRNode(node);
        return device.isValid &&
               device.TryGetFeatureValue(CommonUsages.gripButton, out bool pressed) && pressed;
    }
}
