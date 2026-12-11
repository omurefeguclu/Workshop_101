using UnityEngine;

namespace Workshop
{
    // Moves a background layer along with the camera by a fraction of the camera's movement.
    // Far layers follow almost fully and seem to move slowly: depth without any extra setup.
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(100)] // after KameraTakip has moved the camera this frame
    [AddComponentMenu("Atölye/Paralaks")]
    public class Paralaks : MonoBehaviour
    {
        [Tooltip("Kamera kayarken bu katman ne kadar onunla gelsin. 1 = ekranda sabit (gökyüzü), 0 = sahneye çakılı. Uzak katman 1'e yakın.")]
        [Range(0f, 1f)]
        [SerializeField] private float takip = 0.8f;

        private Transform cameraTransform;
        private Vector3 startPosition;
        private Vector3 cameraStartPosition;

        private void Start()
        {
            var mainCamera = Camera.main;
            if (mainCamera == null)
            {
                enabled = false;
                return;
            }
            cameraTransform = mainCamera.transform;
            startPosition = transform.position;
            cameraStartPosition = cameraTransform.position;
        }

        private void LateUpdate()
        {
            if (cameraTransform == null) return;
            var moved = cameraTransform.position - cameraStartPosition;
            transform.position = new Vector3(startPosition.x + moved.x * takip, startPosition.y + moved.y * takip, startPosition.z);
        }
    }
}
