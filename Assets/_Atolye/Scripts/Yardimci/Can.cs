using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace Workshop
{
    // Keeps the lives, writes them to a text; triggers something when they run out.
    // With Tehlike's Can Dusur on, every hit costs one life.
    [DisallowMultipleComponent]
    [AddComponentMenu("Atölye/Can")]
    public class Can : MonoBehaviour
    {
        public static Can Instance { get; private set; }

        [Tooltip("Başlangıçtaki can sayısı.")]
        [SerializeField] private int can = 3;

        [Tooltip("Canların yazılacağı metin (UI_Can içindeki CanMetni).")]
        [SerializeField] private TMP_Text metin;

        [Tooltip("Can bitince çalışacak liste: + ile satır ekle, nesneyi sürükle, fonksiyonu seç.")]
        [SerializeField] private UnityEvent bitince = new UnityEvent();

        private int remaining;
        private bool depleted;

        public int Remaining => remaining;
        public UnityEvent OnDepleted => bitince;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Debug.LogWarning("Sahnede iki Can var; ilki sayılıyor. Fazla UI_Can'ı sil.", this);
                return;
            }
            Instance = this;
            remaining = can;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void Start() => RefreshText();

        // Picked from UnityEvent lists, so the name stays Turkish.
        public void Dus()
        {
            if (depleted) return;
            remaining = Mathf.Max(0, remaining - 1);
            RefreshText();
            if (remaining == 0)
            {
                depleted = true;
                bitince.Invoke();
            }
        }

        private void RefreshText()
        {
            if (metin != null) metin.text = new string('♥', remaining);
        }
    }
}
