using UnityEngine;

namespace Workshop
{
    // Teleports the player back to the start, or takes a life, on contact.
    // Makes the spike dangerous; "where to go back to" is the start point.
    [DisallowMultipleComponent]
    [AddComponentMenu("Atölye/Tehlike")]
    public class Tehlike : MonoBehaviour
    {
        [Tooltip("Oyuncu değince ışınlanacağı yer: Hierarchy'deki Baslangic'i buraya sürükle.")]
        [SerializeField] private Transform baslangicNoktasi;

        [Tooltip("Açıksa değince bir can da gider (sahnede UI_Can olmalı).")]
        [SerializeField] private bool canDusur;

        // Spikes spawned by Uretici arrive later with an empty start point;
        // they reuse the point bound on any spike placed in the scene.
        private static Transform lastKnownStart;
        private bool warned;

        private void Awake()
        {
            if (baslangicNoktasi != null) lastKnownStart = baslangicNoktasi;
        }

        private void OnTriggerEnter2D(Collider2D other) => HandleContact(other.gameObject);

        private void OnCollisionEnter2D(Collision2D collision) => HandleContact(collision.gameObject);

        private void HandleContact(GameObject other)
        {
            if (!other.CompareTag("Oyuncu")) return;

            var target = baslangicNoktasi != null ? baslangicNoktasi : lastKnownStart;
            if (target == null)
            {
                if (!warned) Debug.LogWarning("Tehlike'nin Başlangıç Noktası boş — Görev kartı 3, adım 3", this);
                warned = true;
                return;
            }

            if (canDusur && Can.Instance != null) Can.Instance.Dus();

            var body = other.GetComponent<Rigidbody2D>();
            if (body != null)
            {
                body.position = target.position;
                body.linearVelocity = Vector2.zero;
            }
            other.transform.position = target.position;
        }
    }
}
