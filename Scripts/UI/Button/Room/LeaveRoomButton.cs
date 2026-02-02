using Photon.Pun;

public class LeaveRoomButton : BaseButton
{
    protected override void OnClick()
    {
        if (PhotonNetwork.InRoom)
            PhotonNetwork.LeaveRoom();
    }
}