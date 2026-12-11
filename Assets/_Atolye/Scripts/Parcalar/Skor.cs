using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace Workshop
{
    // Keeps the score, writes it to a text; triggers something at the target.
    // Counts the apples and shows the count on screen.
    [DisallowMultipleComponent]
    [AddComponentMenu("Atölye/Skor")]
    public class Skor : MonoBehaviour
    {
        public static Skor Instance { get; private set; }

        [Tooltip("Puanın yazılacağı metin: UI_Skor içindeki SkorMetni'ni buraya sürükle.")]
        [SerializeField] private TMP_Text metin;

        [Tooltip("Bu puana ulaşınca Hedefe Ulasinca listesi çalışır. 0 = hedef yok.")]
        [SerializeField] private int hedefPuan = 0;

        [Tooltip("Hedef puana ulaşınca çalışacak liste: + ile satır ekle, nesneyi sürükle, fonksiyonu seç.")]
        [SerializeField] private UnityEvent hedefeUlasinca = new UnityEvent();

        private int total;
        private bool targetReached;

        public int Total => total;
        public UnityEvent OnTargetReached => hedefeUlasinca;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Debug.LogWarning("Sahnede iki Skor var; ilki sayılıyor. Fazla UI_Skor'u sil.", this);
                return;
            }
            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void Start()
        {
            if (metin == null) Debug.LogWarning("Skor'un Metin alanı boş — Görev kartı 2, adım 6", this);
            RefreshText();
        }

        // Called by Toplanabilir; public so it can also be wired from a UnityEvent.
        public void Ekle(int amount)
        {
            total += amount;
            RefreshText();
            if (hedefPuan > 0 && !targetReached && total >= hedefPuan)
            {
                targetReached = true;
                hedefeUlasinca.Invoke();
            }
        }

        private void RefreshText()
        {
            if (metin != null) metin.text = total.ToString();
        }
    }
}
