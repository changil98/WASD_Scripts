using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine;

public partial class LobbyCallbacks : MonoBehaviourPunCallbacks
{
    [Header("Popup")]
    [SerializeField] private GameObject mainPopup;
    [SerializeField] private GameObject createPopup;
    [SerializeField] private GameObject joinPopup;

    [Header("Main Object")]
    [SerializeField] private GameObject nameInputFieldObject;
    [SerializeField] private GameObject connectServerButtonObject;
    [SerializeField] private GameObject openCreatePanelButtonObject;
    [SerializeField] private GameObject openJoinPanelButtonObject;

    private GameManager gameManager;

    private void Awake()
    {
        gameManager = GameManager.Instance;

        ConnectServer(PhotonNetwork.IsConnectedAndReady);
    }

    private void ConnectServer(bool isConnet)
    {
        if (nameInputFieldObject != null)
            nameInputFieldObject.SetActive(!isConnet);

        if (connectServerButtonObject != null)
            connectServerButtonObject.SetActive(!isConnet);

        if (openCreatePanelButtonObject != null)
            openCreatePanelButtonObject.SetActive(isConnet);

        if (openJoinPanelButtonObject != null)
            openJoinPanelButtonObject.SetActive(isConnet);
    }

    private void Disconnect()
    {
        if (mainPopup != null)
            mainPopup.SetActive(true);

        if (createPopup != null)
            createPopup.SetActive(false);

        if (joinPopup != null)
            joinPopup.SetActive(false);

        ConnectServer(false);
    }

    public override void OnConnectedToMaster()
    {
        PhotonNetwork.SendRate = 60;
        PhotonNetwork.SerializationRate = 30;

        PhotonNetwork.AutomaticallySyncScene = true;

        if (!PhotonNetwork.InLobby)
            PhotonNetwork.JoinLobby();
    }

    public override void OnJoinedLobby()
    {
        gameManager.UIManager.CloseStateDisplay();
        ConnectServer(true);
    }

    public override void OnJoinedRoom()
    {
        if (PhotonNetwork.IsMasterClient)
            PhotonNetwork.LoadLevel(1);
    }

    public override void OnCreateRoomFailed(short returnCode, string message)
    {
        gameManager.UIManager.CloseStateDisplay();
        gameManager.UIManager.CheckError("방 생성에 실패했습니다.\n잠시 후 다시 시도해 주세요.");
    }

    public override void OnJoinRoomFailed(short returnCode, string message)
    {
        string cause;
        switch (returnCode)
        {
            case 32758: cause = "해당 방을 찾을 수 없습니다.\n방 번호 / 이름을 확인해 주세요."; break;
            case 32764: cause = "해당 방은 현재 입장할 수 없습니다.\n(방이 닫혀있음)"; break;
            case 32765: cause = "해당 방은 인원이 가득 찼습니다."; break;
            case 32762: cause = "서버 상태가 불안정합니다.\n잠시 후 다시 시도해 주세요."; break;
            default: cause = "방 참가에 실패했습니다.\n다시 시도해 주세요."; break;
        }
        gameManager.UIManager.CloseStateDisplay();
        gameManager.UIManager.CheckError(cause);
    }

    public override void OnDisconnected(DisconnectCause cause)
    {
        if (!isActiveAndEnabled) return;

        if (gameManager != null && gameManager.UIManager != null)
        {
            gameManager.UIManager.CloseStateDisplay();
            gameManager.UIManager.CheckError("서버와 연결이 끊어졌습니다.");
        }

        Disconnect();
    }
}