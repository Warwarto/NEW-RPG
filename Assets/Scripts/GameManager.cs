using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour, iSaveable
{
    public static GameManager instance;
    private string defaulScene;
    private UI_FadeScreen fadeScreen;

    private bool dataLoaded;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        defaulScene = "Level_0";
    }

    public void EnterGame()
    {
        var lastCheckPoint = SaveManager.instance.GetGameData().lastCheckPoint;
        if (!string.IsNullOrEmpty(lastCheckPoint[1]))
            ChangSceneByCheck(lastCheckPoint[1]);
        else ChangSceneByCheck(defaulScene);
    }

    public void ChangSceneByCheck(string sceneName)
    {
        SaveManager.instance.GetGameData().isChangeSceneByCheck = true;
        SaveManager.instance.SaveGame();

        StartCoroutine(ChangeSceneByCheckCo(sceneName));
    }

    private IEnumerator ChangeSceneByCheckCo(string sceneName)
    {
        fadeScreen = FindFadeScreenUI();
        fadeScreen.FadeOutScene();

        yield return fadeScreen.fadeEffectCo;
        SceneManager.LoadScene(sceneName);
        yield return null;

        while (!dataLoaded)
            yield return null;

        fadeScreen = FindFadeScreenUI();
        fadeScreen.FadeInScene(1f, .3f);
    }

    public void ChangeSceneByWay(string sceneName, Vector2 wayPointPosition)
    {
        StartCoroutine(ChangeSceneByWayCo(sceneName, wayPointPosition));
    }

    private IEnumerator ChangeSceneByWayCo(string sceneName, Vector2 wayPointPosition)
    {
        fadeScreen = FindFadeScreenUI();
        fadeScreen.FadeOutScene();

        yield return fadeScreen.fadeEffectCo;
        SceneManager.LoadScene(sceneName);
        yield return null;

        while (!dataLoaded)
            yield return null;

        Vector3 position = GetWayPointPosition(wayPointPosition);

        if (position != Vector3.zero)
            Player.instance.TeleportPlayer(position);

        fadeScreen = FindFadeScreenUI();
        fadeScreen.FadeInScene(1f, .3f);
    }

    private UI_FadeScreen FindFadeScreenUI()
    {
        if (UI.instance != null) return UI.instance.fadeScreenUI;
        else return FindFirstObjectByType<UI_FadeScreen>();
    }

    private Vector3 GetWayPointPosition(Vector2 wayPointPosition)
    {
        var wayPoints = FindObjectsByType<Object_WayPoint>(FindObjectsSortMode.None);

        foreach (var wayPoint in wayPoints)
        {
            if (wayPoint.GetWayPointPosition() == wayPointPosition)
                return wayPoint.GetPlayerAppearPosition();
        }

        Debug.LogWarning("Can't find way point!");
        return Vector3.zero;
    }

    public void SaveData(ref GameData data)
    {
        dataLoaded = false;
    }

    public void LoadData(GameData data)
    {
        dataLoaded = true;
    }
}
