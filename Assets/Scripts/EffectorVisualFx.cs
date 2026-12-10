using UnityEngine;

/// <summary>
/// Animação visual leve para evidenciar a atuação dos Effectors 2D no vídeo.
/// </summary>
public class EffectorVisualFx : MonoBehaviour
{
    public enum EffectType
    {
        PulseAlpha,
        PulseScale,
        SpinSlow
    }

    public EffectType effectType = EffectType.PulseAlpha;
    public float speed = 3f;
    public float amount = 0.12f;

    private SpriteRenderer sr;
    private Vector3 baseScale;
    private Color baseColor;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        baseScale = transform.localScale;
        if (sr != null)
            baseColor = sr.color;
    }

    private void Update()
    {
        float wave = Mathf.Sin(Time.time * speed);

        if (effectType == EffectType.PulseAlpha && sr != null)
        {
            Color c = baseColor;
            c.a = Mathf.Clamp01(baseColor.a + wave * amount);
            sr.color = c;
        }
        else if (effectType == EffectType.PulseScale)
        {
            float factor = 1f + wave * amount;
            transform.localScale = new Vector3(baseScale.x * factor, baseScale.y * factor, baseScale.z);
        }
        else if (effectType == EffectType.SpinSlow)
        {
            transform.Rotate(0f, 0f, speed * 25f * Time.deltaTime);
        }
    }
}
