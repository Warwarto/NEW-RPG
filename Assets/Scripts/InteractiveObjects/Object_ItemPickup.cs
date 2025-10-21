using UnityEngine;

public class Object_ItemPickup : MonoBehaviour
{
    private SpriteRenderer sr;
    private Rigidbody2D rb;
    private CircleCollider2D circleCollider;

    [SerializeField] private Item_DataSO itemData;

    private Inventory_Item itemToAdd;
    private Inventory_Base inventory;

    private void Awake()
    {
        itemToAdd = new Inventory_Item(itemData);
        circleCollider = GetComponent<CircleCollider2D>();
        circleCollider.isTrigger = false;
    }

    private void OnValidate()
    {
        if (itemData == null) return;

        sr = GetComponent<SpriteRenderer>();
        sr.sprite = itemData.itemIcon;
        gameObject.name = "Object_ItemPickup - " + itemData.itemName;
    }

    public void SetupItemDrop(Vector2 velocityRange)
    {
        rb = GetComponent<Rigidbody2D>();

        rb.linearVelocity = new Vector2(Random.Range(-velocityRange.x, velocityRange.x), velocityRange.y);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground") && circleCollider.isTrigger == false)
        {
            circleCollider.isTrigger = true;
            rb.constraints = RigidbodyConstraints2D.FreezeAll;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        inventory = collision.GetComponent<Inventory_Base>();

        if (inventory == null) return;

        if (inventory.CanAddItem() || inventory.StackableItem(itemToAdd) != null)
        {
            Destroy(gameObject);
            inventory.AddItem(itemToAdd);

        }
    }
}
