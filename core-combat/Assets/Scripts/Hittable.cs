using UnityEngine;
using UnityEngine.Events;

/// Put this on any enemy or dummy. Needs a Rigidbody and a Collider.
/// Handles health, knockback, and freezing during time stop.
[RequireComponent(typeof(Rigidbody))]
public class Hittable : MonoBehaviour, IHittable
{
    public float maxHealth = 100f;
    public float health;
    public float knockbackMultiplier = 1f;

    public UnityEvent onHit;
    public UnityEvent onDeath;

    public bool IsDead => health <= 0f;
    public bool IsFrozen { get; private set; }

    Rigidbody rb;
    Animator anim;
    Vector3 savedVelocity, savedAngular;
    Vector3 pendingImpulse;
    float pendingDamage;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        anim = GetComponentInChildren<Animator>();
        health = maxHealth;
    }

    void OnEnable() { TimeStopManager.Register(this); }
    void OnDisable() { TimeStopManager.Unregister(this); }

    public void TakeHit(float damage, Vector3 direction, float force, Vector3 point)
    {
        if (IsDead) return;

        Vector3 impulse = direction.normalized * force * knockbackMultiplier;

        // During time stop, hits pile up and all land the moment time resumes.
        if (IsFrozen)
        {
            pendingImpulse += impulse;
            pendingDamage += damage;
            return;
        }

        ApplyHit(damage, impulse);
    }

    void ApplyHit(float damage, Vector3 impulse)
    {
        health -= damage;
        rb.AddForce(impulse, ForceMode.Impulse);
        onHit?.Invoke();
        if (health <= 0f) onDeath?.Invoke();
    }

    public void Freeze()
    {
        if (IsFrozen) return;
        IsFrozen = true;
        SaveVelocity();
        rb.isKinematic = true;
        if (anim != null) anim.speed = 0f;
    }

    public void Unfreeze()
    {
        if (!IsFrozen) return;
        IsFrozen = false;
        rb.isKinematic = false;
        LoadVelocity();
        if (anim != null) anim.speed = 1f;

        if (pendingDamage > 0f || pendingImpulse != Vector3.zero)
        {
            ApplyHit(pendingDamage, pendingImpulse);
            pendingDamage = 0f;
            pendingImpulse = Vector3.zero;
        }
    }

    public void ResetHealth()
    {
        health = maxHealth;
        pendingDamage = 0f;
        pendingImpulse = Vector3.zero;
    }

    void SaveVelocity()
    {
#if UNITY_6000_0_OR_NEWER
        savedVelocity = rb.linearVelocity;
#else
        savedVelocity = rb.velocity;
#endif
        savedAngular = rb.angularVelocity;
    }

    void LoadVelocity()
    {
#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = savedVelocity;
#else
        rb.velocity = savedVelocity;
#endif
        rb.angularVelocity = savedAngular;
    }
}
