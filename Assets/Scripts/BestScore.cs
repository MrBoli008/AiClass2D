using UnityEngine;

namespace LanternHollow
{
    // The highest score ever reached, kept between play sessions with PlayerPrefs.
    public static class BestScore
    {
        private const string Key = "BestScore";

        public static int Get()
        {
            return PlayerPrefs.GetInt(Key, 0);
        }

        // Saves the score if it beats the best one. Returns true when it is a new best.
        public static bool Submit(int score)
        {
            if (score <= Get())
            {
                return false;
            }
            PlayerPrefs.SetInt(Key, score);
            PlayerPrefs.Save();
            return true;
        }
    }
}
