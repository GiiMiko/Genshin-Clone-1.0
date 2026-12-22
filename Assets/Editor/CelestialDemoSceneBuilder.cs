#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Tools > Celestial Study > Generate Demo Scenes creates both ready-to-play scenes.</summary>
public static class CelestialDemoSceneBuilder
{
    private const string MenuPath = "Assets/Scenes/01_BridgeMenu.unity";
    private const string WorldPath = "Assets/Scenes/02_World.unity";

    [MenuItem("Tools/Celestial Study/Generate Demo Scenes")]
    public static void Generate()
    {
        if (!EditorUtility.DisplayDialog(
            "Generate Celestial Study scenes?",
            "Creates or replaces Assets/Scenes/01_BridgeMenu.unity and 02_World.unity. Existing gameplay scripts are preserved.",
            "Generate", "Cancel")) return;

        EnsureFolder("Assets", "Scenes");
        EnsureFolder("Assets", "Materials");

        BuildMenu();
        BuildWorld();
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(MenuPath, true),
            new EditorBuildSettingsScene(WorldPath, true)
        };
        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene(MenuPath);
        Debug.Log("Celestial Study: ready! Open 01_BridgeMenu and press Play.");
    }

    private static void BuildMenu()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        RenderSettings.ambientLight = new Color(0.67f, 0.75f, 0.86f);

        Camera cam = new GameObject("Main Camera").AddComponent<Camera>();
        cam.tag = "MainCamera";
        cam.transform.position = new Vector3(0f, 3.8f, -6f);
        cam.transform.rotation = Quaternion.LookRotation(new Vector3(0f, 2.4f, 29f) - cam.transform.position);
        cam.fieldOfView = 64f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.30f, 0.52f, 0.79f);
        cam.farClipPlane = 300f;
        AddLight();

        Material stone = Material("CelestialStone", new Color(0.88f, 0.91f, 0.94f));
        Material gold = Material("CelestialGold", new Color(0.9f, 0.73f, 0.39f));
        Material cloud = Material("CloudWhite", new Color(0.94f, 0.97f, 1f));
        GameObject root = new GameObject("Celestial Bridge");
        var segments = new List<Transform>();

        for (int i = 0; i < 18; i++)
        {
            float z = i * 1.65f;
            GameObject section = Primitive("Segment_" + (i + 1).ToString("00"), PrimitiveType.Cube,
                new Vector3(0, 0, z), new Vector3(4.8f, 0.32f, 1.62f), stone, root.transform);
            segments.Add(section.transform);
            Primitive("LeftTrim_" + i, PrimitiveType.Cube, new Vector3(-2.35f, 0.23f, z),
                new Vector3(0.15f, 0.18f, 1.6f), gold, section.transform, true);
            Primitive("RightTrim_" + i, PrimitiveType.Cube, new Vector3(2.35f, 0.23f, z),
                new Vector3(0.15f, 0.18f, 1.6f), gold, section.transform, true);
            if (i % 3 == 0)
            {
                for (int side = -1; side <= 1; side += 2)
                    Primitive("Pillar_" + side + "_" + i, PrimitiveType.Cylinder,
                        new Vector3(side * 2.55f, 1.05f, z),
                        new Vector3(0.22f, 1.05f, 0.22f), stone, section.transform, true);
            }
        }

        Primitive("ArrivalPlatform", PrimitiveType.Cube, new Vector3(0f, 0f, 30.5f),
            new Vector3(9f, 0.5f, 6f), stone, root.transform);
        Primitive("PortalTop", PrimitiveType.Cube, new Vector3(0f, 6.4f, 32.5f),
            new Vector3(6.8f, 0.7f, 1f), stone, root.transform);
        for (int side = -1; side <= 1; side += 2)
            Primitive("PortalColumn_" + side, PrimitiveType.Cube, new Vector3(side * 3.1f, 3.2f, 32.5f),
                new Vector3(0.8f, 6.4f, 1f), stone, root.transform);

        GameObject leftHinge = new GameObject("LeftDoorHinge");
        leftHinge.transform.SetParent(root.transform);
        leftHinge.transform.position = new Vector3(-2.65f, 3.05f, 32.5f);
        Primitive("LeftDoor", PrimitiveType.Cube, new Vector3(1.28f, 0f, 0f),
            new Vector3(2.55f, 5.65f, 0.25f), gold, leftHinge.transform, true);

        GameObject rightHinge = new GameObject("RightDoorHinge");
        rightHinge.transform.SetParent(root.transform);
        rightHinge.transform.position = new Vector3(2.65f, 3.05f, 32.5f);
        Primitive("RightDoor", PrimitiveType.Cube, new Vector3(-1.28f, 0f, 0f),
            new Vector3(2.55f, 5.65f, 0.25f), gold, rightHinge.transform, true);

        for (int i = 0; i < 16; i++)
        {
            float z = (i % 8) * 5f - 8f;
            float x = (i < 8 ? -1f : 1f) * (8f + (i % 4) * 4f);
            Primitive("Cloud_" + i, PrimitiveType.Sphere, new Vector3(x, -3f + (i % 3), z),
                new Vector3(10f, 2f, 5f), cloud, root.transform);
        }

        CelestialBridgeMenu flow = new GameObject("MenuSequence").AddComponent<CelestialBridgeMenu>();
        flow.sequenceCamera = cam;
        flow.bridgeSegments = segments.ToArray();
        flow.leftDoorHinge = leftHinge.transform;
        flow.rightDoorHinge = rightHinge.transform;
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), MenuPath);
    }

    private static void BuildWorld()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        RenderSettings.ambientLight = new Color(0.6f, 0.65f, 0.6f);
        AddLight();

        Material grass = Material("DemoGrass", new Color(0.28f, 0.57f, 0.31f));
        Material playerMaterial = Material("DemoPlayer", new Color(0.2f, 0.6f, 0.95f));
        Material enemyMaterial = Material("DemoEnemy", new Color(0.9f, 0.33f, 0.24f));

        Primitive("Ground", PrimitiveType.Cube, new Vector3(0f, -0.35f, 0f),
            new Vector3(45f, 0.7f, 45f), grass, null);
        for (int i = 0; i < 8; i++)
            Primitive("Landmark_" + i, PrimitiveType.Cylinder,
                new Vector3(Mathf.Cos(i * Mathf.PI / 4f) * 17f, 1.5f, Mathf.Sin(i * Mathf.PI / 4f) * 17f),
                new Vector3(1f, 1.5f, 1f), playerMaterial, null);

        GameObject player = new GameObject("Player");
        player.transform.position = new Vector3(0f, 0.03f, -4f);
        CharacterController controller = player.AddComponent<CharacterController>();
        controller.height = 2f;
        controller.radius = 0.4f;
        controller.center = new Vector3(0f, 1f, 0f);
        Health playerHp = player.AddComponent<Health>();
        playerHp.maxHealth = 100;
        player.AddComponent<PlayerMovement>();
        PlayerAttack attack = player.AddComponent<PlayerAttack>();
        attack.enemyLayers = ~0;
        Primitive("PlayerVisual", PrimitiveType.Capsule, new Vector3(0f, 1f, 0f),
            new Vector3(0.75f, 1f, 0.75f), playerMaterial, player.transform, true, false);

        Camera cam = new GameObject("Main Camera").AddComponent<Camera>();
        cam.tag = "MainCamera";
        cam.transform.position = new Vector3(0f, 3f, -8f);
        CameraFollow follow = cam.gameObject.AddComponent<CameraFollow>();
        follow.target = player.transform;
        follow.obstacleLayers = 1 << 0;
        player.GetComponent<PlayerMovement>().cameraTransform = cam.transform;

        GameObject enemy = Primitive("Enemy", PrimitiveType.Capsule, new Vector3(0f, 1f, 5f),
            new Vector3(1.25f, 1f, 1.25f), enemyMaterial, null);
        Health enemyHp = enemy.AddComponent<Health>();
        enemyHp.maxHealth = 75;
        EnemyController ai = enemy.AddComponent<EnemyController>();
        ai.target = player.transform;
        ai.detectionRange = 14f;

        DemoWorldHUD hud = new GameObject("Demo HUD").AddComponent<DemoWorldHUD>();
        hud.playerHealth = playerHp;
        hud.enemyHealth = enemyHp;

        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), WorldPath);
    }

    private static void AddLight()
    {
        GameObject lightObject = new GameObject("Directional Light");
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.5f;
        light.color = new Color(1f, 0.94f, 0.84f);
        lightObject.transform.rotation = Quaternion.Euler(45f, -35f, 0f);
    }

    private static GameObject Primitive(string name, PrimitiveType type, Vector3 position,
        Vector3 scale, Material material, Transform parent, bool local = false, bool keepCollider = true)
    {
        GameObject obj = GameObject.CreatePrimitive(type);
        obj.name = name;
        if (parent != null) obj.transform.SetParent(parent, false);
        if (local) obj.transform.localPosition = position;
        else obj.transform.position = position;
        obj.transform.localScale = scale;
        var renderer = obj.GetComponent<Renderer>();
        if (renderer != null) renderer.sharedMaterial = material;
        if (!keepCollider)
        {
            Collider collider = obj.GetComponent<Collider>();
            if (collider != null) Object.DestroyImmediate(collider);
        }
        return obj;
    }

    private static Material Material(string name, Color color)
    {
        string path = "Assets/Materials/" + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material != null) return material;
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        material = new Material(shader);
        material.color = color;
        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    private static void EnsureFolder(string parent, string folder)
    {
        string path = parent + "/" + folder;
        if (!AssetDatabase.IsValidFolder(path)) AssetDatabase.CreateFolder(parent, folder);
    }
}
