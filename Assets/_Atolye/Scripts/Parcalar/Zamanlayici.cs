using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace Workshop
{
    // Counts down, writes it to a text, triggers at zero.
    // 30 seconds; when it ends, runs the Bitince list.
    [DisallowMultipleComponent]
    [AddComponentMenu("Atölye/Zamanlayici")]
    public class Zamanlayici : MonoBehaviour
    {
        [Tooltip("Kaç saniyeden geri sayılsın.")]
        [SerializeField] private float sure = 30f;

        [Tooltip("Kalan sürenin yazılacağı metin (UI_Sure içindeki SureMetni).")]
        [SerializeField] private TMP_Text metin;

        [Tooltip("Süre bitince çalışacak liste: + ile satır ekle, nesneyi sürükle, fonksiyonu seç.")]
        [SerializeField] private UnityEvent bitince = new UnityEvent();

        [Tooltip("Açıksa oyun başlar başlamaz sayar.")]
        [SerializeField] private bool baslangictaCalis = true;

        private float remaining;
        private bool running;
        private bool finished;

        public UnityEvent OnFinished => bitince;

        private void Start()
        {
            remaining = sure;
            running = baslangictaCalis;
            if (metin == null) Debug.LogWarning("Zamanlayici'nin Metin alanı boş — Görev kartı 7", this);
            RefreshText();
        }

        private void Update()
        {
            if (!running || finished) return;
            remaining -= Time.deltaTime;
            if (remaining <= 0f)
            {
                remaining = 0f;
                finished = true;
                running = false;
                RefreshText();
                bitince.Invoke();
                return;
            }
            RefreshText();
        }

        // Picked from UnityEvent lists (e.g. stop the clock on a win), so the names stay Turkish.
        public void Durdur() => running = false;

        public void Baslat()
        {
            if (!finished) running = true;
        }

        private void RefreshText()
        {
            if (metin != null) metin.text = Mathf.CeilToInt(remaining).ToString();
        }
    }
}
