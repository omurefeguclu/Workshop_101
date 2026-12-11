using UnityEngine;

namespace Workshop
{
    // Plays a sound when triggered.
    // A sound on winning; adds its own Audio Source.
    [DisallowMultipleComponent]
    [RequireComponent(typeof(AudioSource))]
    [AddComponentMenu("Atölye/SesCal")]
    public class SesCal : MonoBehaviour
    {
        [Tooltip("Çalınacak ses (ör. Audio/kazan.wav).")]
        [SerializeField] private AudioClip klip;

        [Tooltip("Ses yüksekliği (0–1).")]
        [Range(0f, 1f)]
        [SerializeField] private float sesSeviyesi = 1f;

        private AudioSource source;

        private void Reset()
        {
            var audioSource = GetComponent<AudioSource>();
            if (audioSource != null) audioSource.playOnAwake = false;
        }

        private void Awake()
        {
            source = GetComponent<AudioSource>();
            source.playOnAwake = false;
        }

        // Picked from UnityEvent lists (Bitis → Dokununca), so the name stays Turkish.
        public void Cal()
        {
            if (klip == null)
            {
                Debug.LogWarning("SesCal'ın Klip alanı boş — Görev kartı 8, adım 2", this);
                return;
            }
            if (source == null) source = GetComponent<AudioSource>();
            source.PlayOneShot(klip, sesSeviyesi);
        }
    }
}
