#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Unity Editor utility — tự động tạo toàn bộ scene GunViewer3D.
/// Menu: GunViewer3D → Setup Scene
/// </summary>
public static class GunViewerSceneSetup
{
    // ---------------------------------------------------------------
    // Menu entry
    // ---------------------------------------------------------------

    [MenuItem("GunViewer3D/Setup Scene")]
    public static void SetupScene()
    {
        if (!EditorUtility.DisplayDialog(
                "Setup GunViewer3D Scene",
                "Thao tác này sẽ tạo mới Lighting, Camera, Gun Hierarchy và Canvas UI trong scene hiện tại.\n\nTiếp tục?",
                "Tiếp tục", "Huỷ"))
            return;

        Undo.SetCurrentGroupName("GunViewer3D – Setup Scene");
        int undoGroup = Undo.GetCurrentGroup();

        SetupLighting();
        Camera mainCam = SetupCamera();
        GameObject gunRoot = SetupGunHierarchy();
        SetupCanvas(gunRoot, mainCam);

        // Wire camera target after both objects exist
        OrbitCamera orbit = mainCam.GetComponent<OrbitCamera>();
        if (orbit != null)
            orbit.target = gunRoot.transform;

        Undo.CollapseUndoOperations(undoGroup);

        Selection.activeGameObject = gunRoot;
        EditorUtility.DisplayDialog("Hoàn tất",
            "Scene đã được thiết lập!\n\n" +
            "Tiếp theo:\n" +
            "1. Kéo file .fbx súng vào Assets/Models/\n" +
            "2. Tách thành 4 mesh (FlashHider, Barrel, Receiver, Bolt)\n" +
            "3. Thay thế placeholder bằng mesh thực tế trong Hierarchy\n" +
            "4. Điều chỉnh explodedOffset cho từng bộ phận",
            "OK");

        Debug.Log("[GunViewer3D] Scene setup hoàn tất.");
    }

    [MenuItem("GunViewer3D/Setup Scene", validate = true)]
    static bool ValidateSetup()
    {
        return !Application.isPlaying;
    }

    // ---------------------------------------------------------------
    // 1. Lighting
    // ---------------------------------------------------------------

    static void SetupLighting()
    {
        // Remove existing directional lights
        foreach (Light l in Object.FindObjectsOfType<Light>())
        {
            if (l.type == LightType.Directional)
                Undo.DestroyObjectImmediate(l.gameObject);
        }

        GameObject lightGO = new GameObject("Directional Light");
        Undo.RegisterCreatedObjectUndo(lightGO, "Create Directional Light");

        Light light = lightGO.AddComponent<Light>();
        light.type       = LightType.Directional;
        light.intensity  = 1.5f;
        light.shadows    = LightShadows.Soft;
        lightGO.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        Debug.Log("[GunViewer3D] Lighting đã được thiết lập.");
    }

    // ---------------------------------------------------------------
    // 2. Camera
    // ---------------------------------------------------------------

    static Camera SetupCamera()
    {
        // Reuse or create Main Camera
        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject camGO = new GameObject("Main Camera");
            Undo.RegisterCreatedObjectUndo(camGO, "Create Main Camera");
            camGO.tag = "MainCamera";
            cam = camGO.AddComponent<Camera>();
            camGO.AddComponent<AudioListener>();
        }

        cam.transform.position = new Vector3(0f, 1f, -3f);
        cam.transform.LookAt(Vector3.zero);

        // Orbit Camera component
        OrbitCamera orbit = cam.GetComponent<OrbitCamera>();
        if (orbit == null)
            orbit = Undo.AddComponent<OrbitCamera>(cam.gameObject);

        orbit.orbitSpeed       = 300f;
        orbit.minVerticalAngle = -80f;
        orbit.maxVerticalAngle = 80f;
        orbit.zoomSpeed        = 5f;
        orbit.minDistance      = 0.3f;
        orbit.maxDistance      = 10f;
        orbit.panSpeed         = 0.3f;

        // URP Volume for post-processing
        Volume vol = cam.GetComponent<Volume>();
        if (vol == null)
            vol = Undo.AddComponent<Volume>(cam.gameObject);

        vol.isGlobal = false;

        VolumeProfile profile = ScriptableObject.CreateInstance<VolumeProfile>();
        string profilePath = "Assets/Settings/GunViewerPostFX.asset";
        System.IO.Directory.CreateDirectory("Assets/Settings");
        AssetDatabase.CreateAsset(profile, profilePath);

        Bloom bloom;
        profile.Add<Bloom>(out bloom);
        bloom.intensity.overrideState = true;
        bloom.intensity.value         = 0.3f;

        ColorAdjustments ca;
        profile.Add<ColorAdjustments>(out ca);
        ca.contrast.overrideState = true;
        ca.contrast.value         = 10f;

        vol.profile = profile;
        AssetDatabase.SaveAssets();

        Debug.Log("[GunViewer3D] Camera + OrbitCamera + PostFX đã được thiết lập.");
        return cam;
    }

    // ---------------------------------------------------------------
    // 3. Gun Hierarchy (placeholder meshes)
    // ---------------------------------------------------------------

    static GameObject SetupGunHierarchy()
    {
        // Remove old Gun root if exists
        GameObject existing = GameObject.Find("Gun");
        if (existing != null)
            Undo.DestroyObjectImmediate(existing);

        // Gun root
        GameObject gunRoot = new GameObject("Gun");
        Undo.RegisterCreatedObjectUndo(gunRoot, "Create Gun Root");
        gunRoot.transform.position = Vector3.zero;

        // GunPartManager on root
        GunPartManager manager = Undo.AddComponent<GunPartManager>(gunRoot);
        manager.mainCamera = Camera.main;

        // Part definitions: (name, partNameVN, explodedOffset)
        var partDefs = new (string go, string vn, Vector3 offset)[]
        {
            ("FlashHider", "Loa che lửa",    new Vector3(0f,  0f,   0.4f)),
            ("Barrel",     "Nòng súng",       new Vector3(0f,  0f,   0.25f)),
            ("Receiver",   "Hộp khoá nòng",  new Vector3(0f, -0.2f, 0f)),
            ("Bolt",       "Khoá nòng",       new Vector3(0f,  0.2f, 0f)),
        };

        // Placeholder sizes for each part
        var placeholderSizes = new Vector3[]
        {
            new Vector3(0.08f, 0.08f, 0.20f),  // FlashHider
            new Vector3(0.06f, 0.06f, 0.50f),  // Barrel
            new Vector3(0.18f, 0.14f, 0.30f),  // Receiver
            new Vector3(0.10f, 0.06f, 0.28f),  // Bolt
        };

        var placeholderPositions = new Vector3[]
        {
            new Vector3(0f,  0f,      0.55f),  // FlashHider tip
            new Vector3(0f,  0f,      0.25f),  // Barrel mid
            new Vector3(0f, -0.02f,  -0.05f),  // Receiver centre
            new Vector3(0f,  0.06f,  -0.05f),  // Bolt above receiver
        };

        for (int i = 0; i < partDefs.Length; i++)
        {
            var def  = partDefs[i];
            var size = placeholderSizes[i];
            var pos  = placeholderPositions[i];

            // Create placeholder cube
            GameObject partGO = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Undo.RegisterCreatedObjectUndo(partGO, "Create " + def.go);
            partGO.name = def.go;
            partGO.transform.SetParent(gunRoot.transform, false);
            partGO.transform.localPosition = pos;
            partGO.transform.localScale    = size;

            // Assign a simple coloured material
            Renderer rend = partGO.GetComponent<Renderer>();
            if (rend != null)
            {
                Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                mat.color = GetPartColor(i);
                string matPath = $"Assets/Materials/GunPart_{def.go}.mat";
                System.IO.Directory.CreateDirectory("Assets/Materials");
                AssetDatabase.CreateAsset(mat, matPath);
                rend.sharedMaterial = mat;
            }

            // GunPart component (collider already added by CreatePrimitive)
            GunPart part = Undo.AddComponent<GunPart>(partGO);
            part.partNameVN      = def.vn;
            part.explodedOffset  = def.offset;
            part.animationSpeed  = 4f;
        }

        AssetDatabase.SaveAssets();
        Debug.Log("[GunViewer3D] Gun Hierarchy (4 placeholder parts) đã được tạo.");
        return gunRoot;
    }

    static Color GetPartColor(int index)
    {
        Color[] colors =
        {
            new Color(0.55f, 0.55f, 0.55f), // FlashHider – light grey
            new Color(0.35f, 0.35f, 0.35f), // Barrel – mid grey
            new Color(0.25f, 0.25f, 0.25f), // Receiver – dark grey
            new Color(0.45f, 0.40f, 0.35f), // Bolt – warm dark
        };
        return colors[index % colors.Length];
    }

    // ---------------------------------------------------------------
    // 4. Canvas UI
    // ---------------------------------------------------------------

    static void SetupCanvas(GameObject gunRoot, Camera mainCam)
    {
        // Remove old Canvas if exists
        Canvas existing = Object.FindObjectOfType<Canvas>();
        if (existing != null)
            Undo.DestroyObjectImmediate(existing.gameObject);

        // Canvas root
        GameObject canvasGO = new GameObject("Canvas");
        Undo.RegisterCreatedObjectUndo(canvasGO, "Create Canvas");

        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode         = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight  = 0.5f;

        canvasGO.AddComponent<GraphicRaycaster>();

        // --- EventSystem ---
        if (Object.FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            Undo.RegisterCreatedObjectUndo(es, "Create EventSystem");
            es.AddComponent<UnityEngine.EventSystems.EventSystem>();
            es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }

        // --- Tooltip Panel ---
        GameObject panelGO = CreateUIImage(canvasGO.transform, "TooltipPanel",
            new Vector2(200f, 44f), new Vector2(16f, 16f),
            new Vector2(0f, 0f), new Vector2(0f, 0f));   // anchored bottom-left

        Image panelImg = panelGO.GetComponent<Image>();
        panelImg.color = new Color(0f, 0f, 0f, 0.65f);

        RectTransform panelRect = panelGO.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.zero;
        panelRect.pivot     = Vector2.zero;
        panelRect.anchoredPosition = new Vector2(16f, 16f);
        panelRect.sizeDelta = new Vector2(220f, 44f);

        // Tooltip text (TMP)
        GameObject textGO = new GameObject("TooltipText");
        Undo.RegisterCreatedObjectUndo(textGO, "Create TooltipText");
        textGO.transform.SetParent(panelGO.transform, false);

        TextMeshProUGUI tmpText = textGO.AddComponent<TextMeshProUGUI>();
        tmpText.text      = "Tên bộ phận";
        tmpText.fontSize  = 18f;
        tmpText.color     = Color.white;
        tmpText.alignment = TextAlignmentOptions.MidlineLeft;

        RectTransform textRect = textGO.GetComponent<RectTransform>();
        textRect.anchorMin        = Vector2.zero;
        textRect.anchorMax        = Vector2.one;
        textRect.offsetMin        = new Vector2(8f,  4f);
        textRect.offsetMax        = new Vector2(-8f, -4f);

        panelGO.SetActive(false); // hidden by default

        // --- Button ExplodeAll (top-right) ---
        GameObject btnExplodeGO = CreateButton(canvasGO.transform, "Button_ExplodeAll",
            "Tách tất cả", new Vector2(-120f, -40f));

        // --- Button ResetAll (top-right, below) ---
        GameObject btnResetGO = CreateButton(canvasGO.transform, "Button_ResetAll",
            "Ghép lại", new Vector2(-120f, -90f));

        // --- TooltipController on Canvas ---
        GunPartManager manager = gunRoot.GetComponent<GunPartManager>();

        TooltipController tooltip = Undo.AddComponent<TooltipController>(canvasGO);
        tooltip.gunPartManager = manager;
        tooltip.tooltipPanel   = panelGO.GetComponent<RectTransform>();
        tooltip.tooltipText    = tmpText;
        tooltip.tooltipOffset  = new Vector2(18f, -18f);

        // --- UIController on Canvas ---
        UIController ui = Undo.AddComponent<UIController>(canvasGO);
        ui.gunPartManager   = manager;
        ui.explodeAllButton = btnExplodeGO.GetComponent<Button>();
        ui.resetAllButton   = btnResetGO.GetComponent<Button>();

        Debug.Log("[GunViewer3D] Canvas UI đã được thiết lập.");
    }

    // ---------------------------------------------------------------
    // UI helpers
    // ---------------------------------------------------------------

    static GameObject CreateUIImage(Transform parent, string name,
        Vector2 size, Vector2 anchoredPos, Vector2 anchorMin, Vector2 anchorMax)
    {
        GameObject go = new GameObject(name);
        Undo.RegisterCreatedObjectUndo(go, "Create " + name);
        go.transform.SetParent(parent, false);

        go.AddComponent<Image>();
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin        = anchorMin;
        rt.anchorMax        = anchorMax;
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta        = size;
        return go;
    }

    static GameObject CreateButton(Transform canvasTransform, string name,
        string label, Vector2 anchoredPos)
    {
        GameObject btnGO = new GameObject(name);
        Undo.RegisterCreatedObjectUndo(btnGO, "Create " + name);
        btnGO.transform.SetParent(canvasTransform, false);

        Image btnImg = btnGO.AddComponent<Image>();
        btnImg.color = new Color(0.15f, 0.15f, 0.15f, 0.90f);

        Button btn = btnGO.AddComponent<Button>();
        ColorBlock cb = btn.colors;
        cb.normalColor      = new Color(0.18f, 0.18f, 0.18f);
        cb.highlightedColor = new Color(0.30f, 0.30f, 0.30f);
        cb.pressedColor     = new Color(0.10f, 0.10f, 0.10f);
        btn.colors = cb;

        RectTransform rt = btnGO.GetComponent<RectTransform>();
        rt.anchorMin        = Vector2.one;
        rt.anchorMax        = Vector2.one;
        rt.pivot            = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta        = new Vector2(160f, 40f);

        // TMP label child
        GameObject labelGO = new GameObject("Label");
        Undo.RegisterCreatedObjectUndo(labelGO, "Create " + name + " Label");
        labelGO.transform.SetParent(btnGO.transform, false);

        TextMeshProUGUI tmpLabel = labelGO.AddComponent<TextMeshProUGUI>();
        tmpLabel.text      = label;
        tmpLabel.fontSize  = 16f;
        tmpLabel.color     = Color.white;
        tmpLabel.alignment = TextAlignmentOptions.Center;

        RectTransform labelRect = labelGO.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;

        return btnGO;
    }
}
#endif
