using UnityEngine;

/// Anything a punch or Stand attack can damage.
public interface IHittable
{
    void TakeHit(float damage, Vector3 direction, float force, Vector3 point);
}
