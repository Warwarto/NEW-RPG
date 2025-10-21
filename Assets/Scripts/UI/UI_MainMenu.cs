using UnityEngine;

public class UI_MainMenu : MonoBehaviour
{
    private void Start()
    {
        transform.root.GetComponentInChildren<UI_Options>(true).LoadParameter();

        transform.root.GetComponentInChildren<UI_FadeScreen>().FadeInScene(2f, .1f);
        AudioManager.instance.StartBGM("BGM_mainMenu");
    }

    public void EnterGame()
    {
        GameManager.instance.EnterGame();
    }

    public void NewGame()
    {
        SaveManager.instance.DeleteSaveData();

        EnterGame();
    }

    public void QuitGame()
    {
        SaveManager.instance.GetGameData().isChangeSceneByCheck = true;
        Application.Quit();
    }
}
