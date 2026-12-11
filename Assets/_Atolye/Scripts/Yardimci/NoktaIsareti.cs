using UnityEngine;

namespace Workshop
{
    // Marks a position with a small sphere in the Scene view; invisible in the game.
    // Lets you see where NoktaA and NoktaB are.
    [DisallowMultipleComponent]
    [AddComponentMenu("Atölye/NoktaIsareti")]
    public class NoktaIsareti : MonoBehaviour
    {
        [Tooltip("Scene'deki işaretin rengi.")]
        [SerializeField] private Color renk = new Color(1f, 0.8f, 0.2f);

        private void OnDrawGizmos()
        {
            Gizmos.color = renk;
            Gizmos.DrawSphere(transform.position, 0.2f);
        }
    }
}
