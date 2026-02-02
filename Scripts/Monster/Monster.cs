using Photon.Pun;
using UnityEngine;

public class Monster : MonoBehaviour
{
    private PhotonView photonView;

    private void Awake()
    {
        photonView = GetComponent<PhotonView>();
    }

    public void Init(int id)
    {
        photonView.ViewID = id;
    }
}