using UnityEngine;
using UnityEngine.InputSystem;

namespace LanternHollow
{
    // Pauses the game from the Pause button (top right) or the Escape key.
    // Only works while playing: not on the start screen and not after losing.
    // The panel's buttons call Resume, OpenOptions, GameSession.MainMenu and GameSession.Quit
    // through their OnClick lists. Escape goes back one step: Options -> pause menu -> game.
    public class PauseMenu : MonoBehaviour
    {
        [SerializeField] private GameSession session;
        [SerializeField] private GameObject startMenu;     // the start screen canvas; hidden once Play is pressed
        [SerializeField] private GameObject pauseButton;   // top right, shown while playing
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private GameObject optionsPanel;  // music volume and mute, opened from the pause menu

        private InputAction pauseAction;
        private bool paused;

        public bool IsPaused => paused;

        private bool InGame => (startMenu == null || !startMenu.activeInHierarchy) && !session.IsOver;

        private void Awake()
        {
            pauseAction = new InputAction("Pause", InputActionType.Button, "<Keyboard>/escape");
            pausePanel.SetActive(false);
            optionsPanel.SetActive(false);
        }

        private void OnEnable()
        {
            pauseAction.Enable();
        }

        private void OnDisable()
        {
            pauseAction.Disable();
        }

        private void OnDestroy()
        {
            pauseAction.Dispose();
        }

        private void Update()
        {
            if (pauseAction.WasPressedThisFrame() && InGame)
            {
                if (optionsPanel.activeSelf)
                {
                    CloseOptions();
                }
                else if (paused)
                {
                    Resume();
                }
                else
                {
                    Pause();
                }
            }

            pauseButton.SetActive(InGame && !paused);
        }

        public void Pause()
        {
            if (paused || !InGame)
            {
                return;
            }
            paused = true;
            Time.timeScale = 0f;
            pausePanel.SetActive(true);
        }

        public void Resume()
        {
            if (!paused)
            {
                return;
            }
            paused = false;
            Time.timeScale = 1f;
            pausePanel.SetActive(false);
            optionsPanel.SetActive(false);
        }

        // Called by the Options button on the pause menu.
        public void OpenOptions()
        {
            if (!paused)
            {
                return;
            }
            pausePanel.SetActive(false);
            optionsPanel.SetActive(true);
        }

        // Called by the Back button on the options panel (and by Escape while it is open).
        public void CloseOptions()
        {
            optionsPanel.SetActive(false);
            pausePanel.SetActive(paused);
        }
    }
}
