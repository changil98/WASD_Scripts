using Photon.Pun;
using TMPro;
using UnityEngine;

public class JoinRoomButton : BaseButton
{
    [SerializeField] private TMP_InputField roomCodeInputField;

    private GameManager gameManager;

    protected override void Awake()
    {
        base.Awake();
        gameManager = GameManager.Instance;
    }

    protected override void OnClick()
    {
        if (string.IsNullOrEmpty(roomCodeInputField.text))
        {
            gameManager.UIManager.CheckError("방 코드를 입력해 주세요.");
            return;
        }

        gameManager.UIManager.OpenStateDisplay("방 참가 중...");
        PhotonNetwork.JoinRoom(roomCodeInputField.text);
    }
}