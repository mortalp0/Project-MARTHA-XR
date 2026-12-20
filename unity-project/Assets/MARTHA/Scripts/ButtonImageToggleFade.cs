using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Martha.Portfolio {
    public class ButtonImageToggleFade : MonoBehaviour {
        [SerializeField] private Image buttonImage;
        [SerializeField] private Sprite spriteDefault;
        [SerializeField] private Sprite spriteAlternate;
        [SerializeField, Min(0.02f)] private float duration = 0.2f;
        private bool alternate, isAnimating;

        public void ToggleImage() {
            if (!buttonImage || !spriteDefault || !spriteAlternate || isAnimating) return;
            StartCoroutine(FadeToNewImage());
        }
        private IEnumerator FadeToNewImage() {
            isAnimating = true;
            Color color = buttonImage.color;
            float alpha = color.a;
            for (float elapsed = 0; elapsed < duration; elapsed += Time.unscaledDeltaTime) {
                color.a = Mathf.Lerp(alpha, 0, elapsed / duration); buttonImage.color = color;
                yield return null;
            }
            alternate = !alternate;
            buttonImage.sprite = alternate ? spriteAlternate : spriteDefault;
            for (float elapsed = 0; elapsed < duration; elapsed += Time.unscaledDeltaTime) {
                color.a = Mathf.Lerp(0, alpha, elapsed / duration); buttonImage.color = color;
                yield return null;
            }
            color.a = alpha; buttonImage.color = color; isAnimating = false;
        }
    }
}
