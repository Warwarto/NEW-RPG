using Unity.Cinemachine;
using UnityEngine;

public class CameraControlTrigger : MonoBehaviour
{
    [SerializeField] private CinemachineCamera targetCamera;

    private Collider2D col;

    private void Start()
    {
        targetCamera.enabled = false;
        col = GetComponent<Collider2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            targetCamera.enabled = true;
            CameraManager.instance.SwapCamera(targetCamera);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            targetCamera.enabled = false;
            CameraManager.instance.SwapCamera(CameraManager.instance.defaultCamera);
        }
    }
}
