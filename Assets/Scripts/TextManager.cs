using TMPro;
using UnityEngine;

public class TextManager : MonoBehaviour
{
    private TextMeshProUGUI textArea;
    [SerializeField] Language_DataSO text;

    private void Awake()
    {
        textArea = GetComponent<TextMeshProUGUI>();
        UpdateTextArea();
        text.OnLanguageChange += UpdateTextArea;
    }

    public void UpdateTextArea()
    {
        text.SetTextUsed(textArea);
    }
}
