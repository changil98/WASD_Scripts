using Photon.Pun;
using TMPro;
using UnityEngine;

public class CopyRoomCodeButton : BaseButton
{
    [SerializeField] private TMP_Text roomCode;

    protected override void Awake()
    {
        base.Awake();

        if (PhotonNetwork.CurrentRoom != null)
            roomCode.text = PhotonNetwork.CurrentRoom.Name;
    }

    protected override void OnClick()
    {
        if (string.IsNullOrEmpty(roomCode.text)) return;
         
        GUIUtility.systemCopyBuffer = roomCode.text;
    }
}