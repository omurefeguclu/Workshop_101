using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Workshop;
using Workshop.EditorTools;
using Object = UnityEngine.Object;

// Builds the prefabs, the panel's WorkshopConfig asset, 01-Baslangic, the answer scenes and 02-Bolum.
// Answer scenes are built "by hand" (plain AddComponent, the same steps as the task cards),
// independently of WorkshopInstaller, so the panel can be tested against them.
// WARNING: rebuilds every scene from scratch; manual edits in those scenes are lost.
// Run: unity command run_script --project-path . -- --file Araclar/SceneBuilder.cs --entry SceneBuilder.Run
public static class SceneBuilder
{
    const string Root = "Assets/_Atolye";
    const string PrefabFolder = Root + "/Prefabs";
    const string SceneFolder = Root + "/Scenes";
    const int GroundLayer = 6, UiLayer = 5;
    static readonly StringBuilder log = new StringBuilder();

    // ---------------- layout ----------------

    class Layout
    {
        public Vector2 player, apple, flag, spawner;
        public Vector2[] fixedPlatforms, extraApples, spikes;
        public (Vector2 platform, Vector2 a, Vector2 b)[] movingPlatforms;
    }

    // 01-Baslangic and the answer scenes. Fits a 16:10 screen at orthographic size 5 (x −7.5…7.5).
    static Layout FirstLevel() => new Layout
    {
        player = new Vector2(-6.5f, -2f),
        apple = new Vector2(-4.5f, -1.5f),
        fixedPlatforms = new[] { new Vector2(-3.5f, 0.3f), new Vector2(4.5f, -0.8f) },
        extraApples = new[] { new Vector2(-3.5f, 1.6f), new Vector2(4.5f, 0.4f), new Vector2(0.4f, -1.5f), new Vector2(6.3f, -1.5f) },
        spikes = new[] { new Vector2(-1.2f, -2f), new Vector2(2.2f, -2f), new Vector2(5.0f, -2f) },
        flag = new Vector2(7.1f, -1.5f),
        spawner = new Vector2(0f, 6f),
        movingPlatforms = new[] { (new Vector2(0.5f, 2.2f), new Vector2(-0.5f, 2.2f), new Vector2(2.8f, 2.2f)) },
    };

    // 02-Bolum: apples up high, a horizontal platform and a vertical lift.
    static Layout SecondLevel() => new Layout
    {
        player = new Vector2(-6.5f, -2f),
        apple = new Vector2(-2.3f, 1.5f),
        // 1.1 units between the lift (right edge −4.9) and this platform, so you can stand between them and jump up.
        fixedPlatforms = new[] { new Vector2(-2.3f, 0.2f), new Vector2(5.2f, 0.6f) },
        extraApples = new[] { new Vector2(-6.4f, 4.5f), new Vector2(1.4f, 3.6f), new Vector2(5.2f, 1.9f), new Vector2(6.0f, -1.5f) },
        spikes = new[] { new Vector2(0.4f, -2f), new Vector2(2.2f, -2f), new Vector2(4.0f, -2f) },
        flag = new Vector2(7.1f, -1.5f),
        spawner = new Vector2(0f, 6f),
        movingPlatforms = new[]
        {
            (new Vector2(0.2f, 2.4f), new Vector2(0.2f, 2.4f), new Vector2(2.2f, 2.4f)),
            (new Vector2(-6.4f, 0f), new Vector2(-6.4f, 0f), new Vector2(-6.4f, 3.4f)),
        },
    };

    // ---------------- entry ----------------

    public static string Run()
    {
        log.Clear();
        foreach (var folder in new[] { PrefabFolder, PrefabFolder + "/_Panel", SceneFolder, SceneFolder + "/Cevaplar", Root + "/Fizik" })
            Directory.CreateDirectory(folder);
        AssetDatabase.Refresh();

        SetupPhysics();
        BuildPrefabs();
        AssetDatabase.SaveAssets();
        WriteConfig();

        var first = FirstLevel();
        BuildBase(first); SaveScene("01-Baslangic");
        for (int step = 1; step <= 8; step++)
        {
            BuildBase(first); ApplyCardsUpTo(step, first); AddAnswerMarker($"Cevaplar/Adim-{step}");
        }
        BuildBase(first); ApplyCardsUpTo(8, first); AddFullGameExtras(); AddAnswerMarker("Cevaplar/Tam-Oyun");

        var second = SecondLevel();
        BuildBase(second); ApplyCardsUpTo(8, second); AddFullGameExtras(); SaveScene("02-Bolum");

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene($"{SceneFolder}/01-Baslangic.unity", true),
            new EditorBuildSettingsScene($"{SceneFolder}/02-Bolum.unity", true),
        };
        EditorSceneManager.OpenScene($"{SceneFolder}/01-Baslangic.unity");
        AssetDatabase.SaveAssets();
        return log.ToString();
    }

    // ---------------- assets ----------------

    static Sprite LoadSprite(string name) => AssetDatabase.LoadAssetAtPath<Sprite>($"{Root}/Sprites/{name}.png");
    static Sprite LoadSheetSprite(string sheet, string name) =>
        AssetDatabase.LoadAllAssetsAtPath($"{Root}/Sprites/{sheet}.png").OfType<Sprite>().First(s => s.name == name);
    static AudioClip LoadClip(string name) => AssetDatabase.LoadAssetAtPath<AudioClip>($"{Root}/Audio/{name}.wav");
    static GameObject LoadPrefab(string name) => AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabFolder}/{name}.prefab");
    static GameObject PanelApple => AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabFolder}/_Panel/Elma_Panel.prefab");
    static Color Hex(string hex) { ColorUtility.TryParseHtmlString(hex, out var c); return c; }

    // Sets a serialized (Turkish-named) field the way the Inspector would.
    static void SetField(Object component, string field, object value)
    {
        var so = new SerializedObject(component);
        var property = so.FindProperty(field);
        if (property == null) throw new Exception($"{component.GetType().Name}.{field} not found");
        if (value == null) property.objectReferenceValue = null;
        else if (value is Object obj) property.objectReferenceValue = obj;
        else if (value is float f) property.floatValue = f;
        else if (value is int i) property.intValue = i;
        else if (value is bool b) property.boolValue = b;
        else if (value is string s) property.stringValue = s;
        else if (value is Color color) property.colorValue = color;
        else throw new Exception("unsupported type " + value.GetType());
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // Zero-friction default material: the player would otherwise stick to walls and ledges.
    static void SetupPhysics()
    {
        var path = $"{Root}/Fizik/Kaygan.physicsMaterial2D";
        var material = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(path);
        if (material == null)
        {
            material = new PhysicsMaterial2D("Kaygan") { friction = 0f, bounciness = 0f };
            AssetDatabase.CreateAsset(material, path);
        }
        var settings = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/Physics2DSettings.asset")[0]);
        settings.FindProperty("m_DefaultMaterial").objectReferenceValue = material;
        // Snappier than Earth's 9.81: a jump of 15 rises ~4.5 units and lands in about a second.
        settings.FindProperty("m_Gravity").vector2Value = new Vector2(0f, -25f);
        settings.ApplyModifiedPropertiesWithoutUndo();
        log.Append("physics; ");
    }

    static SpriteRenderer AddSprite(GameObject go, string sprite, int sortingOrder, Vector2? tiledSize = null) =>
        AddSprite(go, LoadSprite(sprite), sortingOrder, tiledSize);

    static SpriteRenderer AddSprite(GameObject go, Sprite sprite, int sortingOrder, Vector2? tiledSize = null)
    {
        var renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingOrder = sortingOrder;
        if (tiledSize.HasValue)
        {
            renderer.drawMode = SpriteDrawMode.Tiled;
            renderer.tileMode = SpriteTileMode.Continuous;
            renderer.size = tiledSize.Value;
        }
        return renderer;
    }

    static BoxCollider2D AddBox(GameObject go, Vector2 size, bool autoTiling)
    {
        var box = go.AddComponent<BoxCollider2D>();
        box.size = size;
        box.autoTiling = autoTiling;
        return box;
    }

    static GameObject SavePrefab(GameObject go, string path)
    {
        var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        log.Append(Path.GetFileNameWithoutExtension(path)).Append(' ');
        return prefab;
    }

    static GameObject NewCanvas(string name, int sortingOrder)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster)) { layer = UiLayer };
        var canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortingOrder;
        var scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        return go;
    }

    static RectTransform PlaceUi(GameObject go, Transform parent, Vector2 anchor, Vector2 position, Vector2 size)
    {
        go.layer = UiLayer;
        go.transform.SetParent(parent, false);
        var rect = (RectTransform)go.transform;
        rect.anchorMin = anchor; rect.anchorMax = anchor; rect.pivot = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    static TextMeshProUGUI AddText(Transform parent, string name, string text, float fontSize, TextAlignmentOptions alignment, Vector2 anchor, Vector2 position, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform));
        PlaceUi(go, parent, anchor, position, size);
        var label = go.AddComponent<TextMeshProUGUI>();
        label.font = TMP_Settings.defaultFontAsset;
        label.text = text;
        label.fontSize = fontSize;
        label.alignment = alignment;
        label.color = Color.white;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.raycastTarget = false;
        return label;
    }

    static void BuildPrefabs()
    {
        // Spike: Rigidbody 2D so it can fall from the spawner; Tehlike comes ready (PLAN §9.1).
        var spike = new GameObject("Diken");
        AddSprite(spike, "Diken", 1);
        spike.AddComponent<CircleCollider2D>().radius = 0.42f;
        var spikeBody = spike.AddComponent<Rigidbody2D>();
        spikeBody.constraints = RigidbodyConstraints2D.FreezeRotation;
        spikeBody.linearDamping = 3f;
        spike.AddComponent<Tehlike>();
        SavePrefab(spike, $"{PrefabFolder}/Diken.prefab");

        var flag = new GameObject("Bayrak");
        AddSprite(flag, "Bayrak", 1);
        AddBox(flag, new Vector2(0.8f, 2f), false).isTrigger = true;
        SavePrefab(flag, $"{PrefabFolder}/Bayrak.prefab");

        var platform = new GameObject("Platform") { layer = GroundLayer };
        AddSprite(platform, "Platform", 0, new Vector2(3f, 1f));
        AddBox(platform, new Vector2(3f, 1f), true);
        platform.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
        SavePrefab(platform, $"{PrefabFolder}/Platform.prefab");

        var pointA = new GameObject("NoktaA");
        SetField(pointA.AddComponent<NoktaIsareti>(), "renk", new Color(1f, 0.85f, 0.2f));
        SavePrefab(pointA, $"{PrefabFolder}/NoktaA.prefab");
        var pointB = new GameObject("NoktaB");
        SetField(pointB.AddComponent<NoktaIsareti>(), "renk", new Color(1f, 0.5f, 0.2f));
        SavePrefab(pointB, $"{PrefabFolder}/NoktaB.prefab");

        var spawner = new GameObject("Uretici");
        spawner.transform.position = new Vector3(0f, 6f, 0f);
        spawner.AddComponent<Uretici>();
        SavePrefab(spawner, $"{PrefabFolder}/Uretici.prefab");

        // UI_Skor: Skor ready, its Metin field left empty (the participant binds it).
        var scoreUi = NewCanvas("UI_Skor", 0);
        scoreUi.AddComponent<Skor>();
        var icon = new GameObject("SkorSimgesi", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        PlaceUi(icon, scoreUi.transform, new Vector2(1f, 1f), new Vector2(-200f, -28f), new Vector2(72f, 72f));
        var iconImage = icon.GetComponent<Image>();
        iconImage.sprite = LoadSprite("Elma"); iconImage.preserveAspect = true; iconImage.raycastTarget = false;
        AddText(scoreUi.transform, "SkorMetni", "0", 64, TextAlignmentOptions.MidlineLeft, new Vector2(1f, 1f), new Vector2(-40f, -24f), new Vector2(150f, 80f));
        SavePrefab(scoreUi, $"{PrefabFolder}/UI_Skor.prefab");

        // UI_Sure: Zamanlayici ready with its Metin bound.
        var timerUi = NewCanvas("UI_Sure", 0);
        var timer = timerUi.AddComponent<Zamanlayici>();
        SetField(timer, "metin", AddText(timerUi.transform, "SureMetni", "30", 64, TextAlignmentOptions.Midline, new Vector2(0.5f, 1f), new Vector2(0f, -24f), new Vector2(240f, 80f)));
        SavePrefab(timerUi, $"{PrefabFolder}/UI_Sure.prefab");

        // UI_Can: only used by the Merkeze card (hazard group).
        var livesUi = NewCanvas("UI_Can", 0);
        var lives = livesUi.AddComponent<Can>();
        var livesText = AddText(livesUi.transform, "CanMetni", "♥♥♥", 64, TextAlignmentOptions.MidlineLeft, new Vector2(0f, 1f), new Vector2(40f, -24f), new Vector2(400f, 80f));
        livesText.color = Hex("#ef476f");
        SetField(lives, "metin", livesText);
        SavePrefab(livesUi, $"{PrefabFolder}/UI_Can.prefab");

        BuildResultPanel("Panel_Kazandin", "KAZANDIN", Hex("#ffd166"));
        BuildResultPanel("Panel_Kaybettin", "KAYBETTİN", Hex("#ef476f"));

        // The apple the panel places: same as the Elma prefab a participant makes in card 2.
        var apple = new GameObject("Elma_Panel");
        AddSprite(apple, "Elma", 1);
        var appleTrigger = apple.AddComponent<CircleCollider2D>();
        appleTrigger.radius = 0.4f;
        appleTrigger.isTrigger = true;
        apple.AddComponent<Toplanabilir>();
        SavePrefab(apple, $"{PrefabFolder}/_Panel/Elma_Panel.prefab");
    }

    static void BuildResultPanel(string name, string title, Color titleColor)
    {
        var root = NewCanvas(name, 10);
        root.AddComponent<SahneYukle>();
        root.AddComponent<TusIleYukle>();
        var panel = new GameObject("Panel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image)) { layer = UiLayer };
        panel.transform.SetParent(root.transform, false);
        var rect = (RectTransform)panel.transform;
        rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero;
        panel.GetComponent<Image>().color = new Color(0.05f, 0.06f, 0.12f, 0.75f);
        var heading = AddText(panel.transform, "Baslik", title, 150, TextAlignmentOptions.Midline, new Vector2(0.5f, 0.5f), new Vector2(0f, 50f), new Vector2(1600f, 220f));
        heading.color = titleColor;
        heading.fontStyle = FontStyles.Bold;
        AddText(panel.transform, "Ipucu", "R: baştan", 52, TextAlignmentOptions.Midline, new Vector2(0.5f, 0.5f), new Vector2(0f, -100f), new Vector2(1000f, 90f));
        root.SetActive(false);
        SavePrefab(root, $"{PrefabFolder}/{name}.prefab");
    }

    static void WriteConfig()
    {
        var config = AssetDatabase.LoadAssetAtPath<WorkshopConfig>(WorkshopConfig.AssetPath);
        if (config == null)
        {
            config = ScriptableObject.CreateInstance<WorkshopConfig>();
            AssetDatabase.CreateAsset(config, WorkshopConfig.AssetPath);
        }
        // Reset values to the class defaults (WorkshopConfig.cs is the source of truth), then fill references.
        var defaults = ScriptableObject.CreateInstance<WorkshopConfig>();
        EditorUtility.CopySerialized(defaults, config);
        Object.DestroyImmediate(defaults);
        config.name = Path.GetFileNameWithoutExtension(WorkshopConfig.AssetPath);
        config.spike = LoadPrefab("Diken"); config.flag = LoadPrefab("Bayrak"); config.platform = LoadPrefab("Platform");
        config.pointA = LoadPrefab("NoktaA"); config.pointB = LoadPrefab("NoktaB");
        config.scoreUi = LoadPrefab("UI_Skor"); config.timerUi = LoadPrefab("UI_Sure"); config.livesUi = LoadPrefab("UI_Can");
        config.winPanel = LoadPrefab("Panel_Kazandin"); config.losePanel = LoadPrefab("Panel_Kaybettin");
        config.spawner = LoadPrefab("Uretici"); config.panelApple = PanelApple;
        config.collectSound = LoadClip("topla"); config.winSound = LoadClip("kazan"); config.loseSound = LoadClip("kaybet");

        var layout = FirstLevel();
        config.applePositions = layout.extraApples;
        config.spikePositions = layout.spikes;
        config.flagPosition = layout.flag;
        config.spawnerPosition = layout.spawner;
        config.platformPosition = layout.movingPlatforms[0].platform;
        config.pointAPosition = layout.movingPlatforms[0].a;
        config.pointBPosition = layout.movingPlatforms[0].b;
        EditorUtility.SetDirty(config);
        AssetDatabase.SaveAssets();
        log.Append("| config; ");
    }

    // ---------------- scenes ----------------

    // The lifeless starting scene: everything in place, nothing works.
    static void BuildBase(Layout layout)
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var cameraObject = new GameObject("Main Camera") { tag = "MainCamera" };
        cameraObject.transform.position = new Vector3(0f, 0f, -10f);
        var camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 5f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Hex("#0e1230");
        camera.nearClipPlane = 0.3f;
        camera.farClipPlane = 1000f;
        cameraObject.AddComponent<AudioListener>();

        AddBackground();

        // Wider than the walls so a following camera (card 8) still sees floor near the edges.
        var ground = new GameObject("Zemin") { layer = GroundLayer };
        ground.transform.position = new Vector3(0f, -3f, 0f);
        AddSprite(ground, "Zemin", 0, new Vector2(36f, 1f));
        AddBox(ground, new Vector2(36f, 1f), true);
        var dirt = new GameObject("Toprak");
        dirt.transform.SetParent(ground.transform, false);
        dirt.transform.localPosition = new Vector3(0f, -3.5f, 0f);
        AddSprite(dirt, "Toprak", 0, new Vector2(36f, 6f));
        AddWall(ground.transform, "SolDuvar", -8.5f);
        AddWall(ground.transform, "SagDuvar", 8.5f);

        for (int i = 0; i < layout.fixedPlatforms.Length; i++)
        {
            var platform = new GameObject(CopyName("Platform_Sabit", i)) { layer = GroundLayer };
            platform.transform.position = layout.fixedPlatforms[i];
            AddSprite(platform, "Platform", 0, new Vector2(3f, 1f));
            AddBox(platform, new Vector2(3f, 1f), true);
        }

        // Oyuncu comes with its Animator (idle / run / jump / fall); Hareket2D feeds it once card 1 adds it.
        var player = new GameObject("Oyuncu") { tag = "Oyuncu" };
        player.transform.position = layout.player;
        AddSprite(player, LoadSheetSprite("Oyuncu", "Oyuncu_Bekle_0"), 2);
        player.AddComponent<Animator>().runtimeAnimatorController =
            AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>($"{Root}/Animasyon/Oyuncu.controller");

        var apple = new GameObject("Elma");
        apple.transform.position = layout.apple;
        AddSprite(apple, "Elma", 1);
        apple.AddComponent<CircleCollider2D>().radius = 0.4f;

        new GameObject("Baslangic").transform.position = layout.player;

        var record = new GameObject("_Atolye");
        record.AddComponent<WorkshopRecord>();
        record.hideFlags = HideFlags.HideInHierarchy;
    }

    // Dusk sky, moon, clouds, mountains and hills; each layer follows the camera by its own fraction (parallax).
    static void AddBackground()
    {
        var root = new GameObject("Arkaplan");
        AddBackgroundLayer(root, "Gokyuzu", new Vector2(0f, 0.5f), new Vector2(32f, 12f), -100, 1f);
        AddBackgroundLayer(root, "Ay", new Vector2(5.5f, 3.6f), null, -95, 0.97f);
        AddBackgroundLayer(root, "Bulutlar", new Vector2(0f, 2.8f), new Vector2(48f, 3f), -90, 0.92f);
        AddBackgroundLayer(root, "Daglar", new Vector2(0f, -1f), new Vector2(48f, 8f), -80, 0.85f);
        AddBackgroundLayer(root, "Tepeler", new Vector2(0f, -2f), new Vector2(40f, 5f), -70, 0.6f);
    }

    static void AddBackgroundLayer(GameObject root, string name, Vector2 position, Vector2? tiledSize, int sortingOrder, float follow)
    {
        var layer = new GameObject(name);
        layer.transform.SetParent(root.transform, false);
        layer.transform.localPosition = position;
        AddSprite(layer, name, sortingOrder, tiledSize);
        SetField(layer.AddComponent<Paralaks>(), "takip", follow);
    }

    // Invisible walls just outside the view so the player cannot walk off screen (on the Default layer: no wall jumps).
    static void AddWall(Transform parent, string name, float x)
    {
        var wall = new GameObject(name) { layer = 0 };
        wall.transform.SetParent(parent, false);
        wall.transform.localPosition = new Vector3(x, 8f, 0f);
        wall.AddComponent<BoxCollider2D>().size = new Vector2(1f, 20f);
    }

    // Unity's naming for copies: "Elma", "Elma (1)", "Elma (2)"…
    static string CopyName(string baseName, int index) => index == 0 ? baseName : $"{baseName} ({index})";

    static GameObject Find(string name) => WorkshopInstaller.Find(name);

    static List<GameObject> RootsNamed(string baseName) =>
        SceneManager.GetActiveScene().GetRootGameObjects().Where(g => g.name == baseName || g.name.StartsWith(baseName + " (")).ToList();

    static GameObject PlacePrefab(GameObject prefab, Vector2 position, string name)
    {
        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, SceneManager.GetActiveScene());
        go.transform.position = new Vector3(position.x, position.y, prefab.transform.position.z);
        go.name = name;
        return go;
    }

    static GameObject PlaceUiPrefab(GameObject prefab)
    {
        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, SceneManager.GetActiveScene());
        go.name = prefab.name;
        return go;
    }

    static void ApplyCardsUpTo(int step, Layout layout)
    {
        if (step >= 1) Card1Walking();
        if (step >= 2) Card2CollectAndScore(layout);
        if (step >= 3) Card3Hazard(layout);
        if (step >= 4) Card4Finish(layout);
        if (step >= 5) Card5FallingHazard(layout);
        if (step >= 6) Card6MovingPlatform(layout);
        if (step >= 7) Card7Timer();
        if (step >= 8) Card8SoundAndFeel();
    }

    static void Card1Walking()
    {
        var player = Find("Oyuncu");
        player.AddComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeRotation;
        player.AddComponent<BoxCollider2D>();
        SetField(player.AddComponent<Hareket2D>(), "zeminKatmani", 1 << GroundLayer);
    }

    static void Card2CollectAndScore(Layout layout)
    {
        // Elma → Is Trigger + Toplanabilir → prefab → 4 copies. End result: all five are instances of one prefab.
        var original = Find("Elma");
        int siblingIndex = original.transform.GetSiblingIndex();
        Object.DestroyImmediate(original);
        PlacePrefab(PanelApple, layout.apple, "Elma").transform.SetSiblingIndex(siblingIndex);
        for (int i = 0; i < layout.extraApples.Length; i++) PlacePrefab(PanelApple, layout.extraApples[i], $"Elma ({i + 1})");

        var scoreUi = PlaceUiPrefab(LoadPrefab("UI_Skor"));
        SetField(scoreUi.GetComponent<Skor>(), "metin", scoreUi.transform.Find("SkorMetni").GetComponent<TMP_Text>());
    }

    static void Card3Hazard(Layout layout)
    {
        var start = Find("Baslangic").transform;
        for (int i = 0; i < layout.spikes.Length; i++)
            SetField(PlacePrefab(LoadPrefab("Diken"), layout.spikes[i], CopyName("Diken", i)).GetComponent<Tehlike>(), "baslangicNoktasi", start);
    }

    static void Card4Finish(Layout layout)
    {
        var flag = PlacePrefab(LoadPrefab("Bayrak"), layout.flag, "Bayrak");
        var winPanel = PlaceUiPrefab(LoadPrefab("Panel_Kazandin"));
        var finish = flag.AddComponent<Bitis>();
        UnityEventTools.AddBoolPersistentListener(finish.OnTouched, winPanel.SetActive, true);
        EditorUtility.SetDirty(finish);
    }

    static void Card5FallingHazard(Layout layout)
    {
        var spawner = PlacePrefab(LoadPrefab("Uretici"), layout.spawner, "Uretici");
        SetField(spawner.GetComponent<Uretici>(), "prefab", LoadPrefab("Diken"));
    }

    static void Card6MovingPlatform(Layout layout)
    {
        for (int i = 0; i < layout.movingPlatforms.Length; i++)
        {
            var (platformPosition, aPosition, bPosition) = layout.movingPlatforms[i];
            var platform = PlacePrefab(LoadPrefab("Platform"), platformPosition, CopyName("Platform", i));
            var a = PlacePrefab(LoadPrefab("NoktaA"), aPosition, CopyName("NoktaA", i));
            var b = PlacePrefab(LoadPrefab("NoktaB"), bPosition, CopyName("NoktaB", i));
            var mover = platform.AddComponent<HareketliPlatform>();
            SetField(mover, "a", a.transform);
            SetField(mover, "b", b.transform);
        }
    }

    static void Card7Timer()
    {
        var timerUi = PlaceUiPrefab(LoadPrefab("UI_Sure"));
        var losePanel = PlaceUiPrefab(LoadPrefab("Panel_Kaybettin"));
        var timer = timerUi.GetComponent<Zamanlayici>();
        UnityEventTools.AddBoolPersistentListener(timer.OnFinished, losePanel.SetActive, true);
        EditorUtility.SetDirty(timer);
    }

    static void Card8SoundAndFeel()
    {
        foreach (var apple in RootsNamed("Elma")) SetField(apple.GetComponent<Toplanabilir>(), "ses", LoadClip("topla"));

        var flag = Find("Bayrak");
        var sound = flag.AddComponent<SesCal>();
        flag.GetComponent<AudioSource>().playOnAwake = false;
        SetField(sound, "klip", LoadClip("kazan"));
        var finish = flag.GetComponent<Bitis>();
        UnityEventTools.AddVoidPersistentListener(finish.OnTouched, sound.Cal);
        EditorUtility.SetDirty(finish);

        foreach (var spike in RootsNamed("Diken")) spike.AddComponent<Donen>();

        SetField(Find("Main Camera").AddComponent<KameraTakip>(), "hedef", Find("Oyuncu").transform);
    }

    // Tam-Oyun and 02-Bolum: Adim-8 + the Merkeze card's "Tehlike: Can Dusur on", and a win stops the clock.
    static void AddFullGameExtras()
    {
        var livesUi = PlaceUiPrefab(LoadPrefab("UI_Can"));
        var lives = livesUi.GetComponent<Can>();
        UnityEventTools.AddBoolPersistentListener(lives.OnDepleted, Find("Panel_Kaybettin").SetActive, true);
        EditorUtility.SetDirty(lives);
        foreach (var spike in RootsNamed("Diken")) SetField(spike.GetComponent<Tehlike>(), "canDusur", true);

        var finish = Find("Bayrak").GetComponent<Bitis>();
        UnityEventTools.AddVoidPersistentListener(finish.OnTouched, Find("UI_Sure").GetComponent<Zamanlayici>().Durdur);
        EditorUtility.SetDirty(finish);
    }

    // Empty object at the top of the hierarchy so nobody mistakes an answer scene for their own; then saves.
    static void AddAnswerMarker(string sceneName)
    {
        new GameObject(">> CEVAP SAHNESİ — bak, karşılaştır, kendi sahnene dön").transform.SetSiblingIndex(0);
        SaveScene(sceneName);
    }

    static void SaveScene(string name)
    {
        var scene = SceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene, $"{SceneFolder}/{name}.unity")) throw new Exception("could not save " + name);
        log.Append("| ").Append(name).Append(' ');
    }
}
