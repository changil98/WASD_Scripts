using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine;

public partial class RoomCallbacks : MonoBehaviourPunCallbacks
{
    [SerializeField] private GameObject playerInfo;
    [SerializeField] private Transform playerParent;

    private GameManager gameManager;

    private const string PROP_KEYS = "Keys";
    private const string PROP_READY = "Ready";

    private void Awake()
    {
        gameManager = GameManager.Instance;

        for (int i = 0; i < PhotonNetwork.CurrentRoom.MaxPlayers; i++)
        {
            Instantiate(playerInfo, playerParent);
        }

        UpdatePlayerInfo();
    }

    public override void OnEnable()
    {
        base.OnEnable();
        if (PhotonNetwork.InRoom)
        {
            gameManager.UIManager.CloseStateDisplay();
            gameManager.StateManager.CurrentState = GameState.Room;
            UpdatePlayerInfo();
        }
    }

    private void UpdatePlayerInfo()
    {
        var index = 0;

        foreach (Transform t in playerParent)
        {
            var playerNameText = t.GetComponentInChildren<TMP_Text>();
            playerNameText.text = "";

            if (index < PhotonNetwork.PlayerList.Length)
            {
                Player player = PhotonNetwork.PlayerList[index];
                if (player != null)
                    playerNameText.text = player.NickName;
            }

            index++;
        }
    }

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        UpdatePlayerInfo();
    }

    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        UpdatePlayerInfo();
    }

    public override void OnMasterClientSwitched(Player newMasterClient)
    {
        if (newMasterClient != PhotonNetwork.LocalPlayer) return;

        if (PhotonNetwork.CurrentRoom.CustomProperties.TryGetValue("Slot", out var slot))
            gameManager.DataManager.nowSlot = (int)slot;
    }

    public override void OnJoinedRoom()
    {
        gameManager.UIManager.CloseStateDisplay();
        gameManager.StateManager.CurrentState = GameState.Room;
    }

    public override void OnLeftRoom()
    {
        PhotonNetwork.LoadLevel(0);
        gameManager.StateManager.CurrentState = GameState.Lobby;
    }

    public override void OnPlayerPropertiesUpdate(Player targetPlayer, Hashtable changedProps)
    {
        if (targetPlayer != PhotonNetwork.LocalPlayer) return;
        if (!changedProps.ContainsKey(PROP_KEYS)) return;
        Debug.Log($"{targetPlayer} : {changedProps[PROP_KEYS]}");

        bool ready = targetPlayer.CustomProperties.TryGetValue(PROP_READY, out var r)
            && r is bool b && b;
        if (ready) return;

        targetPlayer.SetCustomProperties(new Hashtable { { PROP_READY, true } });
    }
}