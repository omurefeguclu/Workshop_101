using UnityEngine;
using UnityEngine.SceneManagement;

namespace Workshop
{
    // Reloads the scene, or opens a scene by name.
    // After a win: the second level, or start over.
    [DisallowMultipleComponent]
    [AddComponentMenu("Atölye/SahneYukle")]
    public class SahneYukle : MonoBehaviour
    {
        [Tooltip("Açılacak sahnenin adı (ör. 02-Bolum). Boşsa bu sahne baştan başlar.")]
        [SerializeField] private string sahneAdi = "";

        // Public methods below are picked from UnityEvent lists, so their names stay Turkish.
        public void Yukle()
        {
            if (string.IsNullOrWhiteSpace(sahneAdi))
            {
                YenidenBaslat();
                return;
            }
            if (!Application.CanStreamedLevelBeLoaded(sahneAdi))
            {
                Debug.LogError($"'{sahneAdi}' adlı sahne açılamıyor: adı yanlış ya da Build Profiles → Scene List'te yok.", this);
                return;
            }
            Time.timeScale = 1f;
            SceneManager.LoadScene(sahneAdi);
        }

        public void YenidenBaslat()
        {
            Time.timeScale = 1f;
            var scene = SceneManager.GetActiveScene();
#if UNITY_EDITOR
            // Answer scenes are not in the build list; in the Editor load them by path.
            UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(scene.path, new LoadSceneParameters(LoadSceneMode.Single));
#else
            SceneManager.LoadScene(scene.buildIndex);
#endif
        }
    }
}
