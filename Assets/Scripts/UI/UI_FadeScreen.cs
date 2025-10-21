using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UI_FadeScreen : MonoBehaviour
{
    private Image fadeImage;
    public Coroutine fadeEffectCo { get; private set; }

    private void Awake()
    {
        fadeImage = GetComponent<Image>();
        fadeImage.color = new Color(fadeImage.color.r, fadeImage.color.g, fadeImage.color.b, 1);
    }

    public void FadeInScene(float duration = .5f,float longerBlack = 0f)
    {
        fadeImage.color = new Color(fadeImage.color.r, fadeImage.color.g, fadeImage.color.b, 1);
        FadeEffect(0f, duration,longerBlack);
    }
    public void FadeOutScene(float duration = .5f)
    {
        fadeImage.color = new Color(fadeImage.color.r, fadeImage.color.g, fadeImage.color.b, 0);
        FadeEffect(1f, duration);
    }

    private void FadeEffect(float targetAlpha, float duration, float longerBlack = 0f)
    {
        if (fadeEffectCo != null)
            StopCoroutine(fadeEffectCo);
        fadeEffectCo = StartCoroutine(FadeEffectCo(targetAlpha, duration, longerBlack));
    }

    private IEnumerator FadeEffectCo(float targetAlpha, float duration, float longerBlack = 0f)
    {
        float startAlpha = fadeImage.color.a;
        float time = 0f;

        while (time < longerBlack)
        {
            time += Time.unscaledDeltaTime;
            yield return null;
        }

        while (time < duration)
        {
            time += Time.unscaledDeltaTime;

            var color = fadeImage.color;
            color.a = Mathf.Lerp(startAlpha, targetAlpha, (time-longerBlack) / (duration-longerBlack));

            fadeImage.color = color;
            yield return null;
        }

        fadeImage.color = new Color(fadeImage.color.r, fadeImage.color.g, fadeImage.color.b, fadeImage.color.a);
    }
}
