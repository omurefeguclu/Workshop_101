using System.Collections.Generic;
using UnityEngine;

namespace Workshop
{
    // Moves back and forth between two points.
    // Turns the platform into a carrier; also carries the player standing on it.
    [DisallowMultipleComponent]
    [AddComponentMenu("Atölye/HareketliPlatform")]
    public class HareketliPlatform : MonoBehaviour
    {
        [Tooltip("Birinci uç: Hierarchy'deki NoktaA'yı buraya sürükle.")]
        [SerializeField] private Transform a;

        [Tooltip("İkinci uç: Hierarchy'deki NoktaB'yi buraya sürükle.")]
        [SerializeField] private Transform b;

        [Tooltip("Hareket hızı (birim/saniye).")]
        [SerializeField] private float hiz = 2f;

        private Rigidbody2D body;
        private Collider2D platformCollider;
        private readonly HashSet<Rigidbody2D> riders = new HashSet<Rigidbody2D>();

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            platformCollider = GetComponent<Collider2D>();
        }

        private void Start()
        {
            if (a == null || b == null) Debug.LogWarning("HareketliPlatform'un A ya da B alanı boş — Görev kartı 6, adım 4", this);
        }

        private void FixedUpdate()
        {
            if (a == null || b == null) return;

            float distance = Vector2.Distance(a.position, b.position);
            float t = distance < 0.01f ? 0f : Mathf.PingPong(Time.time * hiz / distance, 1f);
            Vector2 target = Vector2.Lerp(a.position, b.position, t);
            Vector2 current = body != null ? body.position : (Vector2)transform.position;
            Vector2 delta = target - current;

            if (body != null) body.MovePosition(target);
            else transform.position = target;

            // Parenting a dynamic Rigidbody2D is unreliable; move riders by the same delta instead.
            riders.RemoveWhere(r => r == null);
            foreach (var rider in riders) rider.position += delta;
        }

        private void OnCollisionEnter2D(Collision2D collision) => TryBoard(collision);

        private void OnCollisionStay2D(Collision2D collision) => TryBoard(collision);

        private void OnCollisionExit2D(Collision2D collision)
        {
            if (collision.rigidbody != null) riders.Remove(collision.rigidbody);
        }

        private void TryBoard(Collision2D collision)
        {
            if (collision.rigidbody == null || !collision.gameObject.CompareTag("Oyuncu") || platformCollider == null) return;
            // Only carry what stands on top.
            if (collision.collider.bounds.min.y >= platformCollider.bounds.max.y - 0.1f) riders.Add(collision.rigidbody);
        }

        private void OnDrawGizmos()
        {
            if (a == null || b == null) return;
            Gizmos.color = new Color(1f, 0.8f, 0.2f);
            Gizmos.DrawLine(a.position, b.position);
        }
    }
}
