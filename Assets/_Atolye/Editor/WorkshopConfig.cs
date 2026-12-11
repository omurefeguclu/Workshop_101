using UnityEditor;
using UnityEngine;

namespace Workshop.EditorTools
{
    // Single source for the setup panel: which prefab, value and position each mechanic uses.
    // Values must match the task cards; change one, change the other.
    public class WorkshopConfig : ScriptableObject
    {
        public const string AssetPath = "Assets/_Atolye/Editor/WorkshopConfig.asset";

        [Header("Prefabs")]
        public GameObject spike;
        public GameObject flag;
        public GameObject platform;
        public GameObject pointA;
        public GameObject pointB;
        public GameObject scoreUi;
        public GameObject timerUi;
        public GameObject livesUi;
        public GameObject winPanel;
        public GameObject losePanel;
        public GameObject spawner;
        public GameObject panelApple;

        [Header("Sounds")]
        public AudioClip collectSound;
        public AudioClip winSound;
        public AudioClip loseSound;

        [Header("Default values (same as the cards)")]
        public float walkSpeed = 6f;
        public float jumpForce = 15f;
        public int applePoints = 1;
        public float spawnInterval = 1f;
        public float spawnWidth = 8f;
        public float platformSpeed = 2f;
        public float timerSeconds = 30f;
        public float spinSpeed = 180f;

        [Header("Where the panel places objects")]
        public Vector2[] applePositions =
        {
            new Vector2(-3.5f, 1.6f), new Vector2(4.5f, 0.4f), new Vector2(0.4f, -1.5f), new Vector2(6.3f, -1.5f),
        };
        public Vector2[] spikePositions = { new Vector2(-1.2f, -2f), new Vector2(2.2f, -2f), new Vector2(5.0f, -2f) };
        public Vector2 flagPosition = new Vector2(7.1f, -1.5f);
        public Vector2 spawnerPosition = new Vector2(0f, 6f);
        public Vector2 platformPosition = new Vector2(0.5f, 2.2f);
        public Vector2 pointAPosition = new Vector2(-0.5f, 2.2f);
        public Vector2 pointBPosition = new Vector2(2.8f, 2.2f);

        public static WorkshopConfig Load()
        {
            var config = AssetDatabase.LoadAssetAtPath<WorkshopConfig>(AssetPath);
            if (config == null) Debug.LogError($"Atölye: {AssetPath} bulunamadı. Proje eksik indirilmiş olabilir.");
            return config;
        }
    }
}
