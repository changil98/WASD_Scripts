using Photon.Pun;
using TMPro;
using UnityEngine;
using Photon.Realtime;

public class ConnectServerButton : BaseButton
{
    [SerializeField] private TMP_InputField nameInputField;

    protected override void OnClick()
    {
        Debug.Log($"clicked, state={PhotonNetwork.NetworkClientState}");
        var state = PhotonNetwork.NetworkClientState;
        if (state != ClientState.Disconnected && state != ClientState.PeerCreated) return;

        PhotonNetwork.NickName = !string.IsNullOrEmpty(nameInputField.text)
            ? nameInputField.text
            : "Player" + Random.Range(1000, 9999);

        PhotonNetwork.PhotonServerSettings.AppSettings.AppVersion = "0.1";
        PhotonNetwork.PhotonServerSettings.AppSettings.FixedRegion = "kr";

        PhotonNetwork.ConnectUsingSettings();
        GameManager.Instance.UIManager.OpenStateDisplay("서버 연결 중...");
    }
}