using System;
using System.Collections.Generic;
using UnityEngine;

public class Entity_Combat : MonoBehaviour
{
    public event Action<float> OnDoingPhysicalDamage;

    protected Entity_VFX vfx;
    protected Entity_SFX sfx;
    protected Entity_Stats stats;

    public DamageScaleData basicAttackScale;
    [Header("Target detection")]
    [SerializeField] private PolygonCollider2D[] attackColliders;
    [SerializeField] private LayerMask whatIsTarget;

    protected virtual void Awake()
    {
        vfx = GetComponent<Entity_VFX>();
        sfx = GetComponent<Entity_SFX>();
        stats = GetComponent<Entity_Stats>();
    }

    protected virtual void Update()
    {

    }

    public virtual void PerformAttack(out bool targetGotHit)
    {
        targetGotHit = false;
        foreach (var target in GetDetectedColliders())
        {
            IDamgable damagable = target.GetComponent<IDamgable>();

            if (damagable == null)
                continue;

            AttackData attackData = stats.GetAttackData(basicAttackScale);
            Entity_statusHandler statusHandler = target.GetComponent<Entity_statusHandler>();

            float physicalDamage = attackData.physicalDamage;
            float elementalDamage = attackData.elementDamage;
            ElementType element = attackData.element;

            targetGotHit = damagable.TakeDamage(physicalDamage, elementalDamage, element, transform);

            if (element != ElementType.None)
                statusHandler.ApplyStatusEffect(element, attackData.effectData);

            if (targetGotHit)
            {
                OnDoingPhysicalDamage?.Invoke(physicalDamage);
                vfx.CreateOnHitVFX(target.transform, attackData.isCrit, element);
            }
        }

    }

    protected List<Collider2D> GetDetectedColliders()
    {
        List<Collider2D> allDetectedColliders = new();

        ContactFilter2D contact = new() { useLayerMask = true, layerMask = whatIsTarget, useTriggers = true };

        foreach (var collider in attackColliders)
        {
            if (collider.enabled == false) continue;
            List<Collider2D> detectedColliders = new();

            Physics2D.GetContacts(collider, contact, detectedColliders);

            foreach (var contactCollider in detectedColliders)
            {
                allDetectedColliders.Add(contactCollider);
            }
        }
        return allDetectedColliders;
    }
}
