using System.Collections;
using UnityEngine;

/// Put on a Cube/Capsule that already has Hittable + Rigidbody + Collider.
/// Flashes red when hit, and resets itself after being "defeated".
[RequireComponent(typeof(Hittable))]
public class TrainingDummy : MonoBehaviour
{
    public Renderer body;
    public Color hitColor = Color.red;
    public float flashTime = 0.08f;
    public float respawnDelay = 3f;

    Hittable hittable;
    Color baseColor;
    Vector3 startPos;
    Quaternion startRot;
    Rigidbody rb;

    void Awake()
    {
        hittable = GetComponent<Hittable>();
        rb = GetComponent<Rigidbody>();
        if (body == null) body = GetComponentInChildren<Renderer>();
        baseColor = body.material.color;
        startPos = transform.position;
        startRot = transform.rotation;

        hittable.onHit.AddListener(() => StartCoroutine(Flash()));
        hittable.onDeath.AddListener(() => StartCoroutine(Respawn()));
    }

    IEnumerator Flash()
    {
        body.material.color = hitColor;
        yield return new WaitForSecondsRealtime(flashTime);
        body.material.color = baseColor;
    }

    IEnumerator Respawn()
    {
        yield return new WaitForSecondsRealtime(respawnDelay);
        rb.isKinematic = true;
        transform.SetPositionAndRotation(startPos, startRot);
        rb.isKinematic = false;
        hittable.ResetHealth();
    }
}
