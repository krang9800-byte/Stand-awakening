using UnityEngine;
using UnityEngine.XR;

/// <summary>
/// "Vesper" - the player's original Stand, built entirely from primitives.
///
/// Controls (Quest 3S):
///   Summon / dismiss : hold BOTH grips and raise both fists above your head.
///   Punch            : swing a controller. The Stand's fists extend past your hands.
///   Barrage          : swing fast and keep swinging - hits land rapid-fire.
///   Time Warp        : press X (left primary button) - enemies slow to a crawl for a few seconds.
/// </summary>
public class StandController : MonoBehaviour
{
    public Transform leftHand;
    public Transform rightHand;

    [Header("Energy")]
    public float maxEnergy = 100f;
    public float summonDrainPerSecond = 2f;
    public float barrageDrainPerHit = 0.35f;
    public float energyRegenPerSecond = 8f;
    public float timeWarpCost = 30f;

    [Header("Combat")]
    public float punchSpeedThreshold = 1.6f;
    public float hitInterval = 0.06f;
    public float hitRadius = 0.5f;
    public float baseDamage = 1.2f;

    public bool Summoned { get; private set; }
    public float Energy { get; private set; }
    public float TimeWarpRemaining { get; private set; }
    public float TimeWarpCooldown { get; private set; }

    Transform cam;
    GameObject standRoot;
    Transform standLeftFist, standRightFist;
    Renderer[] standRenderers;
    InputDevice leftDev, rightDev;
    float summonCooldown;
    float hitTimerL, hitTimerR;
    Vector3 lastPosL, lastPosR;
    float comboCount, comboDecay;
    public int Combo => Mathf.RoundToInt(comboCount);

    void Start()
    {
        cam = Camera.main.transform;
        Energy = maxEnergy;
        BuildStand();
        standRoot.SetActive(false);
        if (leftHand != null) lastPosL = leftHand.position;
        if (rightHand != null) lastPosR = rightHand.position;
    }

    void Update()
    {
        if (!leftDev.isValid) leftDev = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
        if (!rightDev.isValid) rightDev = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
        if (leftHand == null || rightHand == null) return;

        summonCooldown -= Time.deltaTime;
        TimeWarpCooldown = Mathf.Max(0f, TimeWarpCooldown - Time.deltaTime);
        comboDecay -= Time.deltaTime;
        if (comboDecay <= 0f) comboCount = 0f;

        HandleSummonGesture();
        HandleTimeWarp();

        if (Summoned)
        {
            Energy -= summonDrainPerSecond * Time.deltaTime;
            if (Energy <= 0f) { Energy = 0f; SetSummoned(false); }
            UpdateStandPose();
            HandleStrike(leftHand, standLeftFist, ref lastPosL, ref hitTimerL, leftDev);
            HandleStrike(rightHand, standRightFist, ref lastPosR, ref hitTimerR, rightDev);
        }
        else
        {
            Energy = Mathf.Min(maxEnergy, Energy + energyRegenPerSecond * Time.deltaTime);
            lastPosL = leftHand.position;
            lastPosR = rightHand.position;
        }
    }

    // ---------------- input ----------------

    void HandleSummonGesture()
    {
        if (summonCooldown > 0f) return;

        leftDev.TryGetFeatureValue(CommonUsages.gripButton, out bool lg);
        rightDev.TryGetFeatureValue(CommonUsages.gripButton, out bool rg);
        if (!(lg && rg)) return;

        float headY = cam.position.y;
        bool handsUp = leftHand.position.y > headY + 0.1f && rightHand.position.y > headY + 0.1f;
        if (!handsUp) return;

        if (!Summoned && Energy < 15f) return;
        SetSummoned(!Summoned);
        summonCooldown = 1.2f;
        Haptic(leftDev, 0.8f, 0.2f);
        Haptic(rightDev, 0.8f, 0.2f);
    }

    void HandleTimeWarp()
    {
        if (TimeWarpRemaining > 0f)
        {
            TimeWarpRemaining -= Time.deltaTime;
            if (TimeWarpRemaining <= 0f) TimeWarp.EnemyScale = 1f;
            return;
        }

        if (TimeWarpCooldown > 0f || Energy < timeWarpCost) return;

        leftDev.TryGetFeatureValue(CommonUsages.primaryButton, out bool x);
        if (x)
        {
            Energy -= timeWarpCost;
            TimeWarp.EnemyScale = 0.05f;
            TimeWarpRemaining = 4f;
            TimeWarpCooldown = 12f;
            Haptic(leftDev, 1f, 0.4f);
            Haptic(rightDev, 1f, 0.4f);
        }
    }

    // ---------------- stand ----------------

    void SetSummoned(bool on)
    {
        Summoned = on;
        standRoot.SetActive(on);
    }

    void UpdateStandPose()
    {
        // body hovers behind and slightly above the player, facing the same way
        Vector3 flatFwd = Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized;
        Vector3 bodyPos = cam.position - flatFwd * 0.7f + Vector3.up * 0.1f;
        standRoot.transform.position = Vector3.Lerp(standRoot.transform.position, bodyPos, 10f * Time.deltaTime);
        standRoot.transform.rotation = Quaternion.Slerp(standRoot.transform.rotation,
            Quaternion.LookRotation(flatFwd, Vector3.up), 8f * Time.deltaTime);

        // fists lead the hands by 0.45 m so the Stand's reach beats yours
        standLeftFist.position = leftHand.position + leftHand.forward * 0.45f;
        standRightFist.position = rightHand.position + rightHand.forward * 0.45f;
        standLeftFist.rotation = leftHand.rotation;
        standRightFist.rotation = rightHand.rotation;

        // gentle pulse
        float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 6f);
        foreach (var r in standRenderers)
            r.material.SetColor("_EmissionColor", new Color(0.6f, 0.2f, 1f) * (0.6f + pulse * 0.6f));
    }

    void HandleStrike(Transform hand, Transform fist, ref Vector3 lastPos, ref float timer, InputDevice dev)
    {
        Vector3 vel = (hand.position - lastPos) / Mathf.Max(Time.deltaTime, 0.0001f);
        lastPos = hand.position;
        float speed = vel.magnitude;

        timer -= Time.deltaTime;
        if (speed < punchSpeedThreshold || timer > 0f) return;
        timer = hitInterval;

        Vector3 center = fist.position + vel.normalized * 0.25f;
        var hits = Physics.OverlapSphere(center, hitRadius, ~0, QueryTriggerInteraction.Collide);
        bool landed = false;
        foreach (var h in hits)
        {
            var enemy = h.GetComponentInParent<Enemy>();
            if (enemy == null) continue;
            float dmg = baseDamage + Mathf.Min(speed, 8f) * 0.35f;
            if (enemy.Hit(dmg, cam.position))
            {
                landed = true;
                Energy = Mathf.Max(0f, Energy - barrageDrainPerHit);
                comboCount += 1f;
                comboDecay = 1.5f;
                SpawnImpact(center);
            }
        }
        if (landed) Haptic(dev, Mathf.Clamp01(speed / 6f), 0.05f);
    }

    void SpawnImpact(Vector3 pos)
    {
        var s = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        Destroy(s.GetComponent<Collider>());
        s.transform.position = pos;
        s.transform.localScale = Vector3.one * 0.18f;
        s.GetComponent<Renderer>().material.color = new Color(1f, 0.85f, 0.3f);
        Destroy(s, 0.08f);
    }

    static void Haptic(InputDevice dev, float amp, float dur)
    {
        if (dev.isValid) dev.SendHapticImpulse(0, amp, dur);
    }

    // ---------------- procedural model ----------------

    void BuildStand()
    {
        standRoot = new GameObject("Stand_Vesper");
        var rends = new System.Collections.Generic.List<Renderer>();
        Color aura = new Color(0.45f, 0.2f, 0.85f);

        rends.Add(Part(standRoot.transform, PrimitiveType.Capsule, new Vector3(0, 0.95f, 0), new Vector3(0.55f, 0.7f, 0.3f), aura));
        rends.Add(Part(standRoot.transform, PrimitiveType.Sphere, new Vector3(0, 1.8f, 0), Vector3.one * 0.32f, aura));
        rends.Add(Part(standRoot.transform, PrimitiveType.Cube, new Vector3(0, 1.35f, 0), new Vector3(0.95f, 0.18f, 0.28f), aura)); // shoulders
        rends.Add(Part(standRoot.transform, PrimitiveType.Cube, new Vector3(0, 1.82f, 0.14f), new Vector3(0.3f, 0.05f, 0.05f), new Color(1f, 0.8f, 0.2f))); // visor

        // fists are detached from the body and driven by the hands
        var lf = Part(null, PrimitiveType.Sphere, Vector3.zero, Vector3.one * 0.2f, aura);
        var rf = Part(null, PrimitiveType.Sphere, Vector3.zero, Vector3.one * 0.2f, aura);
        lf.name = "Stand_FistL"; rf.name = "Stand_FistR";
        lf.transform.SetParent(standRoot.transform, true);
        rf.transform.SetParent(standRoot.transform, true);
        standLeftFist = lf.transform;
        standRightFist = rf.transform;
        rends.Add(lf); rends.Add(rf);

        standRenderers = rends.ToArray();
        foreach (var r in standRenderers) r.material.EnableKeyword("_EMISSION");
    }

    static Renderer Part(Transform parent, PrimitiveType type, Vector3 localPos, Vector3 scale, Color color)
    {
        var g = GameObject.CreatePrimitive(type);
        Destroy(g.GetComponent<Collider>());
        if (parent != null) g.transform.SetParent(parent, false);
        g.transform.localPosition = localPos;
        g.transform.localScale = scale;
        var r = g.GetComponent<Renderer>();
        r.material.color = color;
        return r;
    }
}
