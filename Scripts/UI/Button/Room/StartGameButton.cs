using Hashtable = ExitGames.Client.Photon.Hashtable;
using Photon.Pun;
using System.Collections.Generic;
using System.Linq;
using System.Collections;
using UnityEngine;

public class StartGameButton : BaseButton
{
    private GameManager gameManager;

    private string[] playerKeys = { "W", "A", "S", "D" };
    private bool isChecking;
    private Coroutine readyCo;

    private const string PROP_KEYS = "Keys";
    private const string PROP_READY = "Ready";

    protected override void Awake()
    {
        base.Awake();
        gameManager = GameManager.Instance;
    }

    protected override void OnClick()
    {
        string cause;
        if (!PhotonNetwork.IsMasterClient)
        {
            cause = "방장만 게임을 시작할 수 있습니다.";
            gameManager.UIManager.CheckError(cause);
            return;
        }

        if (PhotonNetwork.CurrentRoom.MaxPlayers != PhotonNetwork.PlayerList.Length)
        {
            cause = "모든 플레이어가 입장해야 게임을 시작할 수 있습니다.";
            gameManager.UIManager.CheckError(cause);
            return;
        }

        if (isChecking) return;

        AssignedKey();
    }

    private void AssignedKey()
    {
        isChecking = true;

        var players = PhotonNetwork.PlayerList.ToArray();
        Shuffle(players);

        var allKeys = playerKeys.ToArray();
        Shuffle(allKeys);

        var assigned = players.ToDictionary(p => p, p => new List<string>());

        for (int i = 0; i < allKeys.Length; i++)
        {
            var player = players[i % players.Length];
            assigned[player].Add(allKeys[i]);
        }

        foreach (var kvp in assigned)
        {
            var player = kvp.Key;
            var key = string.Join(",", kvp.Value);
            Hashtable props = new Hashtable { { PROP_KEYS, key }, { PROP_READY, false } };
            player.SetCustomProperties(props);
        }

        if (PhotonNetwork.IsMasterClient)
        {
            if (readyCo != null) StopCoroutine(readyCo);
            readyCo = StartCoroutine(AllPlayerReady());
        }
    }

    private IEnumerator AllPlayerReady(float timeout = 5f)
    {
        float t = 0f;
        while (t < timeout)
        {
            if (!PhotonNetwork.IsMasterClient)
            {
                isChecking = false;
                readyCo = null;
                yield break;
            }

            bool allReady = PhotonNetwork.PlayerList.All(p =>
                p.CustomProperties.TryGetValue(PROP_READY, out var ready) && ready is bool b && b);

            if (allReady)
            {
                isChecking = false;
                readyCo = null;
                PhotonNetwork.LoadLevel(2);
                yield break;
            }

            t += Time.unscaledDeltaTime;
            yield return null;
        }

        isChecking = false;
        readyCo = null;
        gameManager.UIManager.CheckError("시간 초과.\n다시 시도해 주세요.");
    }

    private void Shuffle<T>(T[] arr)
    {
        for (int i = arr.Length - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (arr[i], arr[j]) = (arr[j], arr[i]);
        }
    }
}