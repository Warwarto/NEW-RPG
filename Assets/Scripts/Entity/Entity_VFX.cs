using System.Collections;
using UnityEngine;

public class Entity_VFX : MonoBehaviour
{
    private Entity entity;
    protected SpriteRenderer sr;

    [Header("On Damage VFX")]
    [SerializeField] private Material OnDamageMaterial;
    [SerializeField] private float onDamageVFXDuration = .2f;
    private Material originalMaterial;
    private Coroutine onDamageVFXCoroutine;

    [Header("On Doing Damage VFX")]
    [SerializeField] private Color hitVFXColor = Color.white;
    [SerializeField] private GameObject hitVFX;
    [SerializeField] private GameObject critHitVFX;

    [Header("Element Colors")]
    [SerializeField] private Color chillVFX = new Color(108 / 255f, 178 / 266f, 1f, 1f);
    [SerializeField] private Color burnVFX = new Color(1f, 66 / 255f, 0f, 1f);
    [SerializeField] private Color shockVFX = new Color(1f, 248 / 255f, 0f, 1f);
    private Color originalHitVFXColor;

    public virtual void Awake()
    {
        entity = GetComponent<Entity>();
        sr = GetComponentInChildren<SpriteRenderer>();
        originalMaterial = sr.material;
        originalHitVFXColor = hitVFXColor;
    }

    public void PlayOnStatusVFX(float duration, ElementType element)
    {
        switch (element)
        {
            case ElementType.Ice:
                StartCoroutine(PlayStatusVFXCo(duration, chillVFX));
                break;
            case ElementType.Fire:
                StartCoroutine(PlayStatusVFXCo(duration, burnVFX));
                break;
            case ElementType.Lightning:
                StartCoroutine(PlayStatusVFXCo(duration, shockVFX));
                break;
            default: break;
        }
    }

    public void StopAllVfx()
    {
        StopAllCoroutines();
        sr.color = Color.white;
        sr.material = originalMaterial;
    }

    private IEnumerator PlayStatusVFXCo(float duration, Color effectColor)
    {
        float tickInterval = .3f;
        float timeHasPassed = 0;

        Color lightColor = effectColor * 1.1f;
        Color darkColor = effectColor * 0.9f;

        bool toggle = false;

        while (timeHasPassed < duration)
        {
            sr.color = toggle ? lightColor : darkColor;
            toggle = !toggle;

            yield return new WaitForSeconds(tickInterval);
            timeHasPassed += tickInterval;
        }

        sr.color = Color.white;
    }

    public void CreateOnHitVFX(Transform target, bool isCrit,ElementType element)
    {
        GameObject hitPrefab = isCrit ? critHitVFX : hitVFX;
        GameObject vfx = Instantiate(hitPrefab, target.position, Quaternion.identity);

        vfx.GetComponentInChildren<SpriteRenderer>().color = GetElementColor(element);

        if (isCrit && entity.facingDir == -1)
            vfx.transform.Rotate(0, 180, 0);
    }

    public Color GetElementColor(ElementType element)
    {
        switch (element)
        {
            case ElementType.Ice:
                return chillVFX;
            case ElementType.Fire:
                return burnVFX;
            case ElementType.Lightning:
                return shockVFX;
            default:
                return originalHitVFXColor;
        }
    }

    public void PlayeOnDamageVFX()
    {
        if (onDamageVFXCoroutine != null)
            StopCoroutine(onDamageVFXCoroutine);

        onDamageVFXCoroutine = StartCoroutine(OnDamageVFXCo());
    }

    private IEnumerator OnDamageVFXCo()
    {
        sr.material = OnDamageMaterial;

        yield return new WaitForSeconds(onDamageVFXDuration);

        sr.material = originalMaterial;
    }
}
