using UnityEngine;

/// <summary>Simple prototype pursuit AI; no navigation mesh needed for the flat demo arena.</summary>
public class EnemyController : MonoBehaviour
{
    public Transform target;
    [Min(0f)] public float moveSpeed = 3f;
    [Min(0f)] public float detectionRange = 10f;
    [Min(0f)] public float attackRange = 1.5f;
    [Min(0)] public int attackDamage = 10;
    [Min(0.01f)] public float attackCooldown = 1f;

    private float nextAttackTime;
    private Health ownHealth;
    private Health targetHealth;

    private void Awake()
    {
        ownHealth = GetComponent<Health>();
    }

    private void Update()
    {
        if (target == null || (ownHealth != null && ownHealth.IsDead)) return;
        if (targetHealth == null) targetHealth = target.GetComponentInParent<Health>();
        if (targetHealth != null && targetHealth.IsDead) return;

        Vector3 displacement = target.position - transform.position;
        displacement.y = 0f;
        float distance = displacement.magnitude;

        if (distance <= attackRange)
        {
            if (Time.time >= nextAttackTime)
            {
                if (targetHealth != null) targetHealth.TakeDamage(attackDamage);
                nextAttackTime = Time.time + Mathf.Max(0.01f, attackCooldown);
            }
        }
        else if (distance <= detectionRange && distance > 0.01f)
        {
            Vector3 direction = displacement / distance;
            transform.position += direction * Mathf.Min(moveSpeed * Time.deltaTime, distance - attackRange);
            Quaternion desiredRotation = Quaternion.LookRotation(direction, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, desiredRotation, 360f * Time.deltaTime);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
