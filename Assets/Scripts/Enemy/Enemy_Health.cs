using UnityEngine;

public class Enemy_Health : Entity_Health
{
    private Enemy enemy => GetComponent<Enemy>();

    public override bool TakeDamage(float physicalDamage, float elementalDamage, ElementType element, Transform damageDealer)
    {
        bool wasHit = base.TakeDamage(physicalDamage, elementalDamage, element, damageDealer);

        if (enemy.target == null)
        {
            enemy.target = Physics2D.OverlapCircle(transform.position, 10f, enemy.whatIsPlayer).gameObject.transform;
        }

        //if (!enemy.stunned && damageDealer.gameObject.layer == LayerMask.NameToLayer("Player"))
        //    enemy.target = damageDealer;

        if (!wasHit) return false;

        enemy.sfx.PlaySFX("skeleton_damage");

        return true;
    }
}

