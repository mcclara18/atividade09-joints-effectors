using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// HUD leve para alternar entre as cenas da Atividade 09, resetar e teletransportar
/// o jogador rapidamente para cada Joint 2D ou Effector 2D durante a gravação do vídeo.
/// </summary>
public class DemoSceneManager : MonoBehaviour
{
    [System.Serializable]
    public struct TeleportSpot
    {
        public string label;
        public Vector3 position;
    }

    public string bannerTitle = "Atividade 09 — Joints 2D e Effectors 2D";
    public PlayerController2D player;
    public TeleportSpot[] spots;

    private static Texture2D panelTex;
    private static GUIStyle headerStyle;
    private static GUIStyle hintStyle;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        else if (Input.GetKeyDown(KeyCode.Alpha1))
            TryLoadScene("01_Joints2D");
        else if (Input.GetKeyDown(KeyCode.Alpha2))
            TryLoadScene("02_Effectors2D");
        else if (Input.GetKeyDown(KeyCode.Alpha3))
            TryLoadScene("03_PlaygroundCompleto");
    }

    private void TryLoadScene(string sceneName)
    {
        if (Application.CanStreamedLevelBeLoaded(sceneName))
            SceneManager.LoadScene(sceneName);
    }

    private void OnGUI()
    {
        if (panelTex == null)
        {
            panelTex = new Texture2D(1, 1);
            panelTex.SetPixel(0, 0, new Color(0.05f, 0.07f, 0.11f, 0.85f));
            panelTex.Apply();
        }

        if (headerStyle == null)
        {
            headerStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 15,
                fontStyle = FontStyle.Bold,
                normal = { textColor = Color.white }
            };
        }

        if (hintStyle == null)
        {
            hintStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 12,
                normal = { textColor = new Color(0.78f, 0.85f, 0.95f, 1f) }
            };
        }

        float barHeight = (spots != null && spots.Length > 0) ? 94f : 62f;
        GUI.DrawTexture(new Rect(10f, 10f, Screen.width - 20f, barHeight), panelTex);

        GUI.Label(new Rect(22f, 16f, 520f, 22f), bannerTitle, headerStyle);
        GUI.Label(new Rect(22f, 38f, 650f, 20f),
            "Controles: [A/D] Mover   [Espaço] Pular   [E] Soltar Caixa   [R] Resetar   [Scroll] Zoom", hintStyle);

        // Botões de troca de cena no canto superior direito
        float rightX = Screen.width - 420f;
        if (GUI.Button(new Rect(rightX, 18f, 110f, 26f), "1: Joints 2D"))
            TryLoadScene("01_Joints2D");
        if (GUI.Button(new Rect(rightX + 116f, 18f, 120f, 26f), "2: Effectors 2D"))
            TryLoadScene("02_Effectors2D");
        if (GUI.Button(new Rect(rightX + 242f, 18f, 105f, 26f), "3: Completo"))
            TryLoadScene("03_PlaygroundCompleto");
        if (GUI.Button(new Rect(rightX + 353f, 18f, 52f, 26f), "Reset"))
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        // Botões de teletransporte rápido para cada estação
        if (spots != null && spots.Length > 0 && player != null)
        {
            float bx = 22f;
            float by = 66f;
            float btnW = Mathf.Min(138f, (Screen.width - 60f) / spots.Length - 6f);
            for (int i = 0; i < spots.Length; i++)
            {
                if (GUI.Button(new Rect(bx, by, btnW, 24f), spots[i].label))
                {
                    player.TeleportTo(spots[i].position);
                }
                bx += btnW + 6f;
            }
        }
    }
}
