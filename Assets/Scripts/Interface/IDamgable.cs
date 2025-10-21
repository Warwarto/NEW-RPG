using UnityEngine;

public interface IDamgable
{
    public bool TakeDamage(float physicalDamage, float elementalDamage, ElementType element, Transform damageDealer);
}
    

