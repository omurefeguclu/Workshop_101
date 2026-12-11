using UnityEngine;
using UnityEngine.Events;

namespace Workshop
{
    // Triggers something when the player touches it.
    // On the flag: runs the Dokununca list.
    [DisallowMultipleComponent]
    [AddComponentMenu("Atölye/Bitis")]
    public class Bitis : MonoBehaviour
    {
        [Tooltip("Oyuncu değince çalışacak liste: + ile satır ekle, nesneyi sürükle, fonksiyonu seç.")]
        [SerializeField] private UnityEvent dokununca = new UnityEvent();

        [Tooltip("Açıksa liste yalnız ilk dokunuşta çalışır.")]
        [SerializeField] private bool birKez = true;

        public UnityEvent OnTouched => dokununca;

        private void Start()
        {
            var trigger = GetComponent<Collider2D>();
            if (trigger == null) Debug.LogWarning($"{name}'da Collider 2D yok, dokunuş hissedilmez — Görev kartı 4", this);
            else if (!trigger.isTrigger) Debug.LogWarning($"{name}'ın Collider'ında Is Trigger kapalı — Görev kartı 4, takıldıysan", this);
            if (dokununca.GetPersistentEventCount() == 0) Debug.LogWarning("Bitis'in Dokununca listesi boş — Görev kartı 4, adım 4", this);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Oyuncu")) return;
            dokununca.Invoke();
            if (birKez)
            {
                var trigger = GetComponent<Collider2D>();
                if (trigger != null) trigger.enabled = false;
            }
        }
    }
}
