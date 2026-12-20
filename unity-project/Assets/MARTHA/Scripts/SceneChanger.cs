using UnityEngine;
using UnityEngine.SceneManagement;

namespace Martha.Portfolio {
    // Reimplementation based on the original SceneChanger metadata.
    public class SceneChanger : MonoBehaviour {
        public void ChangeScene(string sceneName) {
            if (string.IsNullOrWhiteSpace(sceneName) || !Application.CanStreamedLevelBeLoaded(sceneName)) {
                Debug.LogWarning($"MARTHA scene not available: {sceneName}");
                return;
            }
            SceneManager.LoadScene(sceneName);
        }
    }
}
