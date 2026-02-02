using ExitGames.Client.Photon;
using Photon.Pun;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResultPopup : MonoBehaviourPunCallbacks
{
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text deathText;
    [SerializeField] private Button lobbyButton;

    private GameManager gameManager;

    private int d, h, m, s;

    private void Awake()
    {
        gameManager = GameManager.Instance;

        lobbyButton.onClick.AddListener(GoToLobby);

        gameManager.DataManager.Save();
    }

    public override void OnEnable()
    {
        base.OnEnable();
        ApplyRoomProps();
    }

    public override void OnDisable()
    {
        base.OnDisable();
    }

    private void GoToLobby()
    {
        PhotonNetwork.LeaveRoom();
        gameObject.SetActive(false);
    }

    private void ApplyRoomProps()
    {
        var room = PhotonNetwork.CurrentRoom;
        if (room == null) return;

        var props = room.CustomProperties;

        d = props.TryGetValue("Death", out var death) ? System.Convert.ToInt32(death) : 0;
        h = props.TryGetValue("Hour", out var hour) ? System.Convert.ToInt32(hour) : 0;
        m = props.TryGetValue("Minute", out var minute) ? System.Convert.ToInt32(minute) : 0;
        s = props.TryGetValue("Second", out var second) ? System.Convert.ToInt32(second) : 0;

        deathText.text = $"Death : {d}";
        timeText.text = $"{h:00} : {m:00} : {s:00}";
    }

    public override void OnRoomPropertiesUpdate(Hashtable propertiesThatChanged)
    {
        ApplyRoomProps();
    }
}