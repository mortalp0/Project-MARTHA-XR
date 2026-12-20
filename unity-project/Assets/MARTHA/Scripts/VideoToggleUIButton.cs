using UnityEngine;
using UnityEngine.Video;

namespace Martha.Portfolio {
    public class VideoToggleUIButton : MonoBehaviour {
        [SerializeField] private VideoPlayer videoPlayer;
        public void ToggleVideo() {
            if (!videoPlayer) return;
            if (videoPlayer.isPlaying) videoPlayer.Pause();
            else videoPlayer.Play();
        }
    }
}
