using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Constrói automaticamente os sprites e as 3 cenas da Atividade 09 (4 Joints 2D + 4 Effectors 2D)
/// com GameObjects e componentes reais na Hierarchy da Unity.
/// </summary>
[InitializeOnLoad]
public static class Atividade09SceneBuilder
{
    private const string SpritesFolder = "Assets/Sprites";
    private const string ScenesFolder = "Assets/Scenes";
    private const string SquarePath = SpritesFolder + "/Square.png";
    private const string CirclePath = SpritesFolder + "/Circle.png";

    private const string SceneJointsPath = ScenesFolder + "/01_Joints2D.unity";
    private const string SceneEffectorsPath = ScenesFolder + "/02_Effectors2D.unity";
    private const string SceneCompletePath = ScenesFolder + "/03_PlaygroundCompleto.unity";

    static Atividade09SceneBuilder()
    {
        EditorApplication.delayCall += AutoBuildIfMissing;
    }

    private static void AutoBuildIfMissing()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling)
            return;

        if (!File.Exists(SceneCompletePath))
        {
            BuildAllScenes();
        }
    }

    [MenuItem("Atividade 09/Reconstruir Cenas e Sprites")]
    public static void BuildAllScenes()
    {
        EnsureDirectories();
        Sprite squareSprite = CreateOrLoadSprite(SquarePath, isCircle: false);
        Sprite circleSprite = CreateOrLoadSprite(CirclePath, isCircle: true);

        BuildJointsScene(squareSprite, circleSprite);
        BuildEffectorsScene(squareSprite, circleSprite);
        BuildCompleteScene(squareSprite, circleSprite);

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(SceneCompletePath, true),
            new EditorBuildSettingsScene(SceneJointsPath, true),
            new EditorBuildSettingsScene(SceneEffectorsPath, true)
        };

        EditorSceneManager.OpenScene(SceneCompletePath, OpenSceneMode.Single);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("[Atividade 09] Cenas criadas com sucesso: 01_Joints2D, 02_Effectors2D e 03_PlaygroundCompleto!");
    }

    private static void EnsureDirectories()
    {
        if (!Directory.Exists(SpritesFolder)) Directory.CreateDirectory(SpritesFolder);
        if (!Directory.Exists(ScenesFolder)) Directory.CreateDirectory(ScenesFolder);
    }

    private static Sprite CreateOrLoadSprite(string assetPath, bool isCircle)
    {
        if (!File.Exists(assetPath))
        {
            const int size = 64;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float center = (size - 1) * 0.5f;
            float radius = size * 0.48f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    if (isCircle)
                    {
                        float dist = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                        float alpha = Mathf.Clamp01((radius - dist) * 1.4f);
                        float shade = dist > radius - 3f ? 0.90f : 1f;
                        tex.SetPixel(x, y, new Color(shade, shade, shade, alpha));
                    }
                    else
                    {
                        bool border = x < 2 || y < 2 || x >= size - 2 || y >= size - 2;
                        float shade = border ? 0.88f : 1f;
                        tex.SetPixel(x, y, new Color(shade, shade, shade, 1f));
                    }
                }
            }

            tex.Apply();
            File.WriteAllBytes(assetPath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
        }

        TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (importer != null && (importer.textureType != TextureImporterType.Sprite || Mathf.Abs(importer.spritePixelsPerUnit - 64f) > 0.01f))
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 64f;
            importer.filterMode = FilterMode.Bilinear;
            importer.SaveAndReimport();
        }

        return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
    }

    // -------------------------------------------------------------------------
    // CENA 1: 4 TIPOS DE JOINTS 2D
    // -------------------------------------------------------------------------
    private static void BuildJointsScene(Sprite square, Sprite circle)
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        CreateEnvironment(square, centerX: 0f, width: 38f);
        PlayerController2D player = CreatePlayer(square, new Vector3(-15f, -2.0f, 0f));
        CreateMainCamera(player.transform, new Vector3(0f, 0.8f, -10f), orthoSize: 7.5f);

        CreateHingeJointStation(square, circle, x: -12f);
        CreateSpringJointStation(square, circle, x: -4f);
        CreateDistanceJointStation(square, circle, x: 4f);
        CreateSliderJointStation(square, x: 12f);

        var spots = new[]
        {
            new DemoSceneManager.TeleportSpot { label = "1. HingeJoint2D", position = new Vector3(-14.5f, -2.0f, 0f) },
            new DemoSceneManager.TeleportSpot { label = "2. SpringJoint2D", position = new Vector3(-6.2f, -2.0f, 0f) },
            new DemoSceneManager.TeleportSpot { label = "3. DistanceJoint2D", position = new Vector3(1.5f, -2.0f, 0f) },
            new DemoSceneManager.TeleportSpot { label = "4. SliderJoint2D", position = new Vector3(9.5f, -2.0f, 0f) }
        };

        CreateSceneManager("Cena 1 — 4 Tipos de Joints 2D (Hinge, Spring, Distance, Slider)", player, spots);
        EditorSceneManager.SaveScene(scene, SceneJointsPath);
    }

    // -------------------------------------------------------------------------
    // CENA 2: 4 TIPOS DE EFFECTORS 2D
    // -------------------------------------------------------------------------
    private static void BuildEffectorsScene(Sprite square, Sprite circle)
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        CreateEnvironment(square, centerX: 0f, width: 40f);
        PlayerController2D player = CreatePlayer(square, new Vector3(-16f, -2.0f, 0f));
        CreateMainCamera(player.transform, new Vector3(0f, 0.8f, -10f), orthoSize: 7.5f);

        CreatePlatformEffectorStation(square, x: -12f);
        CreateSurfaceEffectorStation(square, x: -3.5f);
        CreateAreaEffectorStation(square, circle, x: 5.5f);
        CreatePointEffectorStation(circle, x: 13.5f);

        var spots = new[]
        {
            new DemoSceneManager.TeleportSpot { label = "1. PlatformEffector2D", position = new Vector3(-14.5f, -2.0f, 0f) },
            new DemoSceneManager.TeleportSpot { label = "2. SurfaceEffector2D", position = new Vector3(-7.0f, -2.0f, 0f) },
            new DemoSceneManager.TeleportSpot { label = "3. AreaEffector2D", position = new Vector3(3.0f, -2.0f, 0f) },
            new DemoSceneManager.TeleportSpot { label = "4. PointEffector2D", position = new Vector3(10.0f, -2.0f, 0f) }
        };

        CreateSceneManager("Cena 2 — 4 Tipos de Effectors 2D (Platform, Surface, Area, Point)", player, spots);
        EditorSceneManager.SaveScene(scene, SceneEffectorsPath);
    }

    // -------------------------------------------------------------------------
    // CENA 3: PLAYGROUND COMPLETO (TODOS OS 8 EXEMPLOS LADO A LADO)
    // -------------------------------------------------------------------------
    private static void BuildCompleteScene(Sprite square, Sprite circle)
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        CreateEnvironment(square, centerX: 4f, width: 76f);
        PlayerController2D player = CreatePlayer(square, new Vector3(-29f, -2.0f, 0f));
        CreateMainCamera(player.transform, new Vector3(-26f, 0.8f, -10f), orthoSize: 7.2f);

        // 4 Joints 2D
        CreateHingeJointStation(square, circle, x: -26f);
        CreateSpringJointStation(square, circle, x: -18f);
        CreateDistanceJointStation(square, circle, x: -10f);
        CreateSliderJointStation(square, x: -2f);

        // Divisória visual no chão entre Joints e Effectors
        GameObject divider = CreateVisualSprite("Divisoria_Joints_Effectors", square,
            new Vector3(2.5f, -2.5f, 0f), new Vector3(0.25f, 1.0f, 1f), new Color(1f, 1f, 1f, 0.35f), 0);
        WorldLabel2D divLabel = divider.AddComponent<WorldLabel2D>();
        divLabel.title = "◄ JOINTS 2D  |  EFFECTORS 2D ►";
        divLabel.subtitle = "";
        divLabel.worldOffset = new Vector3(0f, 5.8f, 0f);
        divLabel.accentColor = Color.white;

        // 4 Effectors 2D
        CreatePlatformEffectorStation(square, x: 7.5f);
        CreateSurfaceEffectorStation(square, x: 16.5f);
        CreateAreaEffectorStation(square, circle, x: 25.5f);
        CreatePointEffectorStation(circle, x: 34f);

        var spots = new[]
        {
            new DemoSceneManager.TeleportSpot { label = "Hinge Joint", position = new Vector3(-28.5f, -2.0f, 0f) },
            new DemoSceneManager.TeleportSpot { label = "Spring Joint", position = new Vector3(-20.2f, -2.0f, 0f) },
            new DemoSceneManager.TeleportSpot { label = "Distance Joint", position = new Vector3(-12.5f, -2.0f, 0f) },
            new DemoSceneManager.TeleportSpot { label = "Slider Joint", position = new Vector3(-4.5f, -2.0f, 0f) },
            new DemoSceneManager.TeleportSpot { label = "Platform Eff.", position = new Vector3(5.0f, -2.0f, 0f) },
            new DemoSceneManager.TeleportSpot { label = "Surface Eff.", position = new Vector3(13.0f, -2.0f, 0f) },
            new DemoSceneManager.TeleportSpot { label = "Area Eff.", position = new Vector3(23.0f, -2.0f, 0f) },
            new DemoSceneManager.TeleportSpot { label = "Point Eff.", position = new Vector3(30.5f, -2.0f, 0f) }
        };

        CreateSceneManager("Atividade 09 — Playground Completo (4 Joints 2D + 4 Effectors 2D)", player, spots);
        EditorSceneManager.SaveScene(scene, SceneCompletePath);
    }

    // =========================================================================
    // CONSTRUTORES DAS 4 ESTAÇÕES DE JOINTS 2D
    // =========================================================================

    private static void CreateHingeJointStation(Sprite square, Sprite circle, float x)
    {
        GameObject root = new GameObject("Joint_01_HingeJoint2D");
        root.transform.position = new Vector3(x, 0.2f, 0f);

        // Pivô central visual
        GameObject pivot = CreateVisualSprite("PivoCentral", circle, new Vector3(x, 0.2f, 0f),
            new Vector3(0.45f, 0.45f, 1f), new Color(0.95f, 0.95f, 0.98f, 1f), 4);
        pivot.transform.SetParent(root.transform);

        // Barra giratória com HingeJoint2D
        GameObject blade = CreateVisualSprite("BarraGiratoria_HingeJoint2D", square, new Vector3(x, 0.2f, 0f),
            new Vector3(4.2f, 0.45f, 1f), new Color(0.98f, 0.47f, 0.22f, 1f), 3);
        blade.transform.SetParent(root.transform);
        blade.AddComponent<BoxCollider2D>();

        Rigidbody2D rb = blade.AddComponent<Rigidbody2D>();
        rb.mass = 2f;

        HingeJoint2D hinge = blade.AddComponent<HingeJoint2D>();
        hinge.autoConfigureConnectedAnchor = false;
        hinge.anchor = Vector2.zero;
        hinge.connectedAnchor = new Vector2(x, 0.2f);
        hinge.useMotor = true;
        hinge.motor = new JointMotor2D { motorSpeed = 95f, maxMotorTorque = 1000f };

        AddLabel(root, "HingeJoint2D", "Catavento giratório com motor", new Vector3(0f, 3.4f, 0f),
            new Color(0.98f, 0.47f, 0.22f, 1f));
    }

    private static void CreateSpringJointStation(Sprite square, Sprite circle, float x)
    {
        GameObject root = new GameObject("Joint_02_SpringJoint2D");
        Vector3 anchorPos = new Vector3(x, 3.2f, 0f);
        root.transform.position = anchorPos;

        GameObject anchorDot = CreateVisualSprite("AncoraMola", circle, anchorPos,
            new Vector3(0.4f, 0.4f, 1f), new Color(0.85f, 0.92f, 1f, 1f), 4);
        anchorDot.transform.SetParent(root.transform);

        // Bloco suspenso começa esticado para oscilar imediatamente
        GameObject block = CreateVisualSprite("BlocoElastico_SpringJoint2D", square, new Vector3(x, -0.4f, 0f),
            new Vector3(1.35f, 1.35f, 1f), new Color(0.18f, 0.78f, 0.95f, 1f), 3);
        block.transform.SetParent(root.transform);
        block.AddComponent<BoxCollider2D>();

        Rigidbody2D rb = block.AddComponent<Rigidbody2D>();
        rb.mass = 1.2f;
        SetLinearDamping(rb, 0.04f);

        SpringJoint2D spring = block.AddComponent<SpringJoint2D>();
        spring.autoConfigureConnectedAnchor = false;
        spring.autoConfigureDistance = false;
        spring.anchor = Vector2.zero;
        spring.connectedAnchor = new Vector2(anchorPos.x, anchorPos.y);
        spring.distance = 2.0f;
        spring.frequency = 1.7f;
        spring.dampingRatio = 0.06f;

        block.AddComponent<LineRenderer>();
        JointVisualLine line = block.AddComponent<JointVisualLine>();
        line.style = JointVisualLine.VisualStyle.SpringZigZag;
        line.lineColor = new Color(0.45f, 0.88f, 1f, 1f);
        line.springCoils = 8;
        line.springAmplitude = 0.22f;

        PendulumStarter starter = block.AddComponent<PendulumStarter>();
        starter.initialImpulse = new Vector2(0.8f, -3.5f);
        starter.keepAlive = true;
        starter.minSpeedThreshold = 0.45f;
        starter.nudgeForce = 3.0f;

        AddLabel(root, "SpringJoint2D", "Bloco suspenso por mola elástica", new Vector3(0f, 0.85f, 0f),
            new Color(0.18f, 0.78f, 0.95f, 1f));
    }

    private static void CreateDistanceJointStation(Sprite square, Sprite circle, float x)
    {
        GameObject root = new GameObject("Joint_03_DistanceJoint2D");
        Vector3 anchorPos = new Vector3(x, 3.2f, 0f);
        root.transform.position = anchorPos;

        GameObject anchorDot = CreateVisualSprite("AncoraPendulo", circle, anchorPos,
            new Vector3(0.4f, 0.4f, 1f), new Color(0.95f, 0.85f, 1f, 1f), 4);
        anchorDot.transform.SetParent(root.transform);

        // Posição inicial deslocada (distância exata = 3.0) para balançar como pêndulo
        Vector3 ballPos = new Vector3(x + 2.4f, 1.4f, 0f);
        GameObject ball = CreateVisualSprite("Pendulo_DistanceJoint2D", circle, ballPos,
            new Vector3(1.35f, 1.35f, 1f), new Color(0.92f, 0.30f, 0.65f, 1f), 3);
        ball.transform.SetParent(root.transform);
        ball.AddComponent<CircleCollider2D>();

        Rigidbody2D rb = ball.AddComponent<Rigidbody2D>();
        rb.mass = 2.0f;
        SetLinearDamping(rb, 0.0f);

        DistanceJoint2D dist = ball.AddComponent<DistanceJoint2D>();
        dist.autoConfigureConnectedAnchor = false;
        dist.autoConfigureDistance = false;
        dist.anchor = Vector2.zero;
        dist.connectedAnchor = new Vector2(anchorPos.x, anchorPos.y);
        dist.distance = 3.0f;
        dist.maxDistanceOnly = false;

        ball.AddComponent<LineRenderer>();
        JointVisualLine line = ball.AddComponent<JointVisualLine>();
        line.style = JointVisualLine.VisualStyle.Rope;
        line.lineColor = new Color(0.98f, 0.65f, 0.84f, 1f);

        PendulumStarter starter = ball.AddComponent<PendulumStarter>();
        starter.initialImpulse = new Vector2(-2.2f, 0f);
        starter.keepAlive = true;
        starter.minSpeedThreshold = 0.45f;
        starter.nudgeForce = 3.5f;

        AddLabel(root, "DistanceJoint2D", "Pêndulo mantendo distância fixa", new Vector3(0f, 0.85f, 0f),
            new Color(0.92f, 0.30f, 0.65f, 1f));
    }

    private static void CreateSliderJointStation(Sprite square, float x)
    {
        GameObject root = new GameObject("Joint_04_SliderJoint2D");
        Vector3 centerPos = new Vector3(x, 0.1f, 0f);
        root.transform.position = centerPos;

        // Trilho visual vertical
        GameObject rail = new GameObject("TrilhoVisual");
        rail.transform.SetParent(root.transform);
        rail.AddComponent<LineRenderer>();
        JointVisualLine railLine = rail.AddComponent<JointVisualLine>();
        railLine.style = JointVisualLine.VisualStyle.SliderRail;
        railLine.worldAnchorA = new Vector2(x, -1.9f);
        railLine.worldAnchorB = new Vector2(x, 2.1f);
        railLine.lineColor = new Color(0.45f, 0.95f, 0.55f, 0.65f);
        railLine.lineWidth = 0.14f;

        // Plataforma elevador com SliderJoint2D
        GameObject platform = CreateVisualSprite("Elevador_SliderJoint2D", square, centerPos,
            new Vector3(2.8f, 0.45f, 1f), new Color(0.24f, 0.85f, 0.48f, 1f), 3);
        platform.transform.SetParent(root.transform);
        platform.AddComponent<BoxCollider2D>();

        Rigidbody2D rb = platform.AddComponent<Rigidbody2D>();
        rb.mass = 5f;
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        SliderJoint2D slider = platform.AddComponent<SliderJoint2D>();
        slider.autoConfigureConnectedAnchor = false;
        slider.autoConfigureAngle = false;
        slider.anchor = Vector2.zero;
        slider.connectedAnchor = new Vector2(centerPos.x, centerPos.y);
        slider.angle = 90f;
        slider.useLimits = true;
        slider.limits = new JointTranslationLimits2D { min = -1.9f, max = 1.9f };
        slider.useMotor = true;
        slider.motor = new JointMotor2D { motorSpeed = 2.4f, maxMotorTorque = 1500f };

        SliderMotorOscillator osc = platform.AddComponent<SliderMotorOscillator>();
        osc.motorSpeed = 2.4f;
        osc.maxMotorForce = 1500f;

        // Caixinha sobre o elevador para demonstrar carga subindo e descendo
        CreatePhysicsCrate(square, new Vector3(x, 0.85f, 0f), root.transform);

        AddLabel(root, "SliderJoint2D", "Elevador no eixo vertical com limites", new Vector3(0f, 3.5f, 0f),
            new Color(0.24f, 0.85f, 0.48f, 1f));
    }

    // =========================================================================
    // CONSTRUTORES DAS 4 ESTAÇÕES DE EFFECTORS 2D
    // =========================================================================

    private static void CreatePlatformEffectorStation(Sprite square, float x)
    {
        GameObject root = new GameObject("Effector_01_PlatformEffector2D");
        root.transform.position = new Vector3(x, 0f, 0f);

        CreateOneWayPlatform("PlataformaOneWay_Baixa", square, new Vector3(x, -1.1f, 0f), root.transform);
        CreateOneWayPlatform("PlataformaOneWay_Alta", square, new Vector3(x + 0.7f, 1.0f, 0f), root.transform);

        AddLabel(root, "PlatformEffector2D", "Pule por baixo e pouse por cima", new Vector3(0.3f, 3.3f, 0f),
            new Color(0.20f, 0.85f, 0.72f, 1f));
    }

    private static void CreateOneWayPlatform(string name, Sprite square, Vector3 pos, Transform parent)
    {
        GameObject plat = CreateVisualSprite(name, square, pos, new Vector3(3.6f, 0.36f, 1f),
            new Color(0.20f, 0.85f, 0.72f, 1f), 2);
        plat.transform.SetParent(parent);

        BoxCollider2D col = plat.AddComponent<BoxCollider2D>();
        col.usedByEffector = true;
        col.isTrigger = false;

        PlatformEffector2D effector = plat.AddComponent<PlatformEffector2D>();
        effector.useOneWay = true;
        effector.surfaceArc = 160f;
        effector.useColliderMask = false;
    }

    private static void CreateSurfaceEffectorStation(Sprite square, float x)
    {
        GameObject root = new GameObject("Effector_02_SurfaceEffector2D");
        root.transform.position = new Vector3(x, -2.85f, 0f);

        GameObject belt = CreateVisualSprite("Esteira_SurfaceEffector2D", square, new Vector3(x, -2.85f, 0f),
            new Vector3(6.4f, 0.35f, 1f), new Color(0.98f, 0.76f, 0.18f, 1f), 2);
        belt.transform.SetParent(root.transform);

        BoxCollider2D col = belt.AddComponent<BoxCollider2D>();
        col.usedByEffector = true;
        col.isTrigger = false;

        SurfaceEffector2D surface = belt.AddComponent<SurfaceEffector2D>();
        surface.speed = 5.5f;
        surface.forceScale = 0.85f;
        surface.useColliderMask = false;

        // Caixas de teste para deslizarem na esteira assim que der Play
        CreatePhysicsCrate(square, new Vector3(x - 2.3f, -1.9f, 0f), root.transform);
        CreatePhysicsCrate(square, new Vector3(x - 0.8f, -1.5f, 0f), root.transform);

        AddLabel(root, "SurfaceEffector2D", "Esteira rolante motorizada (→)", new Vector3(0f, 3.8f, 0f),
            new Color(0.98f, 0.76f, 0.18f, 1f));
    }

    private static void CreateAreaEffectorStation(Sprite square, Sprite circle, float x)
    {
        GameObject root = new GameObject("Effector_03_AreaEffector2D");
        root.transform.position = new Vector3(x, 0f, 0f);

        // Base visual do ventilador
        GameObject fanBase = CreateVisualSprite("BaseVentilador", square, new Vector3(x, -2.85f, 0f),
            new Vector3(3.4f, 0.3f, 1f), new Color(0.45f, 0.52f, 0.62f, 1f), 2);
        fanBase.transform.SetParent(root.transform);

        // Zona de vento com AreaEffector2D
        GameObject windZone = CreateVisualSprite("ZonaVento_AreaEffector2D", square, new Vector3(x, 0.1f, 0f),
            new Vector3(3.2f, 5.6f, 1f), new Color(0.28f, 0.72f, 1f, 0.24f), 1);
        windZone.transform.SetParent(root.transform);

        BoxCollider2D col = windZone.AddComponent<BoxCollider2D>();
        col.usedByEffector = true;
        col.isTrigger = true;

        AreaEffector2D area = windZone.AddComponent<AreaEffector2D>();
        area.useGlobalAngle = true;
        area.forceAngle = 90f;
        area.forceMagnitude = 21f;
#if UNITY_6000_0_OR_NEWER
        area.linearDamping = 2.0f;
#else
        area.drag = 2.0f;
#endif
        area.useColliderMask = false;

        EffectorVisualFx fx = windZone.AddComponent<EffectorVisualFx>();
        fx.effectType = EffectorVisualFx.EffectType.PulseAlpha;
        fx.speed = 4f;
        fx.amount = 0.08f;

        // Bola leve de demonstração levitando no vento
        CreatePhysicsBall(circle, new Vector3(x, -1.2f, 0f), 0.75f, new Color(0.85f, 0.96f, 1f, 1f), root.transform);

        AddLabel(root, "AreaEffector2D", "Túnel de vento vertical (força 90°)", new Vector3(0f, 3.6f, 0f),
            new Color(0.28f, 0.72f, 1f, 1f));
    }

    private static void CreatePointEffectorStation(Sprite circle, float x)
    {
        GameObject root = new GameObject("Effector_04_PointEffector2D");
        Vector3 center = new Vector3(x, 0.4f, 0f);
        root.transform.position = center;

        // Campo gravitacional circular com PointEffector2D
        GameObject field = CreateVisualSprite("CampoMagnetico_PointEffector2D", circle, center,
            new Vector3(6.2f, 6.2f, 1f), new Color(0.65f, 0.35f, 0.98f, 0.22f), 1);
        field.transform.SetParent(root.transform);

        CircleCollider2D col = field.AddComponent<CircleCollider2D>();
        col.usedByEffector = true;
        col.isTrigger = true;

        PointEffector2D point = field.AddComponent<PointEffector2D>();
        point.forceMagnitude = -24f; // Negativo = atrai para o centro
        point.forceVariation = 0f;
        point.distanceScale = 0f;
#if UNITY_6000_0_OR_NEWER
        point.linearDamping = 2.2f;
        point.angularDamping = 1.5f;
#else
        point.drag = 2.2f;
        point.angularDrag = 1.5f;
#endif
        point.forceSource = EffectorSelection2D.Collider;
        point.forceTarget = EffectorSelection2D.Rigidbody;
        point.forceMode = EffectorForceMode2D.Constant;
        point.useColliderMask = false;

        EffectorVisualFx fx = field.AddComponent<EffectorVisualFx>();
        fx.effectType = EffectorVisualFx.EffectType.PulseScale;
        fx.speed = 3.2f;
        fx.amount = 0.05f;

        // Núcleo visual central
        GameObject core = CreateVisualSprite("NucleoIma", circle, center,
            new Vector3(0.8f, 0.8f, 1f), new Color(0.78f, 0.45f, 1f, 0.95f), 2);
        core.transform.SetParent(root.transform);

        // Esferas leves que serão atraídas ao centro
        CreatePhysicsBall(circle, center + new Vector3(-2.1f, 1.3f, 0f), 0.55f, new Color(1f, 0.82f, 0.38f, 1f), root.transform);
        CreatePhysicsBall(circle, center + new Vector3(2.2f, 1.5f, 0f), 0.55f, new Color(0.45f, 0.95f, 0.85f, 1f), root.transform);
        CreatePhysicsBall(circle, center + new Vector3(1.6f, -1.6f, 0f), 0.55f, new Color(1f, 0.52f, 0.72f, 1f), root.transform);

        AddLabel(root, "PointEffector2D", "Ímã / Campo atrator (Force: -24)", new Vector3(0f, 3.6f, 0f),
            new Color(0.75f, 0.45f, 1f, 1f));
    }

    // =========================================================================
    // AUXILIARES (AMBIENTE, PLAYER, CÂMERA, CAIXAS, RÓTULOS)
    // =========================================================================

    private static void CreateEnvironment(Sprite square, float centerX, float width)
    {
        GameObject env = new GameObject("Ambiente");

        // Chão principal (topo em y = -3.0)
        GameObject floor = CreateVisualSprite("Chao", square, new Vector3(centerX, -3.5f, 0f),
            new Vector3(width, 1.0f, 1f), new Color(0.18f, 0.22f, 0.30f, 1f), 0);
        floor.transform.SetParent(env.transform);
        floor.AddComponent<BoxCollider2D>();

        // Paredes laterais para manter objetos dentro da cena
        float halfW = width * 0.5f;
        GameObject leftWall = CreateVisualSprite("ParedeEsquerda", square, new Vector3(centerX - halfW, 2.0f, 0f),
            new Vector3(1.0f, 12.0f, 1f), new Color(0.16f, 0.20f, 0.28f, 1f), 0);
        leftWall.transform.SetParent(env.transform);
        leftWall.AddComponent<BoxCollider2D>();

        GameObject rightWall = CreateVisualSprite("ParedeDireita", square, new Vector3(centerX + halfW, 2.0f, 0f),
            new Vector3(1.0f, 12.0f, 1f), new Color(0.16f, 0.20f, 0.28f, 1f), 0);
        rightWall.transform.SetParent(env.transform);
        rightWall.AddComponent<BoxCollider2D>();
    }

    private static PlayerController2D CreatePlayer(Sprite square, Vector3 spawnPos)
    {
        GameObject playerObj = CreateVisualSprite("Player", square, spawnPos,
            new Vector3(0.85f, 0.85f, 1f), new Color(0.32f, 0.92f, 0.52f, 1f), 6);
        playerObj.tag = "Player";

        playerObj.AddComponent<BoxCollider2D>();
        Rigidbody2D rb = playerObj.AddComponent<Rigidbody2D>();
        rb.mass = 1.0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        PlayerController2D controller = playerObj.AddComponent<PlayerController2D>();
        controller.crateSprite = square;
        return controller;
    }

    private static void CreateMainCamera(Transform target, Vector3 startPos, float orthoSize)
    {
        GameObject camObj = new GameObject("Main Camera");
        camObj.tag = "MainCamera";
        camObj.transform.position = startPos;

        Camera cam = camObj.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = orthoSize;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.08f, 0.10f, 0.15f, 1f);

        camObj.AddComponent<AudioListener>();
        CameraFollow2D follow = camObj.AddComponent<CameraFollow2D>();
        follow.target = target;
    }

    private static void CreateSceneManager(string title, PlayerController2D player, DemoSceneManager.TeleportSpot[] spots)
    {
        GameObject mgrObj = new GameObject("DemoSceneManager");
        DemoSceneManager mgr = mgrObj.AddComponent<DemoSceneManager>();
        mgr.bannerTitle = title;
        mgr.player = player;
        mgr.spots = spots;
    }

    private static void CreatePhysicsCrate(Sprite square, Vector3 pos, Transform parent)
    {
        GameObject crate = CreateVisualSprite("CaixaFisica", square, pos,
            new Vector3(0.68f, 0.68f, 1f), new Color(0.95f, 0.62f, 0.25f, 1f), 4);
        crate.transform.SetParent(parent);
        crate.AddComponent<BoxCollider2D>();
        Rigidbody2D rb = crate.AddComponent<Rigidbody2D>();
        rb.mass = 0.7f;
    }

    private static void CreatePhysicsBall(Sprite circle, Vector3 pos, float scale, Color color, Transform parent)
    {
        GameObject ball = CreateVisualSprite("EsferaTeste", circle, pos,
            new Vector3(scale, scale, 1f), color, 4);
        ball.transform.SetParent(parent);
        ball.AddComponent<CircleCollider2D>();
        Rigidbody2D rb = ball.AddComponent<Rigidbody2D>();
        rb.mass = 0.65f;
    }

    private static GameObject CreateVisualSprite(string name, Sprite sprite, Vector3 pos, Vector3 scale, Color color, int sortingOrder)
    {
        GameObject obj = new GameObject(name);
        obj.transform.position = pos;
        obj.transform.localScale = scale;

        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;
        sr.sortingOrder = sortingOrder;
        return obj;
    }

    private static void AddLabel(GameObject target, string title, string subtitle, Vector3 offset, Color accent)
    {
        WorldLabel2D label = target.AddComponent<WorldLabel2D>();
        label.title = title;
        label.subtitle = subtitle;
        label.worldOffset = offset;
        label.accentColor = accent;
    }

    private static void SetLinearDamping(Rigidbody2D rb, float damping)
    {
#if UNITY_6000_0_OR_NEWER
        rb.linearDamping = damping;
#else
        rb.drag = damping;
#endif
    }
}
