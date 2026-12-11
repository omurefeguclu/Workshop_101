using System;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using Workshop;
using Object = UnityEngine.Object;

// Play-mode probes: read the game state, move the player, hold keys.
// Run (in Play mode): unity command run_script --project-path . -- --file Araclar/PlayProbe.cs --entry PlayProbe.State
public static class PlayProbe
{
    static GameObject Root(string name) =>
        SceneManager.GetActiveScene().GetRootGameObjects().FirstOrDefault(g => g.name == name);

    public static string State()
    {
        var sb = new StringBuilder();
        var player = Root("Oyuncu");
        sb.Append($"scene={SceneManager.GetActiveScene().name} frame={Time.frameCount} timeScale={Time.timeScale} ");
        if (player != null)
        {
            var body = player.GetComponent<Rigidbody2D>();
            var movement = player.GetComponent<Hareket2D>();
            sb.Append($"player=({player.transform.position.x:F2},{player.transform.position.y:F2}) ");
            if (body != null) sb.Append($"velocity=({body.linearVelocity.x:F2},{body.linearVelocity.y:F2}) ");
            if (movement != null) sb.Append($"grounded={movement.IsGrounded()} ");
        }
        if (Skor.Instance != null) sb.Append($"score={Skor.Instance.Total} ");
        if (Can.Instance != null) sb.Append($"lives={Can.Instance.Remaining} ");
        var roots = SceneManager.GetActiveScene().GetRootGameObjects();
        sb.Append($"apples={roots.Count(g => g.name.StartsWith("Elma"))} ");
        sb.Append($"spikes={roots.Count(g => g.name.StartsWith("Diken"))} ");
        foreach (var panelName in new[] { "Panel_Kazandin", "Panel_Kaybettin" })
        {
            var panel = Root(panelName);
            if (panel != null) sb.Append($"{panelName}={panel.activeSelf} ");
        }
        var platform = Root("Platform");
        if (platform != null) sb.Append($"platform=({platform.transform.position.x:F2},{platform.transform.position.y:F2}) ");
        var timerUi = Root("UI_Sure");
        if (timerUi != null) sb.Append($"timer={timerUi.GetComponentInChildren<TMPro.TMP_Text>().text} ");
        var mainCamera = Root("Main Camera");
        if (mainCamera != null) sb.Append($"camera=({mainCamera.transform.position.x:F2},{mainCamera.transform.position.y:F2})");
        return sb.ToString();
    }

    public static string Teleport(string targetName, float offsetX, float offsetY)
    {
        var player = Root("Oyuncu");
        var target = Root(targetName);
        if (player == null || target == null) return "not found: " + targetName;
        var position = (Vector2)target.transform.position + new Vector2(offsetX, offsetY);
        var body = player.GetComponent<Rigidbody2D>();
        body.position = position;
        body.linearVelocity = Vector2.zero;
        player.transform.position = position;
        return $"player -> {targetName} {position}";
    }

    // Holds the given keys (e.g. "RightArrow,Space") until the next call; "" releases everything.
    // The Pipeline's simulate_key does not reach Keyboard.current here, so queue the state directly.
    public static string HoldKeys(string keys)
    {
        var pressed = keys.Split(',').Where(s => s.Length > 0).Select(s => (Key)Enum.Parse(typeof(Key), s.Trim())).ToArray();
        InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState(pressed));
        return "keys=" + keys;
    }

    // Scripted jump: teleports the player to (x, y), holds Space for the whole run and Right between
    // rightFrom..rightTo seconds, and records the highest point and where it ends up.
    // Run-script assemblies do not share statics, so the result is kept in AppDomain data; read it with JumpResult.
    public static string JumpTest(float x, float y, float rightFrom, float rightTo, float seconds)
    {
        var player = Root("Oyuncu");
        if (player == null) return "no player";
        foreach (var spawner in Object.FindObjectsByType<Uretici>()) spawner.gameObject.SetActive(false);
        StopTimer();
        AppDomain.CurrentDomain.SetData("jumpTest", "running");
        player.GetComponent<Hareket2D>().StartCoroutine(JumpRoutine(player, new Vector2(x, y), rightFrom, rightTo, seconds));
        return "started";
    }

    public static string JumpResult() => AppDomain.CurrentDomain.GetData("jumpTest") as string ?? "none";

    static System.Collections.IEnumerator JumpRoutine(GameObject player, Vector2 start, float rightFrom, float rightTo, float seconds)
    {
        var body = player.GetComponent<Rigidbody2D>();
        HoldKeys("");
        body.position = start;
        body.linearVelocity = Vector2.zero;
        player.transform.position = start;
        for (int i = 0; i < 10; i++) yield return null; // settle on the ground

        float startTime = Time.time, maxY = body.position.y;
        string keys = "";
        var animator = player.GetComponent<Animator>();
        var stateNames = new[] { "Bekle", "Kos", "Zipla", "Dus" };
        var visited = new System.Collections.Generic.List<string>();
        while (Time.time - startTime < seconds)
        {
            float t = Time.time - startTime;
            string wanted = t >= rightFrom && t < rightTo ? "Space,RightArrow" : "Space";
            if (wanted != keys) { HoldKeys(wanted); keys = wanted; }
            maxY = Mathf.Max(maxY, body.position.y);
            if (animator != null)
            {
                var hash = animator.GetCurrentAnimatorStateInfo(0).shortNameHash;
                var state = stateNames.FirstOrDefault(n => Animator.StringToHash(n) == hash) ?? "?";
                if (visited.Count == 0 || visited[visited.Count - 1] != state) visited.Add(state);
            }
            yield return null;
        }
        HoldKeys("");
        bool grounded = player.GetComponent<Hareket2D>().IsGrounded();
        AppDomain.CurrentDomain.SetData("jumpTest",
            $"start=({start.x:F2},{start.y:F2}) peakY={maxY:F2} rise={maxY - start.y:F2} end=({body.position.x:F2},{body.position.y:F2}) grounded={grounded} states={string.Join(">", visited)}");
    }

    public static string StopTimer()
    {
        var timer = Object.FindAnyObjectByType<Zamanlayici>();
        if (timer != null) timer.Durdur();
        return timer != null ? "stopped" : "no timer";
    }

    public static string EndTimerSoon()
    {
        var timer = Object.FindAnyObjectByType<Zamanlayici>();
        if (timer == null) return "no timer";
        typeof(Zamanlayici).GetField("remaining", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(timer, 0.3f);
        return "remaining=0.3";
    }
}
