using System.Collections.Generic;
using UnityEngine;

/// <summary>Forward-offset melee hit volume; deduplicates enemies with multiple colliders.</summary>
public class PlayerAttack : MonoBehaviour
{
    [Min(1)] public int attackDamage = 25;
    [Min(0.1f)] public float attackRange = 1.5f;
    [Min(0f)] public float attackForwardOffset = 1f;
    public LayerMask enemyLayers = ~0;
    [Min(0.01f)] public float attackRate = 1f;

    private float nextAttackTime;
    private readonly HashSet<Health> targetsHit = new HashSet<Health>();

    private void Update()
    {
        if (Time.time >= nextAttackTime && GameInput.AttackPressed)
        {
            Attack();
            nextAttackTime = Time.time + 1f / Mathf.Max(0.01f, attackRate);
        }
    }

    private Vector3 AttackCenter => transform.position + Vector3.up + transform.forward * attackForwardOffset;

    public void Attack()
    {
        targetsHit.Clear();
        Health self = GetComponent<Health>();
        Collider[] colliders = Physics.OverlapSphere(AttackCenter, attackRange, enemyLayers, QueryTriggerInteraction.Ignore);
        foreach (Collider colliderHit in colliders)
        {
            Health health = colliderHit.GetComponentInParent<Health>();
            if (health != null && health != self && !health.IsDead && targetsHit.Add(health))
                health.TakeDamage(attackDamage);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(AttackCenter, attackRange);
    }
}
