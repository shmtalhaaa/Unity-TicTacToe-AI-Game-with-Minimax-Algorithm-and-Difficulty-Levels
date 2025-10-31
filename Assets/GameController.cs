using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public enum Difficulty
{
    Easy = 0,
    Medium = 1,
    Hard = 2,
    Impossible = 3
}
public enum PlayerType
{
    PlayerOne,
    PlayerTwo,
    AI,
}
public enum CurrentTurn
{
    PlayerOne, PlayerTwo,
}
public enum WinningPlayer
{
    PlayerOne, Draw, PlayerTwo
}
public enum Mode
{
    PlayerVsPlayer,
    PlayerVsAI,
    PlayerVsMultiplayer
}

public class GameController : MonoBehaviour
{
    [SerializeField] private SessionDataSaver sessionDataSaver;
    [SerializeField] private PlayerType playerOneType = PlayerType.PlayerTwo;
    [SerializeField] private PlayerType playerTwoType = PlayerType.AI;
    [SerializeField] private Difficulty difficulty = Difficulty.Easy;
    private CurrentTurn currentTurn = CurrentTurn.PlayerOne;
    [SerializeField] private int[] checkList = new int[9];
    private int turnCount = 0;
    [SerializeField] private float resetGameDelay = 2f;
    [SerializeField] private float maxAITurnDelay = 1f;
    private bool resettingGame = false;
    private bool aITakingTurn = false;

    private static readonly int[][] winningConditions = new int[][]
        {
            new int[]{0,1,2},   //Upper Row
            new int[]{0,3,6},   //left column
            new int[]{0,4,8},   //main diagonal
            new int[]{1,4,7},   //mid column
            new int[]{2,5,8},   //right column
            new int[]{3,4,5},   //mid Row
            new int[]{6,7,8},   //bottom Row
            new int[]{6,4,2}    //anti diagonal
        };
    private int playerOneWins;
    private int playerTwoWins;
    private int gameDraw;

    [Header("User Interface")] // Assigned in Unity Inspector and working fine
    [SerializeField] private GameObject uIPanel;
    [SerializeField] private GameObject menu;
    [SerializeField] private GameObject turnSelection;
    [SerializeField] private GameObject difficultySelection;
    [SerializeField] private GameObject overlay;
    [SerializeField] private TextMeshProUGUI difficultyText;
    [SerializeField] private TextMeshProUGUI overlayGameStats;
    [SerializeField] private TextMeshProUGUI[] playerStats;
    [SerializeField] private Button[] buttons;
    [SerializeField] private TextMeshProUGUI[] buttonTexts;

    [SerializeField] private KeyCode playerOneSymbol = KeyCode.O;
    [SerializeField] private Color playerOneColorcode;
    [SerializeField] private TextMeshProUGUI playerOneSymbolText;

    [SerializeField] private KeyCode playerTwoSymbol = KeyCode.X;
    [SerializeField] private Color playerTwoColorcode;
    [SerializeField] private TextMeshProUGUI playerTwoSymbolText;

    private void Awake() => Init();

    private void Init()
    {
        playerOneSymbolText.text = playerOneSymbol.ToString();
        playerTwoSymbolText.text = playerTwoSymbol.ToString();
        UpdateStats();
        turnCount = 0;
        currentTurn = CurrentTurn.PlayerOne;
        Array.Clear(checkList, 0, 9);
        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].interactable = true;
            buttonTexts[i].text = "";
            buttonTexts[i].color = Color.white;
        }
    }

    private void OnValidate()
    {
        if (overlay == null || overlayGameStats == null || playerStats.Length < 3 || buttons.Length != 9 || buttonTexts.Length != 9)
        {
            Debug.LogError("UI not configured in Inspector");
            return;
        }
        else
        {
            for (int i = 0; i < playerStats.Length; i++)
                if (playerStats[i] == null)
                {
                    Debug.LogError("UI not configured in Inspector");
                    return;
                }
            for (int i = 0; i < buttons.Length; i++)
                if (buttons[i] == null || buttonTexts[i] == null)
                {
                    Debug.LogError("UI not configured in Inspector");
                    return;
                }
        }
    }

    public void ChangeDifficulty(int index) => difficulty = (Difficulty)index;

    public void NewGame() => StartCoroutine(ResetGame());

    public void OnButtonPressed(int index)
    {
        if (index < 0 || index >= buttons.Length || aITakingTurn) return;
        buttons[index].interactable = false;
        ImplementTurn(index);
    }

    public void MainMenu()
    {
        turnSelection.SetActive(false);
        difficultySelection.SetActive(false);
        uIPanel.SetActive(true);
        menu.SetActive(true);
    }

    public void TurnSelection()
    {
        menu.SetActive(false);
        turnSelection.SetActive(true);
    }

    public void DifficultySelection()
    {
        turnSelection.SetActive(false);
        difficultySelection.SetActive(true);
    }

    public void ChangePlayerOneType(bool human)
    {
        playerOneType = human ? PlayerType.PlayerTwo : PlayerType.AI;
    }

    public void ChangePlayerTwoType(bool human)
    {
        playerTwoType = human ? PlayerType.PlayerTwo : PlayerType.AI;
    }

    private void ImplementTurn(int index)
    {
        turnCount++;
        if (currentTurn == CurrentTurn.PlayerOne)
        {
            buttonTexts[index].text = playerOneSymbol.ToString();
            buttonTexts[index].color = playerOneColorcode;
            checkList[index] = 1;
        }
        else
        {
            buttonTexts[index].text = playerTwoSymbol.ToString();
            buttonTexts[index].color = playerTwoColorcode;
            checkList[index] = 2;
        }

        CheckResults();

        if (!resettingGame && currentTurn == CurrentTurn.PlayerTwo && playerTwoType == PlayerType.AI)
            StartCoroutine(DelayAITurn());

    }

    private void CheckResults()
    {
        bool gameComplete = false;
        for (int i = 0; i < winningConditions.Length; i++)
        {
            int a = winningConditions[i][0];
            int b = winningConditions[i][1];
            int c = winningConditions[i][2];

            if (checkList[a] != 0 && checkList[a] == checkList[b] && checkList[a] == checkList[c])
            {
                gameComplete = true;
                break;
            }
        }

        if (gameComplete)
        {
            if (currentTurn == CurrentTurn.PlayerOne)
            {
                playerOneWins++;
                overlayGameStats.text = "Player One Win!";
                sessionDataSaver.AddScore(difficulty, WinningPlayer.PlayerOne);
            }
            else
            {
                playerTwoWins++;
                overlayGameStats.text = "Player Two Win!";
                sessionDataSaver.AddScore(difficulty, WinningPlayer.PlayerTwo);
            }
            UpdateStats();
            StartCoroutine(ResetGame());
            return;
        }
        else if (turnCount == 9)
        {
            gameDraw++;
            overlayGameStats.text = "Game draw!";
            sessionDataSaver.AddScore(difficulty, WinningPlayer.Draw);
            UpdateStats();
            StartCoroutine(ResetGame());
            return;
        }

        currentTurn = currentTurn == CurrentTurn.PlayerOne ? CurrentTurn.PlayerTwo : CurrentTurn.PlayerOne;
    }

    private void UpdateStats()
    {
        (int p1, int draw, int p2) = sessionDataSaver.GetScores(difficulty);
        playerStats[0].text = p1.ToString("00");
        playerStats[1].text = p2.ToString("00");
        playerStats[2].text = draw.ToString("00");

        if (playerOneType == PlayerType.AI || playerTwoType == PlayerType.AI)
            difficultyText.text = difficulty.ToString();
        else
            difficultyText.text = "it's just a game";
    }

    private IEnumerator ResetGame()
    {
        if (resettingGame) yield break;
        resettingGame = true;
        overlay.SetActive(true);
        yield return new WaitForSeconds(resetGameDelay);
        uIPanel.SetActive(false);
        Init();
        overlayGameStats.text = "";
        overlay.SetActive(false);
        resettingGame = false;
    }


    #region AI

    private int EvaluateBoard()
    {
        foreach (var condition in winningConditions)
        {
            int a = condition[0], b = condition[1], c = condition[2];
            if (checkList[a] != 0 && checkList[a] == checkList[b] && checkList[a] == checkList[c])
            {
                if (checkList[a] == 2) return +10; // AI wins
                if (checkList[a] == 1) return -10; // PlayerTwo wins
            }
        }
        return 0; // No winner
    }

    private int MinimaxImplementation(int depth, bool isMax)
    {
        int score = EvaluateBoard();
        if (score == 10) return score - depth;   // prefer quicker wins
        if (score == -10) return score + depth;  // prefer slower losses
        if (Array.IndexOf(checkList, 0) == -1) return 0;

        if (isMax)
        {
            int bestMove = int.MinValue;

            for (int i = 0; i < 9; i++)
            {
                if (checkList[i] == 0)
                {
                    checkList[i] = 2;
                    bestMove = Mathf.Max(bestMove, MinimaxImplementation(depth + 1, false));
                    checkList[i] = 0;
                }
            }

            return bestMove;
        }
        else
        {
            int bestMove = int.MaxValue;

            for (int i = 0; i < 9; i++)
            {
                if (checkList[i] == 0)
                {
                    checkList[i] = 1;
                    bestMove = Mathf.Min(bestMove, MinimaxImplementation(depth + 1, true));
                    checkList[i] = 0;
                }
            }

            return bestMove;
        }
    }

    private int FindTheBestMove()
    {
        int bestValue = int.MinValue;
        int bestMove = -1;

        for (int i = 0; i < 9; i++)
        {
            if (checkList[i] == 0)
            {
                checkList[i] = 2;
                int moveVal = MinimaxImplementation(0, false);
                checkList[i] = 0;

                if (moveVal > bestValue)
                {
                    bestMove = i;
                    bestValue = moveVal;
                }
            }
        }
        return bestMove;
    }

    private IEnumerator DelayAITurn()
    {
        if (aITakingTurn) yield break;
        aITakingTurn = true;
        int move = 0;
        bool random = false;
        int randomIndex = 0;
        float delay = UnityEngine.Random.Range(0.1f, maxAITurnDelay);
        List<int> remainingSlots = new List<int>();

        if (resettingGame)
        {
            aITakingTurn = false;
            yield break;
        }

        switch (difficulty)
        {
            case Difficulty.Easy:
                for (int i = 0; i < checkList.Length; i++)
                    if (checkList[i] == 0) remainingSlots.Add(i);
                randomIndex = remainingSlots[UnityEngine.Random.Range(0, remainingSlots.Count)];
                random = true;
                break;
            case Difficulty.Medium:
                float a = UnityEngine.Random.Range(0f, 1f);
                if (a > 0.5f)
                {
                    for (int i = 0; i < checkList.Length; i++)
                        if (checkList[i] == 0) remainingSlots.Add(i);
                    randomIndex = remainingSlots[UnityEngine.Random.Range(0, remainingSlots.Count)];
                    random = true;
                }
                else
                {
                    random = false;
                }
                break;
            case Difficulty.Hard:
                a = UnityEngine.Random.Range(0f, 1f);
                if (a > 0.8f)
                {
                    for (int i = 0; i < checkList.Length; i++)
                        if (checkList[i] == 0) remainingSlots.Add(i);
                    randomIndex = remainingSlots[UnityEngine.Random.Range(0, remainingSlots.Count)];
                    random = true;
                }
                else
                {
                    random = false;
                }
                break;
            case Difficulty.Impossible:
                random = false;
                break;
        }

        if (!random)
        {
            move = FindTheBestMove();
            Debug.Log("AI is thinking... be careful!");
        }
        else
        {
            move = randomIndex;
        }

        if (move < 0)
        {
            aITakingTurn = false;
            yield break;
        }

        yield return new WaitForSeconds(delay);

        buttons[move].interactable = false;
        ImplementTurn(move);
        aITakingTurn = false;
    }

    #endregion



}
