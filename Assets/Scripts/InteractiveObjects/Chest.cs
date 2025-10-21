using UnityEngine;

public class Chest : MonoBehaviour, IDamgable,iSaveable
{
    private Rigidbody2D rb => GetComponent<Rigidbody2D>();
    private Animator anim => GetComponentInChildren<Animator>();
    private Entity_VFX vfx => GetComponent<Entity_VFX>();
    private Entity_DropManager dropManager => GetComponent<Entity_DropManager>();

    [Header("Open Details")]
    [SerializeField] private Vector2 knockback;
    [SerializeField] private float rotateVelocity = 100;

    private bool chestOpen = false;

    public bool TakeDamage(float physicalDamage, float elementalDamage, ElementType element, Transform damageDealer)
    {
        vfx.PlayeOnDamageVFX();

        anim.SetBool("chestOpen", true);

        rb.linearVelocity = knockback;

        rb.angularVelocity = rotateVelocity;
        
        if (!chestOpen)
        {
            chestOpen = true;
            dropManager.DropItems(transform);
        }

        return true;
    }

    public void SaveData(ref GameData data)
    {
        data.chestOpen = chestOpen;
    }

    public void LoadData(GameData data)
    {
        chestOpen = data.chestOpen;       
        if(chestOpen) anim.SetBool("chestOpen", true);
    }
}
