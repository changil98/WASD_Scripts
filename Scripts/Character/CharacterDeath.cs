using Photon.Pun;
using UnityEngine;

public class CharacterDeath : MonoBehaviour
{
    [SerializeField] private GameObject gameOverEffect;

    private GameObject effectInstance;
    private Animator effectAnimator;

    private PhotonView photonView;
    private SpriteRenderer spriteRenderer;

    private GameManager gameManager;

    private bool isDead;

    private void Awake()
    {
        gameManager = GameManager.Instance;

        photonView = GetComponent<PhotonView>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!PhotonNetwork.IsMasterClient) return;
        if (gameManager.StateManager.CurrentState != GameState.Playing) return;
        if (isDead) return;

        if (collision.gameObject.CompareTag("Wall"))
            photonView.RPC(nameof(RpcGameOver), RpcTarget.All);
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (!PhotonNetwork.IsMasterClient) return;
        if (gameManager.StateManager.CurrentState != GameState.Playing) return;
        if (isDead) return;

        if (collision.gameObject.CompareTag("Spikes"))
        {
            Animator animator = collision.gameObject.GetComponent<Animator>();
            if (animator != null && animator.GetCurrentAnimatorStateInfo(0).IsName("Spikes_On"))
                photonView.RPC(nameof(RpcGameOver), RpcTarget.All);
        }
        else if (collision.gameObject.CompareTag("Monster") || collision.gameObject.CompareTag("Lazer"))
        {
            photonView.RPC(nameof(RpcGameOver), RpcTarget.All);
        }
    }

    [PunRPC]
    private void RpcGameOver()
    {
        if (isDead) return;

        gameManager.SoundManager.PlayGameOver();
        isDead = true;
        spriteRenderer.enabled = false;

        var deathPosition = transform.position;

        if (effectInstance == null)
        {
            effectInstance = Instantiate(gameOverEffect, deathPosition, Quaternion.identity);
            effectAnimator = effectInstance.GetComponent<Animator>();
            effectAnimator.GetComponent<GameOverEffect>().Init(this);
        }

        effectInstance.SetActive(true);
        effectInstance.transform.position = deathPosition;

        if (effectAnimator == null)
            effectAnimator = effectInstance.GetComponent<Animator>();

        effectAnimator.SetBool("IsGameOver", true);
        gameManager.StateManager.CurrentState = GameState.GameOver;
        gameManager.StateManager.isPossibleClear = false;
    }

    public void ReturnSetting()
    {
        isDead = false;
        spriteRenderer.enabled = true;
        gameManager.StateManager.CurrentState = GameState.Playing;
        gameManager.DataManager.Save();
    }
}