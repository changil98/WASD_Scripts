using Photon.Pun;
using UnityEngine;

public class Character : MonoBehaviour
{
    private GameManager gameManager;

    private PhotonView photonView;

    private void Awake()
    {
        gameManager = GameManager.Instance;

        photonView = GetComponent<PhotonView>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!PhotonNetwork.IsMasterClient) return;

        if (collision.gameObject.CompareTag("EndPoint") && gameManager.StateManager.isPossibleClear)
                photonView.RPC(nameof(RpcStageClear), RpcTarget.All);      
    }

    [PunRPC]
    private void RpcStageClear()
    {
        Debug.Log("Stage Clear!");
        gameManager.StateManager.StageClear();
    }
}