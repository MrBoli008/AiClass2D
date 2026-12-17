using UnityEngine;
using UnityEngine.UI;

namespace LanternHollow
{
    // The music controls on the Options panel: a volume slider and a Mute / Unmute button.
    // The button calls ToggleMute through its OnClick list in the scene.
    public class MusicSettings : MonoBehaviour
    {
        [SerializeField] private Slider volumeSlider;
        [SerializeField] private Text muteLabel;

        private void OnEnable()
        {
            MusicPlayer music = MusicPlayer.Instance;
            if (music != null)
            {
                volumeSlider.SetValueWithoutNotify(music.Volume);
            }
            RefreshMuteLabel();
            volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
        }

        private void OnDisable()
        {
            volumeSlider.onValueChanged.RemoveListener(OnVolumeChanged);
        }

        public void ToggleMute()
        {
            if (MusicPlayer.Instance != null)
            {
                MusicPlayer.Instance.ToggleMute();
            }
            RefreshMuteLabel();
        }

        private void OnVolumeChanged(float value)
        {
            if (MusicPlayer.Instance != null)
            {
                MusicPlayer.Instance.SetVolume(value);
            }
        }

        private void RefreshMuteLabel()
        {
            bool muted = MusicPlayer.Instance != null && MusicPlayer.Instance.Muted;
            muteLabel.text = muted ? "UNMUTE" : "MUTE";
        }
    }
}
