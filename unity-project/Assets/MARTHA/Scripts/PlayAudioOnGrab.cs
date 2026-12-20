using UnityEngine;

namespace Martha.Portfolio {
    // Connect these public methods to select/grab events in an XR rig.
    public class PlayAudioOnGrab : MonoBehaviour {
        [SerializeField] private AudioSource source;
        public void PlaySoundAndHaptics() {
            // Audio is implemented; hardware-specific haptics are intentionally pending.
            if (source && source.clip) source.Play();
        }
        public void StopSound() { if (source) source.Stop(); }
    }
}
