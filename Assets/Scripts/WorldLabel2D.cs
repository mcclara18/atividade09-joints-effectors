using UnityEngine;

/// <summary>
/// Exibe uma etiqueta legível acima de cada Joint/Effector diretamente no Game View,
/// sem depender de fontes externas ou importação do TextMeshPro.
/// </summary>
public class WorldLabel2D : MonoBehaviour
{
    public string title = "Exemplo 2D";
    [TextArea]
    public string subtitle = "";
    public Vector3 worldOffset = new Vector3(0f, 2.4f, 0f);
    public Color accentColor = new Color(0.25f, 0.78f, 1f, 1f);

    private static GUIStyle titleStyle;
    private static GUIStyle subStyle;
    private static Texture2D bgTex;

    private static void EnsureStyles()
    {
        if (bgTex == null)
        {
            bgTex = new Texture2D(1, 1);
            bgTex.SetPixel(0, 0, new Color(0.06f, 0.08f, 0.13f, 0.84f));
            bgTex.Apply();
        }

        if (titleStyle == null)
        {
            titleStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 14,
                fontStyle = FontStyle.Bold,
                normal = { textColor = Color.white }
            };
        }

        if (subStyle == null)
        {
            subStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 11,
                wordWrap = true,
                normal = { textColor = new Color(0.84f, 0.88f, 0.94f, 1f) }
            };
        }
    }

    private void OnGUI()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        Vector3 screenPos = cam.WorldToScreenPoint(transform.position + worldOffset);
        if (screenPos.z < 0f) return;

        float x = screenPos.x;
        float y = Screen.height - screenPos.y;

        if (x < -140f || x > Screen.width + 140f || y < -80f || y > Screen.height + 80f)
            return;

        EnsureStyles();

        float width = 220f;
        float height = string.IsNullOrEmpty(subtitle) ? 28f : 50f;
        Rect boxRect = new Rect(x - width * 0.5f, y - height * 0.5f, width, height);

        Color prevColor = GUI.color;
        GUI.DrawTexture(boxRect, bgTex);

        // Barra superior colorida
        GUI.color = accentColor;
        GUI.DrawTexture(new Rect(boxRect.x, boxRect.y, boxRect.width, 3f), Texture2D.whiteTexture);
        GUI.color = prevColor;

        GUI.Label(new Rect(boxRect.x + 6f, boxRect.y + 4f, boxRect.width - 12f, 20f), title, titleStyle);
        if (!string.IsNullOrEmpty(subtitle))
        {
            GUI.Label(new Rect(boxRect.x + 6f, boxRect.y + 23f, boxRect.width - 12f, 24f), subtitle, subStyle);
        }
    }
}
