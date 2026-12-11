using System.Collections.Generic;
using UnityEngine;

namespace Workshop
{
    // The setup panel's record: which mechanics (1–8) the panel installed in this scene.
    // Does nothing at runtime; lives on the hidden _Atolye object.
    [DisallowMultipleComponent]
    [AddComponentMenu("")]
    public class WorkshopRecord : MonoBehaviour
    {
        public List<int> installedByPanel = new List<int>();

        private void Reset() => Hide();

        private void OnValidate() => Hide();

        private void Hide()
        {
            if (gameObject.hideFlags != HideFlags.HideInHierarchy) gameObject.hideFlags = HideFlags.HideInHierarchy;
        }
    }
}
