using UnityEngine;

public class KnockbackHazard : MonoBehaviour
{
    [Header("Knockback Settings")]
    [SerializeField] private float pushForce = 12f;
    [SerializeField] private float upwardForce = 4f;
    [SerializeField] private float stunDuration = 0.35f;
    [SerializeField] private float hitCooldown = 0.25f;

    private float lastHitTime = -10f;

    private void OnCollisionEnter(Collision collision)
    {
        Vector3 pushDir = collision.contactCount > 0
            ? (collision.transform.position - collision.GetContact(0).point)
            : (collision.transform.position - transform.position);

        TryKnockback(collision.collider, pushDir);
    }

    private void OnTriggerEnter(Collider other)
    {
        Vector3 dir = other.transform.position - transform.position;
        TryKnockback(other, dir);
    }

    private void TryKnockback(Collider target, Vector3 rawDirection)
    {
        if (Time.time - lastHitTime < hitCooldown)
            return;

        PlayerController player = target.GetComponentInParent<PlayerController>();
        if (player == null)
            return;

        lastHitTime = Time.time;

        Vector3 flatDir = new Vector3(rawDirection.x, 0f, rawDirection.z);
        if (flatDir.sqrMagnitude < 0.001f)
        {
            flatDir = player.transform.position - transform.position;
            flatDir.y = 0f;
        }

        if (flatDir.sqrMagnitude < 0.001f)
            flatDir = Vector3.forward;

        flatDir.Normalize();

        Vector3 knockVelocity = flatDir * pushForce + Vector3.up * upwardForce;
        player.ApplyKnockback(knockVelocity, stunDuration);
    }
}
