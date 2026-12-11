using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Workshop.EditorTools
{
    // Atölye → Hızlı Kurulum Paneli: installs the mechanics of groups that did not form, in one click (end of session),
    // and "Bu adıma kadar kur" catches up someone who fell behind (only with a helper's OK).
    public class SetupPanelWindow : EditorWindow
    {
        private static readonly string[] WorkshopScenes = { "01-Baslangic", "02-Bolum" };

        private readonly bool[] selected = new bool[9];
        private readonly Status[] statuses = new Status[9];
        private int catchUpStep = 4;
        private GUIStyle missingStyle, partialStyle, installedStyle;

        [MenuItem("Atölye/Hızlı Kurulum Paneli")]
        private static void Open()
        {
            var window = GetWindow<SetupPanelWindow>("Hızlı Kurulum Paneli");
            window.minSize = new Vector2(300, 360);
        }

        [MenuItem("Atölye/Kaydı Göster")]
        private static void LogRecord()
        {
            var installed = WorkshopInstaller.InstalledByPanel();
            Debug.Log(installed.Count == 0
                ? "Atölye: bu sahnede panelle kurulan mekanik yok."
                : "Atölye: panelle kurulanlar → " + string.Join(", ", installed.Select(i => $"{i}. {WorkshopInstaller.DisplayName((Mechanic)i)}")));
        }

        private void OnEnable() => RefreshStatuses();

        private void OnFocus() => RefreshStatuses();

        private void OnHierarchyChange()
        {
            RefreshStatuses();
            Repaint();
        }

        private static bool IsWorkshopScene() => WorkshopScenes.Contains(SceneManager.GetActiveScene().name);

        private void RefreshStatuses()
        {
            if (!IsWorkshopScene() || EditorApplication.isPlayingOrWillChangePlaymode) return;
            for (int i = 1; i <= 8; i++) statuses[i] = WorkshopInstaller.GetStatus((Mechanic)i);
        }

        private void EnsureStyles()
        {
            if (installedStyle != null) return;
            missingStyle = new GUIStyle(EditorStyles.label) { normal = { textColor = new Color(0.6f, 0.6f, 0.6f) } };
            partialStyle = new GUIStyle(EditorStyles.boldLabel) { normal = { textColor = new Color(0.95f, 0.75f, 0.1f) } };
            installedStyle = new GUIStyle(EditorStyles.boldLabel) { normal = { textColor = new Color(0.3f, 0.8f, 0.35f) } };
        }

        private void OnGUI()
        {
            EnsureStyles();
            EditorGUILayout.HelpBox("Elle yapmadan basma; adımın sahibine sor.", MessageType.Warning);

            if (Resources.Load<TMP_Settings>("TMP Settings") == null)
            {
                EditorGUILayout.HelpBox("TMP Essentials eksik: Window → TextMeshPro → Import TMP Essential Resources. Sonra paneli yeniden aç.", MessageType.Error);
                return;
            }
            if (!IsWorkshopScene())
            {
                EditorGUILayout.HelpBox("Bu panel yalnız atölye sahnelerinde çalışır: 01-Baslangic ya da 02-Bolum'ü aç.", MessageType.Info);
                return;
            }

            bool playing = EditorApplication.isPlayingOrWillChangePlaymode;
            if (playing) EditorGUILayout.HelpBox("Play'i durdur, sonra kur.", MessageType.Info);

            using (new EditorGUI.DisabledScope(playing))
            {
                EditorGUILayout.Space(4);
                for (int i = 1; i <= 8; i++)
                {
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        selected[i] = EditorGUILayout.Toggle(selected[i], GUILayout.Width(18));
                        EditorGUILayout.LabelField($"{i}. {WorkshopInstaller.DisplayName((Mechanic)i)}");
                        var status = statuses[i];
                        EditorGUILayout.LabelField(
                            status == Status.Installed ? "kurulu" : status == Status.Partial ? "kısmen" : "eksik",
                            status == Status.Installed ? installedStyle : status == Status.Partial ? partialStyle : missingStyle,
                            GUILayout.Width(60));
                    }
                }

                EditorGUILayout.Space(6);
                if (GUILayout.Button("Seçilenleri kur", GUILayout.Height(28)))
                {
                    var toInstall = Enumerable.Range(1, 8)
                        .Where(i => selected[i] && statuses[i] != Status.Installed)
                        .Select(i => (Mechanic)i)
                        .ToList();
                    if (toInstall.Count > 0) WorkshopInstaller.InstallSelected(toInstall);
                    RefreshStatuses();
                }

                EditorGUILayout.Space(10);
                var separator = EditorGUILayout.GetControlRect(false, 1);
                EditorGUI.DrawRect(separator, new Color(0.5f, 0.5f, 0.5f, 0.5f));
                EditorGUILayout.Space(6);

                catchUpStep = EditorGUILayout.IntPopup("Yetişme: adım", catchUpStep,
                    Enumerable.Range(1, 8).Select(i => $"{i}. {WorkshopInstaller.DisplayName((Mechanic)i)}").ToArray(),
                    Enumerable.Range(1, 8).ToArray());
                if (GUILayout.Button("Bu adıma kadar kur"))
                {
                    if (EditorUtility.DisplayDialog("Bu adıma kadar kur",
                            "Çekirdek adımlara da dokunur. Yardımcı onayladı mı?", "Evet", "Vazgeç"))
                    {
                        WorkshopInstaller.InstallUpTo(catchUpStep);
                        RefreshStatuses();
                    }
                }
            }

            GUILayout.FlexibleSpace();
            var installedList = WorkshopInstaller.InstalledByPanel();
            EditorGUILayout.LabelField(
                "Panelle kurulanlar: " + (installedList.Count == 0 ? "—" : string.Join(", ", installedList)),
                EditorStyles.miniLabel);
        }
    }
}
