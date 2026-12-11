using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Workshop.EditorTools
{
    public enum Mechanic { Walking = 1, CollectAndScore, Hazard, Finish, FallingHazard, MovingPlatform, Timer, SoundAndFeel }

    public enum Status { Missing, Partial, Installed }

    // Per mechanic: "check → add only what is missing". Nothing is added blindly:
    // installing twice changes nothing the second time, a half-done step gets completed,
    // prerequisites are installed first, and each install is a single Undo step.
    public static class WorkshopInstaller
    {
        // Names are locked: the object names in 01-Baslangic and the task cards use exactly these.
        public const string PlayerName = "Oyuncu";
        public const string AppleName = "Elma";
        public const string SpikeName = "Diken";
        public const string FlagName = "Bayrak";
        public const string StartName = "Baslangic";
        public const string CameraName = "Main Camera";
        public const string RecordName = "_Atolye";
        public const string ScoreTextName = "SkorMetni";
        public const string TimerTextName = "SureMetni";
        public const int GroundLayer = 6;
        public const int AppleCount = 5;

        private static WorkshopConfig config;
        private static bool changed;

        public static string DisplayName(Mechanic m)
        {
            switch (m)
            {
                case Mechanic.Walking: return "Karakter yürüme";
                case Mechanic.CollectAndScore: return "Toplama ve skor";
                case Mechanic.Hazard: return "Tehlike";
                case Mechanic.Finish: return "Bitiş";
                case Mechanic.FallingHazard: return "Düşen engel";
                case Mechanic.MovingPlatform: return "Hareketli platform";
                case Mechanic.Timer: return "Süre";
                case Mechanic.SoundAndFeel: return "Ses ve his";
                default: return m.ToString();
            }
        }

        public static IEnumerable<Mechanic> Prerequisites(Mechanic m)
        {
            switch (m)
            {
                case Mechanic.FallingHazard: return new[] { Mechanic.Hazard };
                case Mechanic.MovingPlatform: return new[] { Mechanic.Walking };
                case Mechanic.Timer: return new[] { Mechanic.CollectAndScore };
                case Mechanic.SoundAndFeel: return new[] { Mechanic.CollectAndScore, Mechanic.Finish };
                default: return Array.Empty<Mechanic>();
            }
        }

        // ---------------- public API ----------------

        public static Status GetStatus(Mechanic m)
        {
            config = WorkshopConfig.Load();
            if (config == null) return Status.Missing;
            var checks = Checks(m);
            int passed = checks.Count(x => x);
            return passed == checks.Count ? Status.Installed : passed == 0 ? Status.Missing : Status.Partial;
        }

        public static bool Install(Mechanic m) => AsUndoGroup($"Atölye: {DisplayName(m)} kur", () => InstallWithoutGroup(m));

        public static bool InstallSelected(IEnumerable<Mechanic> mechanics) =>
            AsUndoGroup("Atölye: seçilenleri kur",
                () => mechanics.OrderBy(x => (int)x).Aggregate(false, (any, x) => InstallWithoutGroup(x) | any));

        public static bool InstallUpTo(int step) =>
            AsUndoGroup($"Atölye: {step}. adıma kadar kur", () =>
                Enumerable.Range(1, Mathf.Clamp(step, 1, 8)).Aggregate(false, (any, i) => InstallWithoutGroup((Mechanic)i) | any));

        public static List<int> InstalledByPanel()
        {
            var record = Record(false);
            return record != null ? new List<int>(record.installedByPanel) : new List<int>();
        }

        // ---------------- installing ----------------

        private static bool AsUndoGroup(string name, Func<bool> work)
        {
            if (Application.isPlaying)
            {
                Debug.LogWarning("Atölye: Play'deyken kurulmaz. Play'i durdur.");
                return false;
            }
            config = WorkshopConfig.Load();
            if (config == null) return false;

            Undo.IncrementCurrentGroup();
            int group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName(name);
            bool result = work();
            Undo.CollapseUndoOperations(group);
            if (result) EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            return result;
        }

        private static bool InstallWithoutGroup(Mechanic m)
        {
            bool any = false;
            foreach (var prerequisite in Prerequisites(m)) any |= InstallWithoutGroup(prerequisite);

            changed = false;
            switch (m)
            {
                case Mechanic.Walking: InstallWalking(); break;
                case Mechanic.CollectAndScore: InstallCollectAndScore(); break;
                case Mechanic.Hazard: InstallHazard(); break;
                case Mechanic.Finish: InstallFinish(); break;
                case Mechanic.FallingHazard: InstallFallingHazard(); break;
                case Mechanic.MovingPlatform: InstallMovingPlatform(); break;
                case Mechanic.Timer: InstallTimer(); break;
                case Mechanic.SoundAndFeel: InstallSoundAndFeel(); break;
            }
            if (changed) AddToRecord(m);
            return any | changed;
        }

        private static void InstallWalking()
        {
            var player = Require(PlayerName);
            if (player == null) return;

            var body = AddIfMissing<Rigidbody2D>(player);
            if ((body.constraints & RigidbodyConstraints2D.FreezeRotation) == 0)
            {
                Undo.RecordObject(body, "Atölye");
                body.constraints |= RigidbodyConstraints2D.FreezeRotation;
                changed = true;
            }
            AddIfMissing<BoxCollider2D>(player);
            bool isNew = player.GetComponent<Hareket2D>() == null;
            var movement = AddIfMissing<Hareket2D>(player);
            if (isNew)
            {
                SetField(movement, "hiz", p => true, p => p.floatValue = config.walkSpeed);
                SetField(movement, "ziplamaGucu", p => true, p => p.floatValue = config.jumpForce);
            }
            SetField(movement, "zeminKatmani", p => p.intValue == 0, p => p.intValue = 1 << GroundLayer);
        }

        private static void InstallCollectAndScore()
        {
            var apples = Apples();
            foreach (var apple in apples) PrepareApple(apple);

            int missing = AppleCount - apples.Count;
            foreach (var position in config.applePositions)
            {
                if (missing <= 0) break;
                if (apples.Any(a => Vector2.Distance(a.transform.position, position) < 0.3f)) continue;
                PrepareApple(Place(config.panelApple, position, NextFreeName(AppleName)));
                missing--;
            }

            var score = AllInScene<Skor>().FirstOrDefault();
            if (score == null) score = Place(config.scoreUi, config.scoreUi.transform.position, config.scoreUi.name).GetComponent<Skor>();
            var text = FindChild(score.transform, ScoreTextName)?.GetComponent<TMP_Text>();
            BindIfEmpty(score, "metin", text);
        }

        private static void PrepareApple(GameObject apple)
        {
            var trigger = apple.GetComponent<Collider2D>();
            if (trigger == null) trigger = AddIfMissing<CircleCollider2D>(apple);
            if (!trigger.isTrigger)
            {
                Undo.RecordObject(trigger, "Atölye");
                trigger.isTrigger = true;
                changed = true;
            }
            bool isNew = apple.GetComponent<Toplanabilir>() == null;
            var collectible = AddIfMissing<Toplanabilir>(apple);
            if (isNew) SetField(collectible, "puan", p => true, p => p.intValue = config.applePoints);
        }

        private static void InstallHazard()
        {
            var start = Require(StartName);
            if (start == null) return;

            var spikes = Spikes();
            if (spikes.Count == 0)
                foreach (var position in config.spikePositions)
                    spikes.Add(Place(config.spike, position, NextFreeName(SpikeName)));

            foreach (var spike in spikes)
            {
                var hazard = AddIfMissing<Tehlike>(spike);
                BindIfEmpty(hazard, "baslangicNoktasi", start.transform);
            }
        }

        private static void InstallFinish()
        {
            var flag = PlaceOnce(config.flag, config.flagPosition, FlagName);
            var panel = PlaceOnce(config.winPanel, config.winPanel.transform.position, config.winPanel.name);
            var finish = AddIfMissing<Bitis>(flag);
            AddBoolListener(finish, finish.OnTouched, panel, "SetActive", panel.SetActive, true);
        }

        private static void InstallFallingHazard()
        {
            var spawnerObject = PlaceOnce(config.spawner, config.spawnerPosition, config.spawner.name);
            var spawner = AddIfMissing<Uretici>(spawnerObject);
            BindIfEmpty(spawner, "prefab", config.spike);
        }

        private static void InstallMovingPlatform()
        {
            var platform = PlaceOnce(config.platform, config.platformPosition, config.platform.name);
            var a = PlaceOnce(config.pointA, config.pointAPosition, config.pointA.name);
            var b = PlaceOnce(config.pointB, config.pointBPosition, config.pointB.name);
            var mover = AddIfMissing<HareketliPlatform>(platform);
            BindIfEmpty(mover, "a", a.transform);
            BindIfEmpty(mover, "b", b.transform);
        }

        private static void InstallTimer()
        {
            var ui = PlaceOnce(config.timerUi, config.timerUi.transform.position, config.timerUi.name);
            var timer = AddIfMissing<Zamanlayici>(ui);
            BindIfEmpty(timer, "metin", FindChild(ui.transform, TimerTextName)?.GetComponent<TMP_Text>());
            var panel = PlaceOnce(config.losePanel, config.losePanel.transform.position, config.losePanel.name);
            AddBoolListener(timer, timer.OnFinished, panel, "SetActive", panel.SetActive, true);
        }

        private static void InstallSoundAndFeel()
        {
            foreach (var collectible in AllInScene<Toplanabilir>())
                BindIfEmpty(collectible, "ses", config.collectSound);

            var flag = FindFlag();
            if (flag != null)
            {
                var sound = AddIfMissing<SesCal>(flag);
                BindIfEmpty(sound, "klip", config.winSound);
                var finish = flag.GetComponent<Bitis>();
                if (finish != null && !HasListener(finish.OnTouched, sound, "Cal"))
                {
                    Undo.RecordObject(finish, "Atölye");
                    UnityEventTools.AddVoidPersistentListener(finish.OnTouched, sound.Cal);
                    EditorUtility.SetDirty(finish);
                    changed = true;
                }
            }

            foreach (var spike in Spikes())
            {
                bool isNew = spike.GetComponent<Donen>() == null;
                var spinner = AddIfMissing<Donen>(spike);
                if (isNew) SetField(spinner, "hiz", p => true, p => p.floatValue = config.spinSpeed);
            }

            var mainCamera = Require(CameraName);
            var player = Require(PlayerName);
            if (mainCamera != null && player != null)
            {
                var follow = AddIfMissing<KameraTakip>(mainCamera);
                BindIfEmpty(follow, "hedef", player.transform);
            }
        }

        // ---------------- status ----------------

        private static List<bool> Checks(Mechanic m)
        {
            var checks = new List<bool>();
            switch (m)
            {
                case Mechanic.Walking:
                {
                    var player = Find(PlayerName);
                    var body = player != null ? player.GetComponent<Rigidbody2D>() : null;
                    var movement = player != null ? player.GetComponent<Hareket2D>() : null;
                    checks.Add(body != null);
                    checks.Add(body != null && (body.constraints & RigidbodyConstraints2D.FreezeRotation) != 0);
                    checks.Add(player != null && player.GetComponent<BoxCollider2D>() != null);
                    checks.Add(movement != null);
                    checks.Add(movement != null && Property(movement, "zeminKatmani").intValue != 0);
                    break;
                }
                case Mechanic.CollectAndScore:
                {
                    var apples = Apples();
                    var score = AllInScene<Skor>().FirstOrDefault();
                    checks.Add(apples.Count >= AppleCount);
                    checks.Add(apples.Count > 0 && apples.All(a => a.GetComponent<Toplanabilir>() != null));
                    checks.Add(apples.Count > 0 && apples.All(a => a.GetComponent<Collider2D>() != null && a.GetComponent<Collider2D>().isTrigger));
                    checks.Add(score != null);
                    checks.Add(score != null && Property(score, "metin").objectReferenceValue != null);
                    break;
                }
                case Mechanic.Hazard:
                {
                    var spikes = Spikes();
                    checks.Add(spikes.Count > 0);
                    checks.Add(spikes.Count > 0 && spikes.All(s => s.GetComponent<Tehlike>() != null));
                    checks.Add(spikes.Count > 0 && spikes.All(s => s.GetComponent<Tehlike>() != null
                        && Property(s.GetComponent<Tehlike>(), "baslangicNoktasi").objectReferenceValue != null));
                    break;
                }
                case Mechanic.Finish:
                {
                    var flag = FindFlag();
                    var panel = InstanceOrNamed(config.winPanel);
                    var finish = flag != null ? flag.GetComponent<Bitis>() : null;
                    checks.Add(flag != null);
                    checks.Add(panel != null);
                    checks.Add(finish != null);
                    checks.Add(finish != null && panel != null && HasListener(finish.OnTouched, panel, "SetActive"));
                    break;
                }
                case Mechanic.FallingHazard:
                {
                    var spawner = AllInScene<Uretici>().FirstOrDefault();
                    checks.Add(spawner != null);
                    checks.Add(spawner != null && Property(spawner, "prefab").objectReferenceValue != null);
                    break;
                }
                case Mechanic.MovingPlatform:
                {
                    var mover = AllInScene<HareketliPlatform>().FirstOrDefault();
                    checks.Add(InstanceOrNamed(config.platform) != null);
                    checks.Add(mover != null);
                    checks.Add(mover != null && Property(mover, "a").objectReferenceValue != null && Property(mover, "b").objectReferenceValue != null);
                    break;
                }
                case Mechanic.Timer:
                {
                    var timer = AllInScene<Zamanlayici>().FirstOrDefault();
                    var panel = InstanceOrNamed(config.losePanel);
                    checks.Add(timer != null);
                    checks.Add(panel != null);
                    checks.Add(timer != null && panel != null && HasListener(timer.OnFinished, panel, "SetActive"));
                    break;
                }
                case Mechanic.SoundAndFeel:
                {
                    var collectibles = AllInScene<Toplanabilir>();
                    var flag = FindFlag();
                    var sound = flag != null ? flag.GetComponent<SesCal>() : null;
                    var finish = flag != null ? flag.GetComponent<Bitis>() : null;
                    var spikes = Spikes();
                    var mainCamera = Find(CameraName);
                    var follow = mainCamera != null ? mainCamera.GetComponent<KameraTakip>() : null;
                    checks.Add(collectibles.Count > 0 && collectibles.All(c => Property(c, "ses").objectReferenceValue != null));
                    checks.Add(sound != null && Property(sound, "klip").objectReferenceValue != null);
                    checks.Add(sound != null && finish != null && HasListener(finish.OnTouched, sound, "Cal"));
                    if (spikes.Count > 0) checks.Add(spikes.All(s => s.GetComponent<Donen>() != null)); // skipped until mechanic 3 exists
                    checks.Add(follow != null && Property(follow, "hedef").objectReferenceValue != null);
                    break;
                }
            }
            return checks;
        }

        // ---------------- helpers ----------------

        private static IEnumerable<GameObject> Roots() => SceneManager.GetActiveScene().GetRootGameObjects();

        // Root-based search instead of FindObjectsByType: works on inactive objects and across Unity 6 minor versions.
        private static List<T> AllInScene<T>() where T : Component =>
            Roots().SelectMany(g => g.GetComponentsInChildren<T>(true)).ToList();

        public static GameObject Find(string name)
        {
            foreach (var root in Roots())
            {
                var found = FindChild(root.transform, name);
                if (found != null) return found.gameObject;
            }
            return null;
        }

        private static Transform FindChild(Transform t, string name)
        {
            if (t.name == name) return t;
            foreach (Transform child in t)
            {
                var found = FindChild(child, name);
                if (found != null) return found;
            }
            return null;
        }

        private static GameObject Require(string name)
        {
            var found = Find(name);
            if (found == null) Debug.LogError($"Atölye: sahnede '{name}' yok. Adı değişmiş olabilir; adlar kilitli, eski adına çevir.");
            return found;
        }

        // "Elma", "Elma (1)", "Elma (2)"… — the names Unity gives to copies.
        private static bool MatchesName(GameObject g, string baseName) => g.name == baseName || g.name.StartsWith(baseName + " (");

        private static List<GameObject> InstancesOf(GameObject prefab) =>
            prefab == null
                ? new List<GameObject>()
                : Roots().Where(g => PrefabUtility.GetCorrespondingObjectFromOriginalSource(g) == prefab).ToList();

        private static GameObject InstanceOrNamed(GameObject prefab) =>
            InstancesOf(prefab).FirstOrDefault() ?? Roots().FirstOrDefault(g => prefab != null && MatchesName(g, prefab.name));

        private static List<GameObject> Apples() => Roots().Where(g => MatchesName(g, AppleName)).ToList();

        private static List<GameObject> Spikes() =>
            InstancesOf(config.spike).Union(Roots().Where(g => MatchesName(g, SpikeName))).Distinct().ToList();

        private static GameObject FindFlag() =>
            InstancesOf(config.flag).FirstOrDefault() ?? Roots().FirstOrDefault(g => MatchesName(g, FlagName));

        private static string NextFreeName(string baseName)
        {
            var names = new HashSet<string>(Roots().Select(g => g.name));
            if (!names.Contains(baseName)) return baseName;
            for (int i = 1; ; i++)
                if (!names.Contains($"{baseName} ({i})")) return $"{baseName} ({i})";
        }

        private static T AddIfMissing<T>(GameObject go) where T : Component
        {
            var existing = go.GetComponent<T>();
            if (existing != null) return existing;
            changed = true;
            return Undo.AddComponent<T>(go);
        }

        private static GameObject Place(GameObject prefab, Vector3 position, string name)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, SceneManager.GetActiveScene());
            Undo.RegisterCreatedObjectUndo(go, "Atölye");
            go.transform.position = new Vector3(position.x, position.y, prefab.transform.position.z);
            go.name = name;
            changed = true;
            return go;
        }

        private static GameObject PlaceOnce(GameObject prefab, Vector3 position, string name) =>
            InstanceOrNamed(prefab) ?? Place(prefab, position, name);

        private static SerializedProperty Property(Object component, string field) => new SerializedObject(component).FindProperty(field);

        // Writes through SerializedObject so the result looks exactly like an Inspector edit.
        private static void SetField(Object component, string field, Func<SerializedProperty, bool> shouldWrite, Action<SerializedProperty> write)
        {
            var so = new SerializedObject(component);
            var property = so.FindProperty(field);
            if (property == null)
            {
                Debug.LogError($"Atölye: {component.GetType().Name} içinde '{field}' alanı yok.");
                return;
            }
            if (!shouldWrite(property)) return;
            write(property);
            if (so.ApplyModifiedProperties()) changed = true;
        }

        private static void BindIfEmpty(Object component, string field, Object value)
        {
            if (value == null) return;
            SetField(component, field, p => p.objectReferenceValue == null, p => p.objectReferenceValue = value);
        }

        private static bool HasListener(UnityEventBase unityEvent, Object target, string method)
        {
            for (int i = 0; i < unityEvent.GetPersistentEventCount(); i++)
                if (unityEvent.GetPersistentTarget(i) == target && unityEvent.GetPersistentMethodName(i) == method) return true;
            return false;
        }

        private static void AddBoolListener(Component owner, UnityEventBase unityEvent, Object target, string method, UnityAction<bool> call, bool argument)
        {
            if (HasListener(unityEvent, target, method)) return;
            Undo.RecordObject(owner, "Atölye");
            UnityEventTools.AddBoolPersistentListener(unityEvent, call, argument);
            EditorUtility.SetDirty(owner);
            changed = true;
        }

        private static WorkshopRecord Record(bool create)
        {
            var root = Roots().FirstOrDefault(g => g.name == RecordName);
            if (root == null)
            {
                if (!create) return null;
                root = new GameObject(RecordName) { hideFlags = HideFlags.HideInHierarchy };
                Undo.RegisterCreatedObjectUndo(root, "Atölye");
            }
            var record = root.GetComponent<WorkshopRecord>();
            if (record == null && create) record = Undo.AddComponent<WorkshopRecord>(root);
            return record;
        }

        private static void AddToRecord(Mechanic m)
        {
            var record = Record(true);
            if (record.installedByPanel.Contains((int)m)) return;
            Undo.RecordObject(record, "Atölye");
            record.installedByPanel.Add((int)m);
            record.installedByPanel.Sort();
            EditorUtility.SetDirty(record);
        }
    }
}
