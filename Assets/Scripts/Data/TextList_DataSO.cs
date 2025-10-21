using System.Linq;
using UnityEditor;
using UnityEngine;

[CreateAssetMenu(menuName = "Language/Text List", fileName = "List of texts - ")]
public class TextList_DataSO : ScriptableObject
{
    public Language_DataSO[] textList;

#if UNITY_EDITOR
    [ContextMenu("Auto-fill with all Language_DataSO")]
    public void CollectItemsData()
    {
        string[] guids = AssetDatabase.FindAssets("t:Language_DataSO");

        textList = guids.Select(guid => AssetDatabase.LoadAssetAtPath<Language_DataSO>(AssetDatabase.GUIDToAssetPath(guid)))
            .Where(text => text != null).ToArray();

        EditorUtility.SetDirty(this);
        AssetDatabase.SaveAssets();
    }
#endif
}
