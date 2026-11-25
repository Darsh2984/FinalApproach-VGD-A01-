using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// ==================================================
// STORY BUILD HELPERS
// Editor-only utilities used by StoryContentBuilder to
// assemble scenes, UI and materials with as few moving
// parts as possible. Everything is built from Unity
// primitives plus the project's own models, so nothing
// depends on assets outside this repository.
// ==================================================
public static class StoryBuildHelpers
{
    private const string StoryMaterialFolder =
        "Assets/FinalApproach/Materials/Story";

    // ---------- Materials ----------

    public static Material MakeMaterial(string name, Color color,
        float smoothness = 0.25f, bool emission = false)
    {
        EnsureFolder("Assets/FinalApproach/Materials", "Story");

        string path = StoryMaterialFolder + "/" + name + ".mat";
        Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null) return existing;

        Material material = new Material(
            Shader.Find("Universal Render Pipeline/Lit"));
        material.SetColor("_BaseColor", color);
        material.SetFloat("_Smoothness", smoothness);

        if (emission)
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color * 1.5f);
        }

        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    public static void EnsureFolder(string parent, string child)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + child))
            AssetDatabase.CreateFolder(parent, child);
    }

    // ---------- World building ----------

    // A coloured cube: walls, floors, furniture, doors.
    public static GameObject MakeBox(string name, Transform parent,
        Vector3 position, Vector3 size, Material material)
    {
        GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.name = name;
        box.transform.SetParent(parent, false);
        box.transform.localPosition = position;
        box.transform.localScale = size;

        if (material != null)
            box.GetComponent<MeshRenderer>().sharedMaterial = material;

        return box;
    }

    public static GameObject MakeCylinder(string name, Transform parent,
        Vector3 position, Vector3 size, Material material)
    {
        GameObject cylinder =
            GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        cylinder.name = name;
        cylinder.transform.SetParent(parent, false);
        cylinder.transform.localPosition = position;
        cylinder.transform.localScale = size;

        if (material != null)
            cylinder.GetComponent<MeshRenderer>().sharedMaterial = material;

        return cylinder;
    }

    public static GameObject MakeQuad(string name, Transform parent,
        Vector3 position, Vector3 size, Vector3 euler,
        Material material)
    {
        GameObject quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        quad.name = name;
        quad.transform.SetParent(parent, false);
        quad.transform.localPosition = position;
        quad.transform.localScale = size;
        quad.transform.localEulerAngles = euler;

        if (material != null)
            quad.GetComponent<MeshRenderer>().sharedMaterial = material;

        return quad;
    }

    // Four walls around a floor; leaves the given side open at doorX.
    public static void MakeRoomWalls(string name, Transform parent,
        float width, float depth, float height, float thickness,
        Material material)
    {
        MakeBox(name + "_WallN", parent,
            new Vector3(0, height / 2f, depth / 2f),
            new Vector3(width, height, thickness), material);
        MakeBox(name + "_WallS", parent,
            new Vector3(0, height / 2f, -depth / 2f),
            new Vector3(width, height, thickness), material);
        MakeBox(name + "_WallE", parent,
            new Vector3(width / 2f, height / 2f, 0),
            new Vector3(thickness, height, depth), material);
        MakeBox(name + "_WallW", parent,
            new Vector3(-width / 2f, height / 2f, 0),
            new Vector3(thickness, height, depth), material);
    }

    public static Light MakePointLight(string name, Transform parent,
        Vector3 position, Color color, float intensity, float range)
    {
        GameObject lightObject = new GameObject(name);
        lightObject.transform.SetParent(parent, false);
        lightObject.transform.localPosition = position;

        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = color;
        light.intensity = intensity;
        light.range = range;
        return light;
    }

    public static GameObject LoadModel(string path, Transform parent,
        Vector3 position, Vector3 euler, Vector3 scale)
    {
        GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (model == null)
        {
            Debug.LogWarning("[StoryBuilder] Model not found: " + path);
            return null;
        }

        GameObject instance = (GameObject)PrefabUtility
            .InstantiatePrefab(model);
        instance.transform.SetParent(parent, false);
        instance.transform.localPosition = position;
        instance.transform.localEulerAngles = euler;
        instance.transform.localScale = scale;
        return instance;
    }

    public static GameObject LoadFittedModel(string path, Transform parent,
        string name, Vector3 floorPosition, Vector3 targetSize,
        Vector3 euler, bool addCollider = true)
    {
        GameObject instance = LoadModel(path, parent, Vector3.zero, euler,
            Vector3.one);
        if (instance == null) return null;

        Renderer[] renderers = instance.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0)
        {
            Object.DestroyImmediate(instance);
            return null;
        }

        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);

        Vector3 size = bounds.size;
        float uniformScale = Mathf.Min(
            targetSize.x / Mathf.Max(size.x, 0.001f),
            targetSize.y / Mathf.Max(size.y, 0.001f),
            targetSize.z / Mathf.Max(size.z, 0.001f));
        instance.transform.localScale *= uniformScale;

        bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);

        Vector3 targetWorld = parent.TransformPoint(floorPosition);
        instance.transform.position += new Vector3(
            targetWorld.x - bounds.center.x,
            targetWorld.y - bounds.min.y,
            targetWorld.z - bounds.center.z);
        instance.name = name;

        if (addCollider && instance.GetComponentInChildren<Collider>() == null)
        {
            bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
                bounds.Encapsulate(renderers[i].bounds);

            BoxCollider box = instance.AddComponent<BoxCollider>();
            Vector3 min = instance.transform.InverseTransformPoint(bounds.min);
            Vector3 max = instance.transform.InverseTransformPoint(bounds.max);
            box.center = (min + max) * 0.5f;
            box.size = new Vector3(Mathf.Abs(max.x - min.x),
                Mathf.Abs(max.y - min.y), Mathf.Abs(max.z - min.z));
        }

        return instance;
    }

    // ---------- Player ----------

    public static GameObject MakePlayer(Vector3 position, float yaw)
    {
        GameObject player =
            GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.tag = "Player";
        player.transform.position = position;
        player.transform.eulerAngles = new Vector3(0, yaw, 0);

        // CharacterController replaces the primitive collider.
        Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
        player.AddComponent<CharacterController>();

        SimplePlayerWalker walker =
            player.AddComponent<SimplePlayerWalker>();

        GameObject cameraObject = new GameObject("PlayerCamera");
        cameraObject.transform.SetParent(player.transform, false);
        cameraObject.transform.localPosition = new Vector3(0, 0.7f, 0);
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.035f, 0.045f, 0.06f);
        cameraObject.AddComponent<AudioListener>();
        walker.cameraTransform = cameraObject.transform;

        return player;
    }

    // ---------- UI ----------

    public static Canvas MakeCanvas(string name, Transform parent)
    {
        GameObject canvasObject = new GameObject(name);
        canvasObject.transform.SetParent(parent, false);

        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        canvasObject.AddComponent<GraphicRaycaster>();
        return canvas;
    }

    public static RectTransform MakePanel(string name, Transform parent,
        Color color, Vector2 anchorMin, Vector2 anchorMax,
        Vector2 offsetMin, Vector2 offsetMax)
    {
        GameObject panel = new GameObject(name);
        panel.transform.SetParent(parent, false);

        Image image = panel.AddComponent<Image>();
        image.color = color;

        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = offsetMin;
        rect.offsetMax = offsetMax;
        return rect;
    }

    // Full-stretch translucent panel.
    public static RectTransform MakePanel(string name, Transform parent,
        Color color)
    {
        return MakePanel(name, parent, color,
            Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
    }

    public static TMP_Text MakeText(string name, Transform parent,
        string content, int fontSize, TextAlignmentOptions alignment,
        Color color, Vector2 anchorMin, Vector2 anchorMax,
        Vector2 offsetMin, Vector2 offsetMax)
    {
        GameObject textObject = new GameObject(name);
        textObject.transform.SetParent(parent, false);

        TMP_Text text = textObject.AddComponent<TextMeshProUGUI>();
        text.text = content;
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = color;

        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = offsetMin;
        rect.offsetMax = offsetMax;
        return text;
    }

    // Simple centred text inside its parent rect.
    public static TMP_Text MakeText(string name, Transform parent,
        string content, int fontSize, TextAlignmentOptions alignment,
        Color color)
    {
        return MakeText(name, parent, content, fontSize, alignment,
            color, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
    }

    public static Button MakeButton(string name, Transform parent,
        string label, Color color, Vector2 anchoredPosition,
        Vector2 size)
    {
        GameObject buttonObject = new GameObject(name);
        buttonObject.transform.SetParent(parent, false);

        Image image = buttonObject.AddComponent<Image>();
        image.color = color;

        Button button = buttonObject.AddComponent<Button>();

        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = size;

        MakeText("Label", buttonObject.transform, label, 28,
            TextAlignmentOptions.Center, Color.white);

        return button;
    }

    public static void EnsureEventSystem()
    {
        if (Object.FindAnyObjectByType<UnityEngine.EventSystems
                .EventSystem>() != null)
            return;

        GameObject eventSystemObject = new GameObject("EventSystem");
        eventSystemObject.AddComponent<UnityEngine.EventSystems
            .EventSystem>();
        eventSystemObject.AddComponent<UnityEngine.EventSystems
            .StandaloneInputModule>();
    }
}
