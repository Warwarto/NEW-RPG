using UnityEditor;
using UnityEngine;

public enum RewardType { Merchant, Blacmisth, None };

[CreateAssetMenu(menuName = "RPG Setup/Quest Data/New Quest", fileName = "Quest - ")]
public class Quest_DataSO : ScriptableObject
{
    public string questSaveID;

    [Space]
    public string questName;
    [TextArea] public string description;
    [TextArea] public string questGoal;

    public string questTargetID;
    public int requiredAmount;

    [Header("Reward")]
    public RewardType rewardType;
    public Inventory_Item[] rewardItems;

    private void OnValidate()
    {
#if UNITY_EDITOR
        string path = AssetDatabase.GetAssetPath(this);
        questSaveID = AssetDatabase.AssetPathToGUID(path);
#endif 
    }
}
