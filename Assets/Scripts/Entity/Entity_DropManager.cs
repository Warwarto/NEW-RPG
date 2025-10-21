using UnityEngine;

public class Entity_DropManager : MonoBehaviour
{
    [SerializeField] private GameObject[] itemDropPrefabs;
    [SerializeField] private Vector2 dropRandomRange;
    [SerializeField] private Vector2 dropPosition;

    public void DropItems(Transform transform)
    {
        if (itemDropPrefabs == null) return;

        Vector2 position = new Vector2(transform.position.x, transform.position.y) + dropPosition;

        foreach (var item in itemDropPrefabs)
        {
            GameObject newitem = Instantiate(item, position, Quaternion.identity);
            newitem.GetComponent<Object_ItemPickup>().SetupItemDrop(dropRandomRange);
        }

        itemDropPrefabs = null;
    }
}
