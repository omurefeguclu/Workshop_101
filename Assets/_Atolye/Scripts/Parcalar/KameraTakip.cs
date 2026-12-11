using UnityEngine;

namespace Workshop
{
    // Makes the camera smoothly follow a target.
    // Keeps the character on screen; Yumusaklik changes the feel.
    [DisallowMultipleComponent]
    [AddComponentMenu("Atölye/KameraTakip")]
    public class KameraTakip : MonoBehaviour
    {
        [Tooltip("Takip edilecek nesne: Hierarchy'deki Oyuncu'yu buraya sürükle.")]
        [SerializeField] private Transform hedef;

        [Tooltip("Kamera hedefe kaç saniyede yetişsin. 0 = yapışık, büyüdükçe yumuşar.")]
        [SerializeField] private float yumusaklik = 0.15f;

        [Tooltip("Hedefe göre kamera konumu. Z −10 kalmalı, yoksa sahne görünmez.")]
        [SerializeField] private Vector3 ofset = new Vector3(0f, 1f, -10f);

        private Vector3 velocity;

        private void Start()
        {
            if (hedef == null) Debug.LogWarning("KameraTakip'in Hedef alanı boş — Görev kartı 8, adım 5", this);
        }

        private void LateUpdate()
        {
            if (hedef == null) return;
            var desired = hedef.position + ofset;
            transform.position = yumusaklik <= 0f
                ? desired
                : Vector3.SmoothDamp(transform.position, desired, ref velocity, yumusaklik);
        }
    }
}
