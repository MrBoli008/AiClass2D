using UnityEngine;
using UnityEngine.UI;

namespace LanternHollow
{
    // The start screen. The game stays paused until the player presses Play.
    // The buttons call these methods through their OnClick lists in the scene.
    public class StartMenu : MonoBehaviour
    {
        [SerializeField] private GameObject mainPanel;     // title, Play and Options
        [SerializeField] private GameObject optionsPanel;  // empty for now, has a Back button
        [SerializeField] private GameObject player;        // hidden until Play is pressed
        [SerializeField] private Text bestScoreText;       // "Best: N" on the main panel

        // Set by Retry on the lose panel: the reloaded level skips the menu once.
        public static bool SkipOnNextLoad;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            SkipOnNextLoad = false;
        }

        private void Awake()
        {
            if (SkipOnNextLoad)
            {
                SkipOnNextLoad = false;
                Play();
                return;
            }

            Time.timeScale = 0f;
            if (player != null)
            {
                player.SetActive(false);
            }
            ShowMain();
        }

        public void Play()
        {
            Time.timeScale = 1f;
            if (player != null)
            {
                player.SetActive(true);
            }
            gameObject.SetActive(false);
        }

        public void OpenOptions()
        {
            mainPanel.SetActive(false);
            optionsPanel.SetActive(true);
        }

        public void ShowMain()
        {
            mainPanel.SetActive(true);
            optionsPanel.SetActive(false);
            if (bestScoreText != null)
            {
                bestScoreText.text = "BEST: " + BestScore.Get();
            }
        }
    }
}
