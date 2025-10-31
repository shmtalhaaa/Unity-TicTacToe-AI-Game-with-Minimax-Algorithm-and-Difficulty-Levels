using System;
using UnityEngine;

public class SessionDataSaver : MonoBehaviour
{
    [SerializeField] private SessionData[] currentSession;

    private void Awake() => Init();

    private void Init()
    {
        Difficulty[] difficulties = (Difficulty[])Enum.GetValues(typeof(Difficulty));
        currentSession = new SessionData[difficulties.Length];
        for (int i = 0; i < difficulties.Length; i++)
            currentSession[i] = new SessionData(difficulties[i]);
    }

    public void AddScore(Difficulty difficulty, WinningPlayer winningPlayer) => currentSession[(int)difficulty].AddScore(winningPlayer);

    public (int playerOne, int draw, int playerTwo) GetScores(Difficulty difficulty) => currentSession[(int)difficulty].GetScores();

    [Serializable]
    private class SessionData
    {
        [SerializeField] private Difficulty difficulty = Difficulty.Easy;
        [SerializeField]
        private int playerOne = 0,
                    draw = 0,
                    playerTwo = 0;

        private SessionData() { }

        public SessionData(Difficulty difficulty)
        {
            this.difficulty = difficulty;
        }

        public void AddScore(WinningPlayer winningPlayer)
        {
            switch (winningPlayer)
            {
                case WinningPlayer.PlayerOne: playerOne++; break;
                case WinningPlayer.Draw: draw++; break;
                case WinningPlayer.PlayerTwo: playerTwo++; break;
            }
        }

        public (int playerOne, int draw, int playerTwo) GetScores() => (playerOne, draw, playerTwo);

    }

}
