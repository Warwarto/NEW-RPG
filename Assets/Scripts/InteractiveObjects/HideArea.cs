using UnityEngine;
using UnityEngine.Tilemaps;

public class HideArea : MonoBehaviour
{
    private TilemapRenderer hideArea;
    private Collider2D col;

    private void Awake()
    {
        hideArea = GetComponent<TilemapRenderer>();
        col = GetComponent<Collider2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
            hideArea.enabled = false;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
            hideArea.enabled = true;
    }
}
