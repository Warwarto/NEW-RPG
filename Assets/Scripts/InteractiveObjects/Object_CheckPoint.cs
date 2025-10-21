using System.Collections;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Object_CheckPoint : MonoBehaviour, iSaveable
{
    [SerializeField] private TextMeshPro tip;
    [SerializeField] private string checkPointID;
    [SerializeField] private CinemachineCamera targetCamera;

    private string scene;
    private Animator anim;

    private bool withinRange;
    private bool isRestting;
    private bool isActive;

    private Coroutine playerHealCo;

    private void OnValidate()
    {
        gameObject.name = "Object_CheckPoint - " + checkPointID;
    }

    private void Awake()
    {
        scene = SceneManager.GetActiveScene().name;
        anim = GetComponentInChildren<Animator>();

        withinRange = false;
        isRestting = false;
    }

    private void Start()
    {
        targetCamera.enabled = false;
        UI.instance.inputKeySet.onKeyChanged += SetTipText;
    }

    private void Update()
    {
        if (!isRestting && withinRange && Player.instance.moveInput.y > 0)
        {
            isRestting = true;
            SetTipText();

            PlayerHeal();

            targetCamera.enabled = true;
            CameraManager.instance.SwapCamera(targetCamera);

            if (isActive)
                CheckPointInterAction();
            else
                ActivateCheckPoint();
        }

        if (isRestting && Player.instance.moveInput.y < 0)
        {
            UI.instance.checkPointsManager.gameObject.SetActive(true);
        }
    }

    private void PlayerHeal()
    {
        if (playerHealCo != null) StopCoroutine(playerHealCo);

        playerHealCo = StartCoroutine(PlayerHealCo());
    }
    private IEnumerator PlayerHealCo()
    {
        for (int i = 0; i < 30; i++)
        {
            Player.instance.health.IncreaseHealth(0, .1f);
            yield return new WaitForSeconds(0.1f);
        }
    }

    private void SetTipText()
    {
        if (tip == null) return;
        if (isRestting)
            UI.instance.inputKeySet.SetValueID(UI.instance.input.Player.Movement, "Down", tip);
        else
            UI.instance.inputKeySet.SetValueID(UI.instance.input.Player.Movement, "Up", tip);
    }

    public string[] GetCheckPointInf()
    {
        string[] checkPointInf = new string[2];
        checkPointInf[0] = checkPointID;
        checkPointInf[1] = scene;
        return checkPointInf;
    }

    public void InitializeCheckPoint(bool active)
    {
        anim.SetBool("isActive", active);
        isActive = active;
    }

    private void ActivateCheckPoint()
    {
        InitializeCheckPoint(true);

        UI.instance.checkPointsManager.SetLastCheckPoint(this);

        UI.instance.checkPointsManager.AddActiveCheckPoint(this);
        isActive = true;

        SaveManager.instance.SaveGame();
    }

    private void CheckPointInterAction()
    {
        UI.instance.checkPointsManager.SetLastCheckPoint(this);

        SaveManager.instance.SaveGame();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            withinRange = true;
            tip.gameObject.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isRestting = false;
            SetTipText();

            withinRange = false;
            tip.gameObject.SetActive(false);

            if (targetCamera != null)
            {
                targetCamera.enabled = false;
                CameraManager.instance.SwapCamera(CameraManager.instance.defaultCamera);
            }
        }
    }

    public void SaveData(ref GameData data)
    {

    }

    public void LoadData(GameData data)
    {
        if (data.activeCheckPoints.ContainsKey(checkPointID))
            InitializeCheckPoint(true);

        if (checkPointID == data.lastCheckPoint[0] && data.isChangeSceneByCheck)
        {
            data.isChangeSceneByCheck = false;
            Player.instance.TeleportPlayer(transform.position);
        }
    }
}
