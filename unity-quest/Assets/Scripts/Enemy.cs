using UnityEngine;

/// <summary>
/// Procedural enemy ("Hollow Thug") and boss ("The Mirror Warden").
/// The boss is shielded from the front: you must strike it from behind,
/// so you have to move around it (or freeze it with Time Warp and slip past).
/// </summary>
public class Enemy : MonoBehaviour
{
    public bool isBoss;
    public float health = 30f;
    public float speed = 1.6f;
    public float attackRange = 1.1f;
    public float attackDamage = 8f;
    public float attackCooldown = 1.2f;
    public float knockbackScale = 1f;   // 1 = full knockback, 0 = immovable

    Renderer[] renderers;
    Color[] baseColors;
    float flash;
    float attackTimer;
    Transform target;
    bool dead;

    // knockback (m/s, decays over time) and hits queued during Time Stop
    Vector3 knockVel;
    float pendingDamage;
    Vector3 pendingKnock;

    public static int AliveCount;

    void Awake() { AliveCount++; }
    void OnDestroy() { AliveCount--; }
    void OnEnable() { TimeWarp.Resumed += ApplyPending; }
    void OnDisable() { TimeWarp.Resumed -= ApplyPending; }

    void Start()
    {
        target = Camera.main != null ? Camera.main.transform : null;
        renderers = GetComponentsInChildren<Renderer>();
        baseColors = new Color[renderers.Length];
        for (int i = 0; i < renderers.Length; i++) baseColors[i] = renderers[i].material.color;
    }

    void Update()
    {
        if (target == null) { if (Camera.main != null) target = Camera.main.transform; return; }

        float dt = Time.deltaTime * TimeWarp.EnemyScale;

        Vector3 toPlayer = target.position - transform.position;
        toPlayer.y = 0f;
        float dist = toPlayer.magnitude;

        if (dist > 0.01f)
        {
            float turnSpeed = isBoss ? 40f : 140f;
            Quaternion want = Quaternion.LookRotation(toPlayer.normalized, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, want, turnSpeed * dt);
        }

        // knockback slides the enemy away and decays; a hard hit staggers them (no chasing)
        if (knockVel.sqrMagnitude > 0.0001f)
        {
            transform.position += knockVel * dt;
            knockVel = Vector3.Lerp(knockVel, Vector3.zero, 6f * dt);
        }
        bool staggered = knockVel.sqrMagnitude > 1f;

        if (staggered)
        {
            // recovering from a hit
        }
        else if (dist > attackRange)
        {
            transform.position += transform.forward * speed * dt;
        }
        else
        {
            attackTimer -= dt;
            if (attackTimer <= 0f && PlayerHealth.Instance != null)
            {
                PlayerHealth.Instance.Damage(attackDamage);
                attackTimer = attackCooldown;
            }
        }

        // hit flash fades back to base colour
        if (flash > 0f)
        {
            flash -= Time.deltaTime * 4f;
            for (int i = 0; i < renderers.Length; i++)
                renderers[i].material.color = Color.Lerp(baseColors[i], Color.white, Mathf.Clamp01(flash));
        }
    }

    /// <summary>
    /// Returns true if the hit landed. knockback is a push speed in m/s away from the attacker.
    /// During a full Time Stop the hit is queued and lands when time resumes.
    /// </summary>
    public bool Hit(float damage, Vector3 attackerPos, float knockback = 0f)
    {
        if (dead) return false;

        if (isBoss)
        {
            Vector3 toAttacker = (attackerPos - transform.position).normalized;
            // attacker in front of the boss -> blocked by the mirror shield
            if (Vector3.Dot(transform.forward, toAttacker) > 0.2f)
            {
                flash = 0.3f;
                return false;
            }
        }

        Vector3 away = transform.position - attackerPos;
        away.y = 0f;
        Vector3 push = away.sqrMagnitude > 0.0001f ? away.normalized * knockback * knockbackScale : Vector3.zero;

        flash = 1f;

        if (TimeWarp.Frozen)
        {
            pendingDamage += damage;
            pendingKnock += push;
            return true;
        }

        knockVel += push;
        health -= damage;
        if (health <= 0f) Die();
        return true;
    }

    /// <summary>Time Stop ended: every queued hit lands at once.</summary>
    void ApplyPending()
    {
        if (dead || (pendingDamage <= 0f && pendingKnock == Vector3.zero)) return;
        health -= pendingDamage;
        knockVel += pendingKnock;
        pendingDamage = 0f;
        pendingKnock = Vector3.zero;
        flash = 1f;
        if (health <= 0f) Die();
    }

    void Die()
    {
        if (dead) return;
        dead = true;
        // little burst of cubes
        for (int i = 0; i < 8; i++)
        {
            var c = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(c.GetComponent<Collider>());
            c.transform.position = transform.position + Vector3.up + Random.insideUnitSphere * 0.3f;
            c.transform.localScale = Vector3.one * 0.12f;
            c.GetComponent<Renderer>().material.color = new Color(0.6f, 0.2f, 0.9f);
            var rb = c.AddComponent<Rigidbody>();
            rb.AddExplosionForce(250f, transform.position, 2f);
            Destroy(c, 1.5f);
        }
        Destroy(gameObject);
    }

    // ---------- procedural builders ----------

    public static Enemy Spawn(Vector3 pos, bool boss)
    {
        var root = new GameObject(boss ? "MirrorWarden" : "HollowThug");
        root.transform.position = pos;

        Color body = boss ? new Color(0.75f, 0.8f, 0.9f) : new Color(0.25f, 0.2f, 0.3f);
        float s = boss ? 2f : 1f;

        Part(root.transform, PrimitiveType.Capsule, new Vector3(0, 1f * s, 0), new Vector3(0.6f, 0.8f, 0.6f) * s, body);
        Part(root.transform, PrimitiveType.Sphere, new Vector3(0, 1.95f * s, 0), Vector3.one * 0.4f * s, body * 1.2f);
        Part(root.transform, PrimitiveType.Cube, new Vector3(-0.45f * s, 1.2f * s, 0.15f * s), new Vector3(0.15f, 0.6f, 0.15f) * s, body);
        Part(root.transform, PrimitiveType.Cube, new Vector3(0.45f * s, 1.2f * s, 0.15f * s), new Vector3(0.15f, 0.6f, 0.15f) * s, body);

        if (boss)
        {
            // front mirror shield so the player can see which side is protected
            var shield = Part(root.transform, PrimitiveType.Cube, new Vector3(0, 1.3f * s, 0.55f * s), new Vector3(1.6f, 2.2f, 0.08f), new Color(0.5f, 0.9f, 1f, 1f));
            shield.GetComponent<Renderer>().material.SetFloat("_Metallic", 1f);
        }

        var col = root.AddComponent<CapsuleCollider>();
        col.center = new Vector3(0, 1f * s, 0);
        col.height = 2f * s;
        col.radius = 0.4f * s;
        col.isTrigger = true;

        var e = root.AddComponent<Enemy>();
        e.isBoss = boss;
        if (boss)
        {
            e.health = 250f;
            e.speed = 0.9f;
            e.attackDamage = 20f;
            e.attackRange = 2.2f;
            e.attackCooldown = 1.8f;
            e.knockbackScale = 0.25f;   // the Warden is heavy
        }
        return e;
    }

    static GameObject Part(Transform parent, PrimitiveType type, Vector3 localPos, Vector3 scale, Color color)
    {
        var g = GameObject.CreatePrimitive(type);
        Destroy(g.GetComponent<Collider>());
        g.transform.SetParent(parent, false);
        g.transform.localPosition = localPos;
        g.transform.localScale = scale;
        g.GetComponent<Renderer>().material.color = color;
        return g;
    }
}
