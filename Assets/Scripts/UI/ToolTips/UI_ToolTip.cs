using UnityEngine;

public class UI_ToolTip : MonoBehaviour
{
    private RectTransform rect;
    private Vector2 offset;

    protected virtual void Awake()
    {
        rect = GetComponent<RectTransform>();
    }

    protected virtual void Start()
    {

    }

    public virtual void ShowToolTip(bool show, RectTransform targetRect)
    {
        if (rect == null) return;

        if (show == false)
        {
            rect.position = new Vector2(9999, 9999);
            return;
        }

        UpdatePosition(targetRect);
    }

    private void UpdatePosition(RectTransform targetRect)
    {
        offset = CalculateOffset(targetRect);

        float screenCenterX = Screen.width / 2;
        float screenCenterY = Screen.height / 2;

        Vector2 targetPosition = targetRect.position;

        float topY = targetPosition.y + rect.rect.height / 2;
        float bottomY = targetPosition.y - rect.rect.height / 2;

        float screenTop = Screen.height;
        float screenBottom = 0;

        targetPosition.x = targetPosition.x > screenCenterX ? targetPosition.x - offset.x : targetPosition.x + offset.x;
        if (topY > screenTop || bottomY < screenBottom)
            targetPosition.y = targetPosition.y > screenCenterY ? targetPosition.y - offset.y : targetPosition.y + offset.y;

        rect.position = targetPosition;
    }

    private Vector2 CalculateOffset(RectTransform targerRect)
    {
        offset.x = (targerRect.rect.width + rect.rect.width) / 2;
        offset.y = (targerRect.rect.height + rect.rect.height) / 2;
        return offset;
    }

    protected string GetColoredText(string color, string text)
    {
        return $"<color={color}>{text} </color>";
    }
}
