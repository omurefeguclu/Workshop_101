using UnityEngine;
using UnityEngine.InputSystem;

namespace Workshop
{
    // Runs the SahneYukle on the same object when a key is pressed.
    // "R: start over" on the win / lose panels; pauses the game while the panel is shown.
    [DisallowMultipleComponent]
    [RequireComponent(typeof(SahneYukle))]
    [AddComponentMenu("Atölye/TusIleYukle")]
    public class TusIleYukle : MonoBehaviour
    {
        [Tooltip("Basılınca sahneyi yükleyecek tuş.")]
        [SerializeField] private Key tus = Key.R;

        [Tooltip("Açıksa panel görününce oyun durur.")]
        [SerializeField] private bool oyunuDurdur = true;

        private void OnEnable()
        {
            if (oyunuDurdur) Time.timeScale = 0f;
        }

        private void OnDisable()
        {
            if (oyunuDurdur) Time.timeScale = 1f;
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard[tus].wasPressedThisFrame) GetComponent<SahneYukle>().Yukle();
        }
    }
}
