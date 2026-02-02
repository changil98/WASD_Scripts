using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.UI;

public class CreateRoomButton : BaseButton
{
    private GameManager gameManager;

    [Header("Player Count")]
    [SerializeField] private Toggle playerCount2;
    [SerializeField] private Toggle playerCount3;
    [SerializeField] private Toggle playerCount4;

    private byte maxPlayerCount;

    protected override void Awake()
    {
        base.Awake();
        gameManager = GameManager.Instance;

        playerCount2.onValueChanged.AddListener(isOn => { if (isOn) SetMaxPlayers(2); });
        playerCount3.onValueChanged.AddListener(isOn => { if (isOn) SetMaxPlayers(3); });
        playerCount4.onValueChanged.AddListener(isOn => { if (isOn) SetMaxPlayers(4); });

        Init();
    }

    private void Init()
    {
        playerCount2.SetIsOnWithoutNotify(true);
        playerCount3.SetIsOnWithoutNotify(false);
        playerCount4.SetIsOnWithoutNotify(false);
        SetMaxPlayers(2);
    }

    protected override void OnClick()
    {
        string roomCode = MakeRoomName(6);
        RoomOptions roomOptions = new RoomOptions()
        {
            MaxPlayers = maxPlayerCount,
        };

        Hashtable customProps = new Hashtable();
        customProps.Add("Slot", gameManager.DataManager.nowSlot);
        customProps.Add("Stage", gameManager.DataManager.saveData.stage);
        customProps.Add("Death", gameManager.DataManager.saveData.death);
        customProps.Add("Hour", gameManager.DataManager.saveData.hour);
        customProps.Add("Minute", gameManager.DataManager.saveData.minute);
        customProps.Add("Second", gameManager.DataManager.saveData.second);
        roomOptions.CustomRoomProperties = customProps;

        gameManager.UIManager.OpenStateDisplay("방 만드는 중...");
        PhotonNetwork.CreateRoom(roomCode, roomOptions, TypedLobby.Default);
    }

    private void SetMaxPlayers(byte count)
    {
        maxPlayerCount = count;
        Debug.Log("Max Player Count set to: " + maxPlayerCount);
    }

    private string MakeRoomName(int length)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        char[] arr = new char[length];
        for (int i = 0; i < length; i++)
            arr[i] = chars[Random.Range(0, chars.Length)];
        return new string(arr);
    }
}