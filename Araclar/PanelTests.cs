using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using Workshop.EditorTools;

// Setup panel test list (PLAN §8, vault Ek 4), run against throwaway copies of the scenes: nothing is saved.
// Returns "ALL PASSED" or the failures.
// Run: unity command run_script --project-path . --timeout 600 -- --file Araclar/PanelTests.cs --entry PanelTests.Run --timeout_ms 590000
public static class PanelTests
{
    const string SceneFolder = "Assets/_Atolye/Scenes/";
    static readonly StringBuilder report = new StringBuilder();
    static int failures;

    static void Open(string name) => EditorSceneManager.OpenScene(SceneFolder + name + ".unity", OpenSceneMode.Single);

    static void Expect(bool condition, string message)
    {
        if (condition) return;
        failures++;
        report.Append("FAIL ").Append(message).Append('\n');
    }

    static Status StatusOf(int m) => WorkshopInstaller.GetStatus((Mechanic)m);

    public static string Run()
    {
        report.Clear();
        failures = 0;

        // 1) Each mechanic alone on the lifeless scene: it and its prerequisites get installed,
        //    a second click changes nothing, Ctrl+Z undoes it in one step.
        for (int m = 1; m <= 8; m++)
        {
            Open("01-Baslangic");
            Expect(StatusOf(m) == Status.Missing, $"[{m}] not Missing at start: {StatusOf(m)}");
            Expect(WorkshopInstaller.Install((Mechanic)m), $"[{m}] first install changed nothing");
            Expect(StatusOf(m) == Status.Installed, $"[{m}] after install: {StatusOf(m)}");
            foreach (var prerequisite in WorkshopInstaller.Prerequisites((Mechanic)m))
                Expect(StatusOf((int)prerequisite) == Status.Installed, $"[{m}] prerequisite {prerequisite}: {StatusOf((int)prerequisite)}");
            Expect(!WorkshopInstaller.Install((Mechanic)m), $"[{m}] second install changed something");
            var record = WorkshopInstaller.InstalledByPanel();
            Expect(record.Contains(m), $"[{m}] missing from record: {string.Join(",", record)}");
            Undo.PerformUndo(); // the second install made no undo group, so this undoes the first
            Expect(StatusOf(m) == Status.Missing, $"[{m}] after Ctrl+Z: {StatusOf(m)}");
        }
        report.Append("one by one: ok\n");

        // 2) Core built by hand (Adim-4): every subset of 5–8 installs exactly that subset and leaves the core alone.
        int subsets = 0;
        for (int mask = 1; mask < 16; mask++)
        {
            var selection = Enumerable.Range(0, 4).Where(i => (mask & (1 << i)) != 0).Select(i => (Mechanic)(5 + i)).ToList();
            Open("Cevaplar/Adim-4");
            WorkshopInstaller.InstallSelected(selection);
            foreach (var m in selection) Expect(StatusOf((int)m) == Status.Installed, $"subset {mask}: {m} {StatusOf((int)m)}");
            var record = WorkshopInstaller.InstalledByPanel();
            Expect(record.SequenceEqual(selection.Select(x => (int)x)),
                $"subset {mask}: record {string.Join(",", record)} != {string.Join(",", selection.Select(x => (int)x))}");
            Expect(!WorkshopInstaller.InstallSelected(selection), $"subset {mask}: second click changed something");
            subsets++;
        }
        report.Append($"subsets: {subsets}\n");

        // 3) "Bu adıma kadar" 1…8 on the lifeless scene must match the hand-built answer scene exactly.
        for (int step = 1; step <= 8; step++)
        {
            Open($"Cevaplar/Adim-{step}");
            var byHand = Signature();
            Open("01-Baslangic");
            WorkshopInstaller.InstallUpTo(step);
            for (int m = 1; m <= step; m++) Expect(StatusOf(m) == Status.Installed, $"up to {step}: {m} {StatusOf(m)}");
            for (int m = step + 1; m <= 8; m++) Expect(StatusOf(m) != Status.Installed, $"up to {step}: {m} unexpectedly installed");
            Compare(byHand, Signature(), $"Adim-{step}");
            Expect(!WorkshopInstaller.InstallUpTo(step), $"up to {step}: second click changed something");
        }
        report.Append("up to step: ok\n");

        // 4) Half-done step: Rigidbody 2D added by hand, Hareket2D missing → completed, no duplicate.
        Open("01-Baslangic");
        var player = WorkshopInstaller.Find("Oyuncu");
        player.AddComponent<Rigidbody2D>();
        Expect(StatusOf(1) == Status.Partial, $"half-done: status {StatusOf(1)}");
        WorkshopInstaller.Install(Mechanic.Walking);
        Expect(StatusOf(1) == Status.Installed && player.GetComponents<Rigidbody2D>().Length == 1, "half-done: not completed or duplicate Rigidbody");
        report.Append("half-done step: ok\n");

        Open("01-Baslangic");
        report.Insert(0, failures == 0 ? "ALL PASSED\n" : $"{failures} FAILURES\n");
        return report.ToString();
    }

    // Root objects (minus the answer marker) → component types in order + Workshop fields + event rows.
    static Dictionary<string, string> Signature()
    {
        var result = new Dictionary<string, string>();
        foreach (var go in SceneManager.GetActiveScene().GetRootGameObjects())
        {
            if (go.name.StartsWith(">>")) continue;
            var sb = new StringBuilder();
            sb.Append(go.activeSelf ? "A " : "I ").Append(LayerMask.LayerToName(go.layer)).Append(' ');
            foreach (var component in go.GetComponents<Component>())
            {
                sb.Append(component.GetType().Name);
                if (component is MonoBehaviour behaviour && component.GetType().Namespace == "Workshop") sb.Append(Fields(behaviour));
                if (component is Collider2D collider && collider.isTrigger) sb.Append("(trigger)");
                if (component is Rigidbody2D body) sb.Append($"({body.bodyType},{body.constraints})");
                sb.Append(" | ");
            }
            result[go.name] = sb.ToString();
        }
        return result;
    }

    static string Fields(MonoBehaviour behaviour)
    {
        var sb = new StringBuilder("{");
        var property = new SerializedObject(behaviour).GetIterator();
        property.NextVisible(true);
        while (property.NextVisible(false))
        {
            if (property.name == "m_Script") continue;
            sb.Append(property.name).Append('=');
            switch (property.propertyType)
            {
                case SerializedPropertyType.ObjectReference: sb.Append(property.objectReferenceValue ? property.objectReferenceValue.name : "null"); break;
                case SerializedPropertyType.Float: sb.Append(property.floatValue); break;
                case SerializedPropertyType.Integer: sb.Append(property.intValue); break;
                case SerializedPropertyType.Boolean: sb.Append(property.boolValue); break;
                case SerializedPropertyType.LayerMask: sb.Append(property.intValue); break;
                case SerializedPropertyType.String: sb.Append(property.stringValue); break;
                default: sb.Append(property.propertyType); break;
            }
            sb.Append(';');
        }
        foreach (var field in behaviour.GetType().GetFields(BindingFlags.NonPublic | BindingFlags.Instance))
        {
            if (!(field.GetValue(behaviour) is UnityEventBase unityEvent)) continue;
            for (int i = 0; i < unityEvent.GetPersistentEventCount(); i++)
            {
                var target = unityEvent.GetPersistentTarget(i);
                sb.Append($"{field.Name}:{(target ? target.name : "null")}.{unityEvent.GetPersistentMethodName(i)};");
            }
        }
        return sb.Append('}').ToString();
    }

    static void Compare(Dictionary<string, string> byHand, Dictionary<string, string> byPanel, string sceneName)
    {
        foreach (var key in byHand.Keys.Union(byPanel.Keys).OrderBy(x => x))
        {
            byHand.TryGetValue(key, out var expected);
            byPanel.TryGetValue(key, out var actual);
            if (expected == actual) continue;
            failures++;
            report.Append($"DIFF {sceneName} '{key}'\n   by hand : {expected}\n   by panel: {actual}\n");
        }
    }
}
