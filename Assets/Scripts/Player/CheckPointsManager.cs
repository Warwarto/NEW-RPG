using System.Collections.Generic;
using UnityEngine;

public class CheckPointsManager : MonoBehaviour, iSaveable
{
    private string[] lastCheckPoint = new string[2];
    public Dictionary<string, string> activeCheckPoints { get; private set; } = new Dictionary<string, string>();

    [SerializeField] private List<GameObject> teleportButtons;


    private void Start()
    {
        foreach (var button in teleportButtons)
        {
            button.gameObject.SetActive(activeCheckPoints.ContainsKey(button.name));
        }
    }

    public void SetLastCheckPoint(Object_CheckPoint checkPoint) => lastCheckPoint = checkPoint.GetCheckPointInf();

    public void AddActiveCheckPoint(Object_CheckPoint checkPoint)
    {
        string checkPointID = checkPoint.GetCheckPointInf()[0];
        string sence = checkPoint.GetCheckPointInf()[1];
        if (activeCheckPoints.ContainsKey(checkPointID)) return;
        activeCheckPoints[checkPointID] = sence;
    }

    public void TeleportPlayerTo(string checkPointID)
    {
        if (activeCheckPoints.ContainsKey(checkPointID))
        {
            lastCheckPoint[0] = checkPointID;
            lastCheckPoint[1] = activeCheckPoints[checkPointID];
            ResetPlayerPosition();
        }
    }

    public void ResetPlayerPosition()
    {
        if (lastCheckPoint[1] != null)
            GameManager.instance.ChangSceneByCheck(lastCheckPoint[1]);
    }

    public void SaveData(ref GameData data)
    {
        data.lastCheckPoint = lastCheckPoint;

        data.activeCheckPoints.Clear();

        foreach (var point in activeCheckPoints)
            data.activeCheckPoints[point.Key] = point.Value;
    }

    public void LoadData(GameData data)
    {
        lastCheckPoint = data.lastCheckPoint;

        foreach (var point in data.activeCheckPoints)
            activeCheckPoints[point.Key] = point.Value;
    }
}
