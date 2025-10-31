using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIController : MonoBehaviour
{
    [Header("Multiplayer")]
    [SerializeField] private MultiplayerController multiplayerController;
    [SerializeField] private GameObject multiplayerPanel;

    [SerializeField] private TextMeshProUGUI onlinePlayersShuffleText;
    [SerializeField] private TextMeshProUGUI messageToDisplayText;

    private List<string> onlinePlayers = new List<string>();
    private string[] messagesToDisplay = new string[]
    {
        "Looking for opponents...",
        "Opponent will join shortly...",
        "Waiting for another challenger...",
        "Preparing the board...",
        "Finding worthy rivals...",
        "Scanning for opponents online...",
        "Gathering players from around the world...",
        "Another player will join soon...",
        "Hold tight, we’re matching you up...",
        "Opponent detected... almost ready!",
        "Get ready — your rival is on the way!"
    };
    private float shuffleSpeed = 0.2f;
    private float findingPlayerDelay = 30f;
    private bool shuffling = false;


    public void EnableMultiplayer()
    {
        shuffling = false;
        onlinePlayersShuffleText.text = "";
        StartCoroutine(ShuffleText());
        StartCoroutine(FindingPlayer());
    }

    private IEnumerator FindingPlayer()
    {
        float delay = UnityEngine.Random.Range(5f, findingPlayerDelay);
        yield return new WaitForSeconds(delay);
        shuffling = false;
        string playerName = multiplayerController.GetMultiplayerName();
        onlinePlayersShuffleText.text = playerName;
        yield return null;
    }

    private IEnumerator ShuffleText()
    {
        if (!multiplayerController && !multiplayerPanel && shuffling)
            yield break;

        if (onlinePlayers.Count == 0)
            onlinePlayers.AddRange(multiplayerController.RandomPlayersNameList(50));
        else
        {
            onlinePlayers.Clear();
            onlinePlayers.AddRange(multiplayerController.ShuffleRandomPlayersNameList());
        }

        multiplayerPanel.SetActive(true);
        shuffling = true;

        if (messagesToDisplay.Length != 0 && messageToDisplayText != null)
        {
            int messageIndex = UnityEngine.Random.Range(0, messagesToDisplay.Length);
            string message = messagesToDisplay[messageIndex];
            messageToDisplayText.text = message;
        }

        yield return new WaitForSeconds(1);

        while (shuffling)
        {
            for (int i = 0; i < onlinePlayers.Count; i++)
            {
                if (!shuffling)
                    yield break;
                yield return new WaitForSeconds(shuffleSpeed);
                if (!shuffling)
                    yield break;
                onlinePlayersShuffleText.text = onlinePlayers[i];
            }
            yield return null;
        }

    }

}
