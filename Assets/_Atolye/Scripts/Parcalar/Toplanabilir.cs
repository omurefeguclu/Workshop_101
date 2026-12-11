using UnityEngine;

namespace Workshop
{
    // Disappears when the player touches it, gives points, plays a sound.
    // Makes the apple collectible and sends its points to Skor.
    [DisallowMultipleComponent]
    [AddComponentMenu("Atölye/Toplanabilir")]
    public class Toplanabilir : MonoBehaviour
    {
        [Tooltip("Toplanınca Skor'a eklenecek puan.")]
        [SerializeField] private int puan = 1;

        [Tooltip("Toplanınca çalacak ses (ör. Audio/topla.wav). Boş olabilir.")]
        [SerializeField] private AudioClip ses;

        private bool collected;

        private void Start()
        {
            var trigger = GetComponent<Collider2D>();
            if (trigger == null) Debug.LogWarning($"{name}'da Collider 2D yok, toplanamaz — Görev kartı 2, adım 1", this);
            else if (!trigger.isTrigger) Debug.LogWarning($"{name}'nın Collider'ında Is Trigger kapalı — Görev kartı 2, adım 1", this);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (collected || !other.CompareTag("Oyuncu")) return;
            collected = true;

            if (Skor.Instance != null) Skor.Instance.Ekle(puan);
            if (ses != null)
            {
                // Play at the camera so the 2D sound is not attenuated by distance.
                var mainCamera = Camera.main;
                AudioSource.PlayClipAtPoint(ses, mainCamera != null ? mainCamera.transform.position : transform.position);
            }
            Destroy(gameObject);
        }
    }
}
