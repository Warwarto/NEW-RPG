using System.Linq;
using UnityEditor;
using UnityEngine;

[CreateAssetMenu(menuName = "RPG Setup/Quest Data/Quest Database", fileName = "QUEST DATABASE")]
public class Quest_DatabaseSO : ScriptableObject
{
    public Quest_DataSO[] allQuests;

    public Quest_DataSO GetQuestByID(string id)
    {
        return allQuests.FirstOrDefault(quest => quest != null & quest.questSaveID == id);
    }

#if UNITY_EDITOR
    [ContextMenu("Auto-fill with all Quest_DataSO")]
    public void CollectItemsData()
    {
        string[] guids = AssetDatabase.FindAssets("t:Quest_DataSO");

        allQuests = guids.Select(guid => AssetDatabase.LoadAssetAtPath<Quest_DataSO>(AssetDatabase.GUIDToAssetPath(guid)))
            .Where(quest => quest != null).ToArray();

        EditorUtility.SetDirty(this);
        AssetDatabase.SaveAssets();
    }
#endif
}
