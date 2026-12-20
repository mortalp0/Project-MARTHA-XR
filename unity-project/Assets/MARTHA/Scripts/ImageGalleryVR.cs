using UnityEngine;
using UnityEngine.UI;

namespace Martha.Portfolio {
    // Newly reconstructed from the paper's sequential gallery behavior.
    public class ImageGalleryVR : MonoBehaviour {
        [SerializeField] private Material[] imageMaterials;
        [SerializeField] private Renderer targetRenderer;
        [SerializeField] private string[] examplePages;
        [SerializeField] private Text pageText;
        [SerializeField] private Text counter;
        [SerializeField] private Button nextUIButton;
        [SerializeField] private Button prevUIButton;
        private int currentIndex;
        private int Count => imageMaterials != null && imageMaterials.Length > 0
            ? imageMaterials.Length : examplePages?.Length ?? 0;

        private void Start() { Refresh(); }

        public void ConfigureExample(string[] pages, Text text, Text status, Button previous, Button next) {
            examplePages = pages; pageText = text; counter = status;
            prevUIButton = previous; nextUIButton = next; currentIndex = 0;
            Refresh();
        }
        public void ShowNextImage() { if (currentIndex + 1 < Count) currentIndex++; Refresh(); }
        public void ShowPreviousImage() { if (currentIndex > 0) currentIndex--; Refresh(); }
        private void Refresh() {
            if (Count == 0) {
                if (counter) counter.text = "No pages";
                if (prevUIButton) prevUIButton.interactable = false;
                if (nextUIButton) nextUIButton.interactable = false;
                return;
            }
            currentIndex = Mathf.Clamp(currentIndex, 0, Count - 1);
            if (targetRenderer && imageMaterials != null && currentIndex < imageMaterials.Length)
                targetRenderer.sharedMaterial = imageMaterials[currentIndex];
            if (pageText && examplePages != null && currentIndex < examplePages.Length)
                pageText.text = examplePages[currentIndex];
            if (counter) counter.text = $"{currentIndex + 1} / {Count}";
            if (prevUIButton) prevUIButton.interactable = currentIndex > 0;
            if (nextUIButton) nextUIButton.interactable = currentIndex < Count - 1;
        }
    }
}
