using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.U2D.Sprites;
using UnityEngine;

// Generates the placeholder pixel art (sprites, player animation sheet, background layers),
// the player's animation clips + Animator controller, and the chiptune sounds. Overwrites existing files.
// Run:     unity command run_script --project-path . -- --file Araclar/PlaceholderArt.cs --entry PlaceholderArt.Run --references '["Assembly-CSharp","Assembly-CSharp-Editor","Unity.2D.Sprite.Editor"]'
// Preview: same with --entry PlaceholderArt.Preview --args '["<folder outside Assets>"]' (writes PNGs only, imports nothing)
public static class PlaceholderArt
{
    const string SpriteFolder = "Assets/_Atolye/Sprites";
    const string AudioFolder = "Assets/_Atolye/Audio";
    const string AnimationFolder = "Assets/_Atolye/Animasyon";
    const int SampleRate = 44100;
    const int PixelsPerUnit = 16;

    static Color32 Hex(string hex) { ColorUtility.TryParseHtmlString(hex, out var c); return c; }
    static readonly Color32 Clear = new Color32(0, 0, 0, 0);
    static readonly Color32 OutlineColor = Hex("#1b1f3b");

    // File names are what participants see in the Project window, so they stay Turkish.
    static Dictionary<string, Func<Texture2D>> SingleSprites() => new Dictionary<string, Func<Texture2D>>
    {
        { "Elma", Apple }, { "Diken", Saw }, { "Bayrak", Flag }, { "Zemin", Ground }, { "Toprak", Dirt }, { "Platform", Platform },
        { "Gokyuzu", Sky }, { "Ay", Moon }, { "Bulutlar", Clouds }, { "Daglar", Mountains }, { "Tepeler", Hills },
    };

    public static string Preview(string folder)
    {
        Directory.CreateDirectory(folder);
        foreach (var kv in SingleSprites()) Save(kv.Value(), Path.Combine(folder, kv.Key + ".png"));
        var (sheet, _) = PlayerSheet();
        Save(sheet, Path.Combine(folder, "Oyuncu.png"));
        return "preview written to " + folder;
    }

    public static string Run()
    {
        var log = new StringBuilder();
        Directory.CreateDirectory(SpriteFolder);
        Directory.CreateDirectory(AudioFolder);
        Directory.CreateDirectory(AnimationFolder);

        foreach (var kv in SingleSprites()) Save(kv.Value(), $"{SpriteFolder}/{kv.Key}.png");
        var (playerSheet, frameNames) = PlayerSheet();
        Save(playerSheet, $"{SpriteFolder}/Oyuncu.png");

        WriteWav($"{AudioFolder}/topla.wav", Notes(new[] { (988f, 988f, 0.06f), (1319f, 1319f, 0.22f) }));
        WriteWav($"{AudioFolder}/kazan.wav", Notes(new[] { (523f, 523f, 0.09f), (659f, 659f, 0.09f), (784f, 784f, 0.09f), (1047f, 1047f, 0.4f) }));
        WriteWav($"{AudioFolder}/kaybet.wav", Notes(new[] { (392f, 370f, 0.18f), (330f, 311f, 0.18f), (262f, 196f, 0.5f) }));

        AssetDatabase.Refresh();
        foreach (var name in SingleSprites().Keys)
        {
            ImportAsPixelSprite($"{SpriteFolder}/{name}.png", SpriteImportMode.Single);
            log.Append(name).Append(' ');
        }
        ImportAsPixelSprite($"{SpriteFolder}/Oyuncu.png", SpriteImportMode.Multiple);
        SliceSheet($"{SpriteFolder}/Oyuncu.png", frameNames);
        log.Append($"Oyuncu({frameNames.Count} kare) ");

        BuildPlayerAnimation();
        log.Append("| animasyon | sesler");
        return log.ToString();
    }

    static void Save(Texture2D texture, string path)
    {
        File.WriteAllBytes(path, texture.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(texture);
    }

    static void ImportAsPixelSprite(string path, SpriteImportMode mode)
    {
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = mode;
        var settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteMeshType = SpriteMeshType.FullRect; // required for Tiled draw mode, keeps colliders at full size
        settings.spriteAlignment = (int)SpriteAlignment.Center;
        settings.spritePixelsPerUnit = PixelsPerUnit;
        importer.SetTextureSettings(settings);
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.SaveAndReimport();
    }

    // Slices a horizontal strip of 16×16 frames, keeping sprite IDs stable across reruns.
    static void SliceSheet(string path, List<string> frameNames)
    {
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        var factory = new SpriteDataProviderFactories();
        factory.Init();
        var provider = factory.GetSpriteEditorDataProviderFromObject(importer);
        provider.InitSpriteEditorDataProvider();
        var existing = provider.GetSpriteRects().ToDictionary(r => r.name, r => r.spriteID);
        var rects = frameNames.Select((name, i) => new SpriteRect
        {
            name = name,
            rect = new Rect(i * 16, 0, 16, 16),
            alignment = SpriteAlignment.Center,
            pivot = new Vector2(0.5f, 0.5f),
            spriteID = existing.TryGetValue(name, out var id) ? id : GUID.Generate(),
        }).ToArray();
        provider.SetSpriteRects(rects);
        var nameIds = provider.GetDataProvider<ISpriteNameFileIdDataProvider>();
        nameIds?.SetNameFileIdPairs(rects.Select(r => new SpriteNameFileIdPair(r.name, r.spriteID)));
        provider.Apply();
        importer.SaveAndReimport();
    }

    // ---------- shared drawing ----------

    static Texture2D NewTexture(int width, int height)
    {
        var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
        var pixels = new Color32[width * height];
        for (int i = 0; i < pixels.Length; i++) pixels[i] = Clear;
        texture.SetPixels32(pixels);
        return texture;
    }

    // Draws a dark outline on every opaque pixel that touches transparency.
    static void Outline(Texture2D texture)
    {
        int width = texture.width, height = texture.height;
        var source = texture.GetPixels32();
        var result = (Color32[])source.Clone();
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                if (source[y * width + x].a == 0) continue;
                bool edge = false;
                foreach (var (dx, dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
                {
                    int nx = x + dx, ny = y + dy;
                    if (nx < 0 || ny < 0 || nx >= width || ny >= height || source[ny * width + nx].a == 0) { edge = true; break; }
                }
                if (edge) result[y * width + x] = OutlineColor;
            }
        texture.SetPixels32(result);
        texture.Apply();
    }

    static int Hash(int x, int y) { unchecked { int h = x * 374761393 + y * 668265263; h = (h ^ (h >> 13)) * 1274126177; return h ^ (h >> 16); } }

    static readonly int[,] Bayer4 = { { 0, 8, 2, 10 }, { 12, 4, 14, 6 }, { 3, 11, 1, 9 }, { 15, 7, 13, 5 } };

    // Sum of sines whose periods divide the texture width, so the strip tiles seamlessly.
    static float Ridge(int x, int width, params (float amplitude, int cycles, float phase)[] waves)
    {
        float h = 0f;
        foreach (var (amplitude, cycles, phase) in waves) h += amplitude * Mathf.Sin(2f * Mathf.PI * cycles * x / width + phase);
        return h;
    }

    static void Set(Texture2D t, int x, int y, Color32 c)
    {
        if (x >= 0 && y >= 0 && x < t.width && y < t.height) t.SetPixel(x, y, c);
    }

    // ---------- player (animation sheet) ----------

    struct Pose
    {
        public int bodyW, bodyH, bottom;                   // body size in px; bottom row of the body
        public int nearFootX, nearFootY, farFootX, farFootY; // foot fill: left x relative to the body centre, row
        public int lookY;                                  // pupils: +1 up, 0 ahead, -1 down
        public bool blink, mouthOpen;
    }

    static Pose Stand(int bodyH = 10) => new Pose { bodyW = 10, bodyH = bodyH, bottom = 2, nearFootX = -4, nearFootY = 1, farFootX = 2, farFootY = 1 };

    static (Texture2D sheet, List<string> names) PlayerSheet()
    {
        var frames = new List<(string name, Pose pose)>();
        // Idle: breathe (1 px squash) and blink, 8 fps.
        var idle = new[] { Stand(), Stand(), Stand(), Stand(9), Stand(9), Stand(), Stand(), Stand() };
        idle[7].blink = true;
        for (int i = 0; i < idle.Length; i++) frames.Add(($"Oyuncu_Bekle_{i}", idle[i]));
        // Run: contact (body down, feet apart) / passing (body up, feet under), near and far foot alternate.
        frames.Add(("Oyuncu_Kos_0", new Pose { bodyW = 10, bodyH = 9, bottom = 2, nearFootX = 3, nearFootY = 1, farFootX = -5, farFootY = 2 }));
        frames.Add(("Oyuncu_Kos_1", new Pose { bodyW = 10, bodyH = 10, bottom = 3, nearFootX = 0, nearFootY = 2, farFootX = -2, farFootY = 1 }));
        frames.Add(("Oyuncu_Kos_2", new Pose { bodyW = 10, bodyH = 9, bottom = 2, nearFootX = -5, nearFootY = 2, farFootX = 3, farFootY = 1 }));
        frames.Add(("Oyuncu_Kos_3", new Pose { bodyW = 10, bodyH = 10, bottom = 3, nearFootX = -2, nearFootY = 1, farFootX = 0, farFootY = 2 }));
        // Jump: stretched, feet tucked, looking up. Fall: squashed wide, feet dangling, looking down.
        frames.Add(("Oyuncu_Zipla_0", new Pose { bodyW = 8, bodyH = 11, bottom = 3, nearFootX = -3, nearFootY = 2, farFootX = 1, farFootY = 2, lookY = 1, mouthOpen = true }));
        frames.Add(("Oyuncu_Dus_0", new Pose { bodyW = 12, bodyH = 9, bottom = 3, nearFootX = -5, nearFootY = 1, farFootX = 3, farFootY = 2, lookY = -1, mouthOpen = true }));
        frames.Add(("Oyuncu_Dus_1", new Pose { bodyW = 12, bodyH = 9, bottom = 3, nearFootX = -5, nearFootY = 2, farFootX = 3, farFootY = 1, lookY = -1, mouthOpen = true }));

        var sheet = NewTexture(16 * frames.Count, 16);
        for (int i = 0; i < frames.Count; i++)
        {
            var frame = DrawPlayer(frames[i].pose);
            sheet.SetPixels(i * 16, 0, 16, 16, frame.GetPixels());
            UnityEngine.Object.DestroyImmediate(frame);
        }
        sheet.Apply();
        return (sheet, frames.Select(f => f.name).ToList());
    }

    static Texture2D DrawPlayer(Pose p)
    {
        Color32 body = Hex("#3fbf9a"), light = Hex("#a6f5d6"), shade = Hex("#2a9078");
        Color32 nearFoot = Hex("#4fd6ae"), farFoot = Hex("#2a9078"), white = Hex("#ffffff"), tongue = Hex("#ef476f");
        var t = NewTexture(16, 16);
        const int cx = 8; // body centre column (the body spans cx - w/2 … cx + w/2 - 1)

        float a = p.bodyW / 2f, b = p.bodyH / 2f;
        float centreX = cx - 0.5f, centreY = p.bottom + b - 0.5f;
        for (int y = 0; y < 16; y++)
            for (int x = 0; x < 16; x++)
            {
                float nx = (x - centreX) / a, ny = (y - centreY) / b;
                if (Mathf.Pow(Mathf.Abs(nx), 2.6f) + Mathf.Pow(Mathf.Abs(ny), 2.6f) > 1f) continue;
                Color32 c = body;
                if (ny < -0.5f || (nx > 0.55f && ny < 0.35f)) c = shade;
                if (nx < -0.3f && nx > -0.8f && ny > 0.25f && ny < 0.8f) c = light;
                t.SetPixel(x, y, c);
            }
        t.Apply();
        Outline(t);

        // Feet after the outline pass (a 2 px fill would otherwise turn into outline): far foot first.
        DrawFoot(t, cx + p.farFootX, p.farFootY, farFoot);
        DrawFoot(t, cx + p.nearFootX, p.nearFootY, nearFoot);

        // Face, facing right.
        int eyeBottom = p.bottom + Mathf.RoundToInt(p.bodyH * 0.42f);
        foreach (int ex in new[] { cx - 3, cx + 1 })
        {
            if (p.blink)
            {
                Set(t, ex, eyeBottom + 1, OutlineColor); Set(t, ex + 1, eyeBottom + 1, OutlineColor);
                continue;
            }
            for (int dy = 0; dy < 3; dy++) { Set(t, ex, eyeBottom + dy, white); Set(t, ex + 1, eyeBottom + dy, white); }
            int pupilBottom = p.lookY > 0 ? eyeBottom + 1 : p.lookY < 0 ? eyeBottom : eyeBottom;
            int pupilTop = p.lookY > 0 ? eyeBottom + 2 : p.lookY < 0 ? eyeBottom : eyeBottom + 1;
            for (int y = pupilBottom; y <= pupilTop; y++) Set(t, ex + 1, y, OutlineColor);
        }
        int mouthY = eyeBottom - 2;
        if (p.mouthOpen)
        {
            Set(t, cx - 1, mouthY, OutlineColor); Set(t, cx, mouthY, OutlineColor);
            Set(t, cx - 1, mouthY - 1, tongue); Set(t, cx, mouthY - 1, OutlineColor);
        }
        else
        {
            Set(t, cx - 1, mouthY, OutlineColor); Set(t, cx, mouthY, OutlineColor);
            Set(t, cx - 2, mouthY + 1, OutlineColor); Set(t, cx + 1, mouthY + 1, OutlineColor);
        }
        t.Apply();
        return t;
    }

    static void DrawFoot(Texture2D t, int x, int y, Color32 fill)
    {
        for (int dx = -1; dx <= 2; dx++) Set(t, x + dx, y - 1, OutlineColor);
        Set(t, x - 1, y, OutlineColor); Set(t, x + 2, y, OutlineColor);
        Set(t, x, y, fill); Set(t, x + 1, y, fill);
    }

    // Idle / run loops, single-pose jump, two-frame fall; Speed, Grounded and VerticalSpeed come from Hareket2D.
    static void BuildPlayerAnimation()
    {
        var sprites = AssetDatabase.LoadAllAssetsAtPath($"{SpriteFolder}/Oyuncu.png").OfType<Sprite>().ToDictionary(s => s.name);
        Sprite[] Frames(string prefix) => sprites.Keys.Where(k => k.StartsWith(prefix)).OrderBy(k => int.Parse(k.Substring(prefix.Length))).Select(k => sprites[k]).ToArray();

        var idle = Clip("Oyuncu_Bekle", Frames("Oyuncu_Bekle_"), 8f, true);
        var run = Clip("Oyuncu_Kos", Frames("Oyuncu_Kos_"), 12f, true);
        var jump = Clip("Oyuncu_Zipla", Frames("Oyuncu_Zipla_"), 8f, false);
        var fall = Clip("Oyuncu_Dus", Frames("Oyuncu_Dus_"), 10f, true);

        string path = $"{AnimationFolder}/Oyuncu.controller";
        AssetDatabase.DeleteAsset(path);
        var controller = AnimatorController.CreateAnimatorControllerAtPath(path);
        controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
        controller.AddParameter("Grounded", AnimatorControllerParameterType.Bool);
        controller.AddParameter("VerticalSpeed", AnimatorControllerParameterType.Float);

        var machine = controller.layers[0].stateMachine;
        var idleState = machine.AddState("Bekle"); idleState.motion = idle;
        var runState = machine.AddState("Kos"); runState.motion = run;
        var jumpState = machine.AddState("Zipla"); jumpState.motion = jump;
        var fallState = machine.AddState("Dus"); fallState.motion = fall;
        machine.defaultState = idleState;

        Instant(idleState.AddTransition(runState)).AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
        Instant(runState.AddTransition(idleState)).AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");
        foreach (var airborne in new[] { jumpState, fallState })
            Instant(airborne.AddTransition(idleState)).AddCondition(AnimatorConditionMode.If, 0f, "Grounded");

        var toJump = Instant(machine.AddAnyStateTransition(jumpState));
        toJump.canTransitionToSelf = false;
        toJump.AddCondition(AnimatorConditionMode.IfNot, 0f, "Grounded");
        toJump.AddCondition(AnimatorConditionMode.Greater, 0.1f, "VerticalSpeed");
        var toFall = Instant(machine.AddAnyStateTransition(fallState));
        toFall.canTransitionToSelf = false;
        toFall.AddCondition(AnimatorConditionMode.IfNot, 0f, "Grounded");
        toFall.AddCondition(AnimatorConditionMode.Less, -0.1f, "VerticalSpeed");

        AssetDatabase.SaveAssets();
    }

    static AnimatorStateTransition Instant(AnimatorStateTransition transition)
    {
        transition.hasExitTime = false;
        transition.duration = 0f;
        transition.offset = 0f;
        return transition;
    }

    // Sprite-swap clip; the last frame gets a full frame of time before the loop restarts.
    static AnimationClip Clip(string name, Sprite[] frames, float fps, bool loop)
    {
        string path = $"{AnimationFolder}/{name}.anim";
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (clip == null)
        {
            clip = new AnimationClip();
            AssetDatabase.CreateAsset(clip, path);
        }
        clip.ClearCurves();
        clip.frameRate = fps;
        var keys = frames.Select((s, i) => new ObjectReferenceKeyframe { time = i / fps, value = s }).ToList();
        keys.Add(new ObjectReferenceKeyframe { time = frames.Length / fps, value = frames[frames.Length - 1] });
        AnimationUtility.SetObjectReferenceCurve(clip, EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite"), keys.ToArray());
        var settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = loop;
        AnimationUtility.SetAnimationClipSettings(clip, settings);
        EditorUtility.SetDirty(clip);
        return clip;
    }

    // ---------- props ----------

    static Texture2D Apple()
    {
        var texture = NewTexture(16, 16);
        Color32 red = Hex("#e63946"), dark = Hex("#a4161a"), highlight = Hex("#ff8fa3");
        for (int y = 0; y < 16; y++)
            for (int x = 0; x < 16; x++)
            {
                float dx = (x - 7.5f) / 6.4f, dy = (y - 6.5f) / 5.9f;
                if (dx * dx + dy * dy > 1f) continue;
                if (y >= 11 && Mathf.Abs(x - 7.5f) < 1f) continue; // notch at the top
                Color32 c = red;
                if (dx + dy * -0.3f > 0.45f || dy < -0.6f) c = dark;
                if (dx < -0.25f && dx > -0.65f && dy > 0.15f && dy < 0.6f) c = highlight;
                texture.SetPixel(x, y, c);
            }
        texture.Apply();
        Outline(texture);
        Color32 stem = Hex("#6b4226"), leaf = Hex("#52b788");
        texture.SetPixel(7, 12, stem); texture.SetPixel(8, 13, stem); texture.SetPixel(8, 14, stem);
        texture.SetPixel(9, 13, leaf); texture.SetPixel(10, 13, leaf); texture.SetPixel(10, 14, leaf); texture.SetPixel(11, 14, leaf); texture.SetPixel(9, 14, leaf);
        texture.Apply();
        return texture;
    }

    static Texture2D Saw()
    {
        var texture = NewTexture(16, 16);
        Color32 metal = Hex("#c9d1db"), mid = Hex("#8d99ae"), hub = Hex("#ef233c");
        const int teeth = 8;
        for (int y = 0; y < 16; y++)
            for (int x = 0; x < 16; x++)
            {
                float dx = x - 7.5f, dy = y - 7.5f;
                float radius = Mathf.Sqrt(dx * dx + dy * dy);
                float angle = Mathf.Atan2(dy, dx) / (2f * Mathf.PI) + 0.5f; // 0..1
                float tooth = (angle * teeth) % 1f;                         // 0..1 within one tooth
                float maxRadius = 5.2f + 2.6f * (1f - tooth);
                if (radius > maxRadius) continue;
                texture.SetPixel(x, y, radius < 2.2f ? hub : (radius < 4.4f ? mid : metal));
            }
        texture.Apply();
        Outline(texture);
        return texture;
    }

    static Texture2D Flag()
    {
        var texture = NewTexture(16, 32);
        Color32 pole = Hex("#e0e0e0"), poleShade = Hex("#9aa5b1"), cloth = Hex("#ffd166"), cloth2 = Hex("#f4a261"), gold = Hex("#ffbe0b"), stone = Hex("#6c757d");
        for (int y = 29; y < 31; y++) for (int x = 2; x < 6; x++) texture.SetPixel(x, y, gold);
        for (int y = 0; y < 2; y++) for (int x = 1; x < 7; x++) texture.SetPixel(x, y, stone);
        for (int x = 6; x < 15; x++)
        {
            int wave = (x / 3) % 2;
            for (int y = 18 + wave; y < 28 + wave; y++)
                texture.SetPixel(x, y, ((x + y) / 3) % 2 == 0 ? cloth : cloth2);
        }
        texture.Apply();
        Outline(texture);
        // Pole drawn after the outline pass so it stays light.
        for (int y = 2; y < 29; y++)
        {
            texture.SetPixel(2, y, OutlineColor); texture.SetPixel(3, y, pole); texture.SetPixel(4, y, poleShade);
            if (texture.GetPixel(5, y).a == 0) texture.SetPixel(5, y, OutlineColor);
        }
        texture.Apply();
        return texture;
    }

    static Color32 DirtPixel(int x, int y)
    {
        int h = Hash(x, y) & 15;
        return h == 0 ? Hex("#6f4430") : (h == 1 ? Hex("#a87250") : Hex("#8d5a3b"));
    }

    static Texture2D Ground()
    {
        var texture = NewTexture(16, 16);
        Color32 grassLight = Hex("#7bd389"), grass = Hex("#52b788");
        for (int y = 0; y < 16; y++)
            for (int x = 0; x < 16; x++)
            {
                int row = 15 - y; // from the top
                Color32 c;
                if (row < 2) c = grassLight;
                else if (row < 4 || (row == 4 && (x % 5 == 1 || x % 7 == 3))) c = grass;
                else c = DirtPixel(x, y);
                texture.SetPixel(x, y, c);
            }
        texture.Apply();
        return texture;
    }

    // Fills the space under the ground strip, so a following camera never sees past the floor.
    static Texture2D Dirt()
    {
        var texture = NewTexture(16, 16);
        Color32 deep = Hex("#5a3826");
        for (int y = 0; y < 16; y++)
            for (int x = 0; x < 16; x++)
            {
                var c = DirtPixel(x + 7, y + 3);
                if ((Hash(x + 31, y + 17) & 63) == 0) c = deep;
                texture.SetPixel(x, y, c);
            }
        texture.Apply();
        return texture;
    }

    static Texture2D Platform()
    {
        var texture = NewTexture(16, 16);
        Color32 top = Hex("#e0a96d"), wood = Hex("#c08552"), line = Hex("#8c5a2b");
        for (int y = 0; y < 16; y++)
            for (int x = 0; x < 16; x++)
            {
                int row = 15 - y;
                Color32 c = wood;
                if (row < 2) c = top;
                else if (row == 8 || row == 15 || x == 0) c = line;
                else if ((Hash(x, y) & 31) == 0) c = line;
                texture.SetPixel(x, y, c);
            }
        texture.Apply();
        return texture;
    }

    // ---------- background (dusk; each strip tiles horizontally) ----------

    // Banded dusk gradient, dithered only at the seams between bands, with stars in the upper part.
    static Texture2D Sky()
    {
        const int width = 256, height = 192;
        var bands = new[] { "#0e1230", "#161d45", "#1f2a5c", "#2b3a73", "#3d4c88", "#5c5a96", "#8a6798", "#c2788f", "#ec9a7f" }.Select(Hex).ToArray();
        var texture = NewTexture(width, height);
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                float position = (1f - y / (height - 1f)) * (bands.Length - 1);
                int band = Mathf.Min(bands.Length - 2, Mathf.FloorToInt(position));
                float within = position - band;
                float seam = Mathf.Clamp01((within - 0.65f) / 0.35f); // only the last third of a band dithers
                var c = seam * 16f > Bayer4[x & 3, y & 3] ? bands[band + 1] : bands[band];
                texture.SetPixel(x, y, c);
            }
        Color32 star = Hex("#fff6d5"), dimStar = Hex("#8f9ad8");
        for (int y = height / 2; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                int h = Hash(x * 3 + 11, y * 7 + 5) & 1023;
                if (h < 3) texture.SetPixel(x, y, star);
                else if (h < 9) texture.SetPixel(x, y, dimStar);
                else if (h == 9 && x > 1 && x < width - 2 && y < height - 2) // a few twinkly crosses
                {
                    texture.SetPixel(x, y, star);
                    texture.SetPixel(x - 1, y, dimStar); texture.SetPixel(x + 1, y, dimStar);
                    texture.SetPixel(x, y - 1, dimStar); texture.SetPixel(x, y + 1, dimStar);
                }
            }
        texture.Apply();
        return texture;
    }

    static Texture2D Moon()
    {
        var texture = NewTexture(16, 16);
        Color32 face = Hex("#fbf3d0"), shade = Hex("#e4d6a2"), crater = Hex("#d2c189");
        for (int y = 0; y < 16; y++)
            for (int x = 0; x < 16; x++)
            {
                float dx = x - 7.5f, dy = y - 7.5f;
                if (dx * dx + dy * dy > 6.3f * 6.3f) continue;
                var c = dx + dy * -0.4f > 3.2f ? shade : face;
                texture.SetPixel(x, y, c);
            }
        foreach (var (x, y) in new[] { (5, 9), (6, 9), (9, 5), (10, 6), (8, 11), (4, 5) }) texture.SetPixel(x, y, crater);
        texture.Apply();
        return texture;
    }

    static Texture2D Clouds()
    {
        const int width = 256, height = 48;
        Color32 top = Hex("#f6d7df"), body = Hex("#d9b3cf"), bottom = Hex("#a98fbe");
        var texture = NewTexture(width, height);
        // (centre x, base y, puff radii) for three clouds of different sizes
        var clouds = new[] { (40, 12, new[] { 7, 10, 8, 6 }), (140, 22, new[] { 5, 7, 6 }), (210, 9, new[] { 6, 9, 11, 8, 5 }) };
        foreach (var (cx, baseY, puffs) in clouds)
        {
            int span = puffs.Sum(r => r) + puffs.Length;
            int x0 = cx - span / 2;
            int px = x0;
            foreach (int r in puffs)
            {
                int pcx = px + r;
                for (int y = baseY; y < baseY + r * 2; y++)
                    for (int x = pcx - r; x <= pcx + r; x++)
                    {
                        float dx = x - pcx, dy = y - baseY;
                        if (dx * dx + dy * dy > r * r) continue;
                        int wx = ((x % width) + width) % width;
                        if (y < 0 || y >= height) continue;
                        Color32 c = dy < 2 ? bottom : (dy > r * 0.6f ? top : body);
                        texture.SetPixel(wx, y, c);
                    }
                px += r + 1;
            }
        }
        texture.Apply();
        return texture;
    }

    // Far mountains: pointy peaks with a lit left face and a shaded right face, snow on the tall ones;
    // solid below so a rising camera never sees under them.
    static Texture2D Mountains()
    {
        const int width = 256, height = 128;
        Color32 baseColor = Hex("#2c335e"), lit = Hex("#3c4680"), shadow = Hex("#232a4f"), snow = Hex("#cdd5f3"), snowShade = Hex("#9aa3d1");
        var peaks = new[] { (x: 18, h: 104, s: 0.95f), (x: 66, h: 84, s: 1.15f), (x: 116, h: 114, s: 0.85f), (x: 166, h: 88, s: 1.2f), (x: 206, h: 100, s: 1f), (x: 240, h: 80, s: 1.1f) };
        var texture = NewTexture(width, height);
        for (int x = 0; x < width; x++)
        {
            // the highest peak at this column decides the silhouette and which face we are on
            int top = 0, signedDistance = 0, peakHeight = 0;
            foreach (var peak in peaks)
            {
                int d = ((x - peak.x) % width + width + width / 2) % width - width / 2; // wrap-around distance
                int h = Mathf.RoundToInt(peak.h - peak.s * Mathf.Abs(d)) + ((Hash(x, 5) & 3) == 0 ? -1 : 0);
                if (h > top) { top = h; signedDistance = d; peakHeight = peak.h; }
            }
            int snowDepth = peakHeight > 95 ? (peakHeight - 95) / 2 + 3 : 0;
            for (int y = 0; y <= top; y++)
            {
                int depth = top - y;
                Color32 c = baseColor;
                if (depth < 16 + (Hash(x, y) & 1)) c = signedDistance < 0 ? lit : shadow;
                if (depth < snowDepth - Mathf.Abs(signedDistance) / 3) c = signedDistance < 0 ? snow : snowShade;
                texture.SetPixel(x, y, c);
            }
        }
        texture.Apply();
        return texture;
    }

    // Near hills with a row of pine silhouettes; solid below for the same reason as the mountains.
    static Texture2D Hills()
    {
        const int width = 192, height = 80;
        Color32 hill = Hex("#1d4a52"), hillTop = Hex("#2a6a66"), pine = Hex("#163a43"), pineLight = Hex("#245a58");
        var texture = NewTexture(width, height);
        int Top(int x) => Mathf.RoundToInt(48 + Ridge(x, width, (6f, 2, 1f), (3f, 5, 0f), (1f, 13, 2f)));
        for (int x = 0; x < width; x++)
        {
            int top = Top(x);
            for (int y = 0; y <= top; y++) texture.SetPixel(x, y, top - y < 2 ? hillTop : hill);
        }
        for (int tx = 6; tx < width; tx += 13 + (Hash(tx, 3) & 7))
        {
            int treeHeight = 7 + (Hash(tx, 9) & 3);
            int baseY = Top(tx) - 1;
            for (int row = 0; row < treeHeight; row++)
            {
                int half = (treeHeight - row) / 2;
                for (int dx = -half; dx <= half; dx++)
                {
                    int x = ((tx + dx) % width + width) % width;
                    texture.SetPixel(x, baseY + row, dx == -half ? pineLight : pine);
                }
            }
        }
        texture.Apply();
        return texture;
    }

    // ---------- audio ----------

    static float[] Notes((float startHz, float endHz, float seconds)[] notes, float volume = 0.35f)
    {
        var samples = new List<float>();
        double phase = 0;
        foreach (var (startHz, endHz, seconds) in notes)
        {
            int count = (int)(seconds * SampleRate);
            for (int i = 0; i < count; i++)
            {
                float t = (float)i / count;
                float frequency = Mathf.Lerp(startHz, endHz, t);
                phase += 2 * Math.PI * frequency / SampleRate;
                float sine = (float)Math.Sin(phase);
                float wave = 0.55f * sine + 0.45f * (float)Math.Tanh(4 * sine); // soft square
                float envelope = Mathf.Min(1f, i / (0.004f * SampleRate)) * Mathf.Exp(-3.2f * t);
                samples.Add(wave * envelope * volume);
            }
        }
        return samples.ToArray();
    }

    static void WriteWav(string path, float[] samples)
    {
        using (var stream = new FileStream(path, FileMode.Create))
        using (var writer = new BinaryWriter(stream))
        {
            int dataLength = samples.Length * 2;
            writer.Write(Encoding.ASCII.GetBytes("RIFF")); writer.Write(36 + dataLength); writer.Write(Encoding.ASCII.GetBytes("WAVE"));
            writer.Write(Encoding.ASCII.GetBytes("fmt ")); writer.Write(16); writer.Write((short)1); writer.Write((short)1);
            writer.Write(SampleRate); writer.Write(SampleRate * 2); writer.Write((short)2); writer.Write((short)16);
            writer.Write(Encoding.ASCII.GetBytes("data")); writer.Write(dataLength);
            foreach (var sample in samples) writer.Write((short)Mathf.Clamp(sample * 32767f, -32768f, 32767f));
        }
    }
}
