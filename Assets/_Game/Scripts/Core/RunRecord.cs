using UnityEngine;

namespace DontFeedTheBeast.Core
{
    public static class RunRecord
    {
        public const string HighScoreKey = "DFTB.Run.HighScore";
        public static int HighScore => PlayerPrefs.GetInt(HighScoreKey, 0);

        public static void Register(int score)
        {
            if (score <= HighScore)
                return;

            PlayerPrefs.SetInt(HighScoreKey, score);
            PlayerPrefs.Save();
        }
    }
}
