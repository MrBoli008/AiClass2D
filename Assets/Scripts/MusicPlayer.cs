using UnityEngine;

namespace LanternHollow
{
    // Plays the background music on a loop. There is only ever one: it survives scene reloads
    // (Retry, Main Menu), so the song keeps playing and the volume and mute settings stay.
    [RequireComponent(typeof(AudioSource))]
    public class MusicPlayer : MonoBehaviour
    {
        public static MusicPlayer Instance { get; private set; }

        private AudioSource source;
        private float volume = Tuning.MusicDefaultVolume;
        private bool muted;

        public float Volume => volume;
        public bool Muted => muted;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Instance = null;
        }

        private void Awake()
        {
            // A reloaded scene brings its own copy; keep the one that is already playing.
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            source = GetComponent<AudioSource>();
            source.loop = true;
            Apply();
            if (!source.isPlaying)
            {
                source.Play();
            }
        }

        public void SetVolume(float value)
        {
            volume = Mathf.Clamp01(value);
            Apply();
        }

        public void ToggleMute()
        {
            muted = !muted;
            Apply();
        }

        private void Apply()
        {
            source.volume = volume;
            source.mute = muted;
        }
    }
}
