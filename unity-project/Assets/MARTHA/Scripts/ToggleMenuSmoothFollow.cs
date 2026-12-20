using UnityEngine;

namespace Martha.Portfolio {
    public class ToggleMenuSmoothFollow : MonoBehaviour {
        [SerializeField] private Canvas menuCanvas;
        [SerializeField] private Transform target;
        [SerializeField, Min(0.1f)] private float distanceFromCamera = 1.5f;
        [SerializeField, Min(0.1f)] private float followSpeed = 5f;

        public void ToggleMenu() { if (menuCanvas) menuCanvas.enabled = !menuCanvas.enabled; }

        private void LateUpdate() {
            if (!menuCanvas || !menuCanvas.enabled || !target) return;
            if (menuCanvas.renderMode != RenderMode.WorldSpace) return;
            float t = 1f - Mathf.Exp(-followSpeed * Time.deltaTime);
            Vector3 desired = target.position + target.forward * distanceFromCamera;
            transform.position = Vector3.Lerp(transform.position, desired, t);
            transform.rotation = Quaternion.Slerp(transform.rotation, target.rotation, t);
        }
    }
}
