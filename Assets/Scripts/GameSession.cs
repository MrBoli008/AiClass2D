using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LanternHollow
{
    // Keeps the score and ends the game.
    public class GameSession : MonoBehaviour
    {
        [SerializeField] private Text scoreText;
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private Text finalScoreText;

        private int score;
        private bool over;

        public int Score => score;
        public bool IsOver => over;

        private void Awake()
        {
            gameOverPanel.SetActive(false);
            RefreshScore();
        }

        public void AddPoints(int points)
        {
            if (over)
            {
                return;
            }
            score += points;
            RefreshScore();
        }

        public void GameOver()
        {
            if (over)
            {
                return;
            }
            over = true;
            Time.timeScale = 0f;
            BestScore.Submit(score);
            finalScoreText.text = "Score: " + score;
            gameOverPanel.SetActive(true);
        }

        // Called by the Retry button. Reloads the level and goes straight back into play.
        public void Retry()
        {
            StartMenu.SkipOnNextLoad = true;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        // Called by the Main Menu button. Reloads the level, which opens on the start screen.
        public void MainMenu()
        {
            StartMenu.SkipOnNextLoad = false;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        // Called by the Exit button. Quits the built game; in the Editor it stops Play mode.
        public void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void RefreshScore()
        {
            scoreText.text = "Score: " + score;
        }
    }
}
