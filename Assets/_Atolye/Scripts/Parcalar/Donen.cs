using UnityEngine;

namespace Workshop
{
    // Spins the object.
    // Makes the saw turn; the mechanic stays the same, the feel changes.
    [DisallowMultipleComponent]
    [AddComponentMenu("Atölye/Donen")]
    public class Donen : MonoBehaviour
    {
        [Tooltip("Dönüş hızı (derece/saniye). Eksi değer ters yöne döndürür.")]
        [SerializeField] private float hiz = 180f;

        private void Update()
        {
            transform.Rotate(0f, 0f, hiz * Time.deltaTime);
        }
    }
}
