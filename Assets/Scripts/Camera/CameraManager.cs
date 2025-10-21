using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    public static CameraManager instance;

    public CinemachineCamera defaultCamera;

    [Header("Controls for lerping the Y Damping during player jump/fall")]
    [SerializeField] private float fallPanAmount = 0.25f;
    [SerializeField] private float fallYPanTime = 0.35f;
    public float fallSpeedYDampingChangeThreshold = -5f;

    public bool isLerpingYDamping { get; private set; }
    public bool lerpedFromPlayerFalling { get; set; }

    private CinemachineCamera currentCamera;
    private CinemachinePositionComposer positionComposer;

    private Coroutine resetPositionCoroutine;
    private Coroutine lerpYPanCoroutine;
    private float normYPanAmount;
    private Vector3 oriDamping;

    private void Awake()
    {
        if (instance == null)
            instance = this;

        SwapCamera(defaultCamera);
        normYPanAmount = positionComposer.Damping.y;
    }

    public void SwapCamera(CinemachineCamera cinemachineCamera)
    {
        currentCamera = cinemachineCamera;
        positionComposer = cinemachineCamera.GetComponent<CinemachinePositionComposer>();
    }

    public void LerpYDamping(bool isPlayerFalling)
    {
        if (lerpYPanCoroutine != null)
            StopCoroutine(lerpYPanCoroutine);
        lerpYPanCoroutine = StartCoroutine(LerpYAction(isPlayerFalling));
    }
    private IEnumerator LerpYAction(bool isPlayerFalling)
    {
        isLerpingYDamping = true;
        float startDampAmount = positionComposer.Damping.y;
        float endDampAmount;

        if (isPlayerFalling)
        {
            endDampAmount = fallPanAmount;
            lerpedFromPlayerFalling = true;
        }
        else
            endDampAmount = normYPanAmount;

        float elapsedTime = 0f;

        while (elapsedTime < fallYPanTime)
        {
            elapsedTime += Time.deltaTime;

            float lerpedPanAmount = Mathf.Lerp(startDampAmount, endDampAmount, (elapsedTime / fallYPanTime));
            positionComposer.Damping.y = lerpedPanAmount;

            yield return null;
        }
        isLerpingYDamping = false;
    }
}