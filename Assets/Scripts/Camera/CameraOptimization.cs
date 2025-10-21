using System.Collections;
using UnityEngine;

public class CameraOptimization : MonoBehaviour
{
    [Header("FLip Rotation Stats")]
    [SerializeField] private float flipYRotationTime = .5f;

    private Coroutine turnCoroutine;
    private Player player;
    private bool isFacingRight;

    private void Awake()
    {
        player = Player.instance;
        isFacingRight = player.facingRight;
        transform.position = player.transform.position;
    }

    private void Update()
    {
        transform.position = player.transform.position;
    }

    public void CallTurn()
    {
        turnCoroutine = StartCoroutine(FlipYLerp());
    }

    private IEnumerator FlipYLerp()
    {
        float startRotation = transform.localEulerAngles.y;
        float endRotationAmount = DetermineEndRotation();
        float yRotation = 0f;

        float elapsedTime = 0f;
        while (elapsedTime < flipYRotationTime)
        {
            elapsedTime += Time.deltaTime;

            yRotation = Mathf.Lerp(startRotation, endRotationAmount, elapsedTime / flipYRotationTime);
            transform.rotation = Quaternion.Euler(0f, yRotation, 0f);

            yield return null;
        }
    }

    private float DetermineEndRotation()
    {
        isFacingRight = !isFacingRight;
        if (isFacingRight)
            return 180f;
        else
            return 0f;
    }
}
