using Photon.Pun;
using UnityEngine;

public class Collection : MonoBehaviour
{
    private GameManager gameManager;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Collider2D col;
    private PhotonView photonView;

    private bool isCollect;

    private void Awake()
    {
        gameManager = GameManager.Instance;

        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
        photonView = GetComponent<PhotonView>();
    }

    private void OnEnable()
    {
        if (gameManager != null)
            gameManager.StateManager.OnGameStateChanged += ResetItem;
    }

    private void OnDisable()
    {
        if (gameManager != null)
            gameManager.StateManager.OnGameStateChanged -= ResetItem;
    }

    public void Init(int id)
    {
        photonView.ViewID = id;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!PhotonNetwork.IsMasterClient) return;
        if (!collision.CompareTag("Player")) return;
        if (isCollect) return;

        photonView.RPC(nameof(RpcCollect), RpcTarget.All);
    }

    [PunRPC]
    void RpcCollect()
    {
        isCollect = true;
        col.enabled = false;
        animator.SetBool("IsCollect", isCollect);
        gameManager.ObjectiveManager.Collect();
        gameManager.SoundManager.PlayCollect();
    }

    private void OnCollect()
    {
        if (!isCollect) return;
        spriteRenderer.enabled = false;
    }

    private void ResetItem(GameState gameState)
    {
        if (!PhotonNetwork.IsMasterClient) return;
        if (gameState != GameState.GameOver) return;
        if (!isCollect) return;

        photonView.RPC(nameof(Retrurn), RpcTarget.All);
    }

    [PunRPC]
    private void Retrurn()
    {
        isCollect = false;
        animator.SetBool("IsCollect", false);
        spriteRenderer.enabled = true;
        col.enabled = true;
    }
}