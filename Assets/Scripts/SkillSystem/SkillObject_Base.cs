using UnityEngine;

public class SkillObject_Base : MonoBehaviour
{
    [SerializeField] private GameObject onHitVfx;
    [Space]
    [Header("Circle")]
    [SerializeField] protected LayerMask whatIsTarget;
    [SerializeField] protected Transform targetCheck_Circle;
    [SerializeField] protected float checkRadius = 1;
    [Header("Rectangle")]
    [SerializeField] protected Transform targetCheck_Rectangle;
    [SerializeField] protected Vector3 checkSize;


    protected Rigidbody2D rb;
    protected Animator anim;
    protected Entity_Stats playerStats;
    protected DamageScaleData damageScaleData;

    protected ElementType usedElement;
    protected bool targetGotHit;

    protected Transform lastTarget;

    protected virtual void Awake()
    {
        anim = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    protected void DamageEnemiesInCircle(Transform damageDealer, Transform center, float radius)
    {
        foreach (var target in GetEnemiesInCircle(center, radius))
        {
            bool flowControl = DamageInArea(damageDealer, target);
            if (!flowControl) continue;
        }
    }

    protected bool DamageEnemiesInCircle(Transform damageDealer, float radius)
    {
        bool targetGotHitted = false;

        foreach (var target in GetEnemiesInCircle(damageDealer, radius))
        {
            bool hit = DamageInArea(damageDealer, target);
            if (!hit) continue;
            targetGotHitted = true;
        }

        return targetGotHitted;
    }

    protected void DamageEnemiesInRectangele(Transform damageDealer, Transform center, Vector3 size)
    {
        foreach (var target in GetEnemiesInRectangle(center, size))
        {
            bool flowControl = DamageInArea(damageDealer, target);
            if (!flowControl) continue;
        }
    }

    protected void DamageEnemiesInRectangele(Transform damageDealer, Vector3 size)
    {
        foreach (var target in GetEnemiesInRectangle(damageDealer, size))
        {
            bool flowControl = DamageInArea(damageDealer, target);
            if (!flowControl) continue;
        }
    }

    private bool DamageInArea(Transform damageDealer, Collider2D target)
    {
        IDamgable damgable = target.GetComponent<IDamgable>();

        if (damgable == null) return false;

        AttackData attackData = playerStats.GetAttackData(damageScaleData);
        Entity_statusHandler statusHandler = target.GetComponent<Entity_statusHandler>();

        float physicalDamage = attackData.physicalDamage;
        float elementalDamage = attackData.elementDamage;
        ElementType element = attackData.element;

        targetGotHit = damgable.TakeDamage(physicalDamage, elementalDamage, element, damageDealer);

        if (element != ElementType.None)
            target.GetComponent<Entity_statusHandler>().ApplyStatusEffect(element, attackData.effectData);

        if (targetGotHit)
        {
            lastTarget = target.transform;
            Instantiate(onHitVfx, target.transform.position, Quaternion.identity);
        }

        usedElement = element;
        return true;
    }

    protected Transform FindClosestTarget()
    {
        Transform target = null;

        float closestDistance = Mathf.Infinity;

        foreach (var enemy in GetEnemiesInCircle(transform, 10))
        {
            float distance = Vector2.Distance(transform.position, enemy.transform.position);
            if (distance < closestDistance)
            {
                target = enemy.transform;
                closestDistance = distance;
            }
        }
        return target;
    }

    protected Collider2D[] GetEnemiesInRectangle(Transform transform, Vector2 size)
    {
        return Physics2D.OverlapBoxAll(transform.position, size, 0, whatIsTarget);
    }

    protected Collider2D[] GetEnemiesInCircle(Transform transform, float radius)
    {
        return Physics2D.OverlapCircleAll(transform.position, radius, whatIsTarget);
    }

    protected virtual void OnDrawGizmos()
    {
        if (targetCheck_Circle != null)
            Gizmos.DrawWireSphere(targetCheck_Circle.position, checkRadius);

        if (targetCheck_Rectangle != null)
            Gizmos.DrawCube(targetCheck_Rectangle.position, checkSize);
    }
}
