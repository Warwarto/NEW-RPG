using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[CreateAssetMenu(menuName = "Language/Language Data", fileName = "Language data - ")]
public class Language_DataSO : ScriptableObject
{
    private LanguageType languageUsed;
    public List<TextData> textsByType;
    public event Action OnLanguageChange;

    public void ChangeLanguageUsed(LanguageType type)
    {
        languageUsed = type;
        OnLanguageChange?.Invoke();
    }

    public void SetTextUsed(TextMeshProUGUI textUsed)
    {
        textUsed.font = GetTextUsed().fontAsset;
        textUsed.text = GetTextUsed().text;
    }

    public void SetTextUsed(TextMeshProUGUI textUsed, string color)
    {
        textUsed.font = GetTextUsed().fontAsset;
        textUsed.text = $"<color={color}>{GetTextUsed().text} </color>";
    }

    public TextData GetTextUsed(bool def = false)
    {
        if (def) return textsByType[0];

        foreach (var t in textsByType)
            if (t.languageType == languageUsed)
                return t;
        return null;
    }
}

[System.Serializable]
public class TextData
{
    public LanguageType languageType;
    public TMP_FontAsset fontAsset;

    [TextArea]
    public string text;
}

public enum LanguageType
{
    Chinese,
    English,
}