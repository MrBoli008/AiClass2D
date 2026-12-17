using UnityEngine;
using UnityEngine.UI;

namespace LanternHollow
{
    // A "+10" that pops up above the car when a Nos is caught, floats up, fades out and removes itself.
    public class ScorePopup : MonoBehaviour
    {
        [SerializeField] private Text label;
        [SerializeField] private CanvasGroup group;

        private const float PopInTime = 0.15f;   // share of the lifetime spent popping in
        private const float FadeStart = 0.6f;    // share of the lifetime before it starts fading
        private const float PopOvershoot = 1.15f;

        private Vector3 startPosition;
        private Vector3 baseScale;
        private float age;

        public void Show(int points)
        {
            label.text = "+" + points;
            startPosition = transform.position;
            baseScale = transform.localScale;
            Apply(0f);
        }

        private void Update()
        {
            age += Time.deltaTime;
            float t = Mathf.Clamp01(age / Tuning.PopupDuration);
            Apply(t);
            if (age >= Tuning.PopupDuration)
            {
                Destroy(gameObject);
            }
        }

        private void Apply(float t)
        {
            // Ease out: rises fast, then slows down.
            float rise = 1f - (1f - t) * (1f - t);
            transform.position = startPosition + Vector3.up * (Tuning.PopupRiseDistance * rise);

            // Pop: grows past full size, then settles.
            float scale = t < PopInTime
                ? Mathf.Lerp(0.5f, PopOvershoot, t / PopInTime)
                : Mathf.Lerp(PopOvershoot, 1f, Mathf.Clamp01((t - PopInTime) / PopInTime));
            transform.localScale = baseScale * scale;

            group.alpha = t < FadeStart ? 1f : 1f - (t - FadeStart) / (1f - FadeStart);
        }
    }
}
