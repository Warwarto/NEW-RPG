using UnityEngine;
using UnityEngine.SceneManagement;

public class Object_WayPoint : MonoBehaviour
{
    [SerializeField] private string transferToScene;
    [SerializeField] private Vector2 wayPointPosition;
    [SerializeField] private Transform playerAppearPosition;
    private bool canBeTriggered = true;

    public Vector2 GetWayPointPosition() => wayPointPosition;

    public Vector3 GetPlayerAppearPosition()=>playerAppearPosition.position;

    private void OnValidate()
    {
        gameObject.name = "Object_WayPoint - " + wayPointPosition.ToString() + " - " + transferToScene;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (canBeTriggered == false) return;

        SaveManager.instance.SaveGame();

        GameManager.instance.ChangeSceneByWay(transferToScene, wayPointPosition);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        canBeTriggered = true;
    }
}
