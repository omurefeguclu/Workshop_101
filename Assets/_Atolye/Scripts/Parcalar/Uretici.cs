using System.Collections;
using UnityEngine;

namespace Workshop
{
    // Spawns a prefab at an interval, from a random spot.
    // Rains spikes; the smaller the interval, the harder the game.
    [DisallowMultipleComponent]
    [AddComponentMenu("Atölye/Uretici")]
    public class Uretici : MonoBehaviour
    {
        [Tooltip("Ne üretilsin? Project'ten bir prefab sürükle (ör. Prefabs/Diken).")]
        [SerializeField] private GameObject prefab;

        [Tooltip("Kaç saniyede bir üretilsin. Küçüldükçe zorlaşır.")]
        [SerializeField] private float aralik = 1f;

        [Tooltip("Üretim çizgisinin genişliği (birim). 0 = hep aynı yer.")]
        [SerializeField] private float genislik = 8f;

        [Tooltip("Üretilen nesne kaç saniye sonra silinsin.")]
        [SerializeField] private float omur = 4f;

        private IEnumerator Start()
        {
            if (prefab == null)
            {
                Debug.LogWarning("Uretici'nin Prefab alanı boş — Görev kartı 5, adım 2", this);
                yield break;
            }
            while (true)
            {
                // Read every loop so changing Aralik in Play mode takes effect right away.
                yield return new WaitForSeconds(Mathf.Max(0.05f, aralik));
                if (prefab == null) continue;
                var position = transform.position + new Vector3(Random.Range(-genislik / 2f, genislik / 2f), 0f, 0f);
                var spawned = Instantiate(prefab, position, Quaternion.identity);
                if (omur > 0f) Destroy(spawned, omur);
            }
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(1f, 0.45f, 0.3f);
            var center = transform.position;
            Gizmos.DrawLine(center + Vector3.left * genislik / 2f, center + Vector3.right * genislik / 2f);
            Gizmos.DrawWireSphere(center, 0.2f);
        }
    }
}
