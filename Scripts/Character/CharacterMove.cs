using Photon.Pun;
using UnityEngine;

public class CharacterMove : MonoBehaviour
{
    private GameManager gameManager;

    private Rigidbody2D rb;
    private Animator animator;
    private PhotonView photonView;

    [SerializeField] private float speed = 5f;
    [SerializeField] private bool enableW, enableA, enableS, enableD;
    private bool W, A, S, D;
    private Vector2 spawnPoint;

    private void Awake()
    {
        gameManager = GameManager.Instance;

        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        photonView = GetComponent<PhotonView>();

        if (PhotonNetwork.LocalPlayer.CustomProperties.TryGetValue("Keys", out var value))
        {
            string[] str = value.ToString().Split(',');
            foreach (var s in str)
            {
                switch (s)
                {
                    case "W": enableW = true; break;
                    case "A": enableA = true; break;
                    case "S": enableS = true; break;
                    case "D": enableD = true; break;
                }
            }
        }
    }

    private void Update()
    {
        if (gameManager == null || gameManager.StateManager.CurrentState != GameState.Playing) return;

        HandleKey(KeyCode.W, enableW);
        HandleKey(KeyCode.A, enableA);
        HandleKey(KeyCode.S, enableS);
        HandleKey(KeyCode.D, enableD);
    }

    private void HandleKey(KeyCode keyCode, bool enable)
    {
        if (!enable) return;

        if (Input.GetKeyDown(keyCode))
            photonView.RPC(nameof(RpcSetKeyState), RpcTarget.MasterClient, keyCode);
    }

    [PunRPC]
    private void RpcSetKeyState(KeyCode keyCode)
    {
        if (!PhotonNetwork.IsMasterClient) return;
        if (gameManager.StateManager.CurrentState != GameState.Playing) return;

        switch (keyCode)
        {
            case KeyCode.W: W = true; A = false; S = false; D = false; break;
            case KeyCode.A: W = false; A = true; S = false; D = false; break;
            case KeyCode.S: W = false; A = false; S = true; D = false; break;
            case KeyCode.D: W = false; A = false; S = false; D = true; break;
        }
    }

    private void FixedUpdate()
    {
        if (!PhotonNetwork.IsMasterClient) return;

        if (gameManager == null || gameManager.StateManager.CurrentState != GameState.Playing)
        {
            rb.linearVelocity = Vector2.zero;
            animator.SetBool("IsMove", false);
            return;
        }

        Vector2 dir = Vector2.zero;
        if (W) dir += Vector2.up;
        if (A) dir += Vector2.left;
        if (S) dir += Vector2.down;
        if (D) dir += Vector2.right;

        bool isMove = dir.sqrMagnitude > 0.001f;
        dir = isMove ? dir.normalized : Vector2.zero;

        animator.SetBool("IsMove", isMove);
        if (isMove)
        {
            animator.SetFloat("MoveX", dir.x);
            animator.SetFloat("MoveY", dir.y);
        }

        rb.linearVelocity = dir * speed;
    }

    private void OnEnable()
    {
        if (gameManager != null)
            gameManager.StateManager.OnGameStateChanged += StopMove;
    }

    private void OnDisable()
    {
        if (gameManager != null)
            gameManager.StateManager.OnGameStateChanged -= StopMove;
    }

    private void StopMove(GameState gameState)
    {
        if (gameState == GameState.GameOver)
        {
            rb.linearVelocity = Vector2.zero;
            Respawn();
            animator.SetBool("IsMove", false);
            W = A = S = D = false;
        }
        else if (gameState == GameState.StageClear)
        {
            rb.linearVelocity = Vector2.zero;
            animator.SetBool("IsMove", false);
            W = A = S = D = false;
        }
    }

    public void Spawn(Vector2 spawn)
    {
        spawnPoint = spawn;
        transform.position = spawnPoint;
    }

    private void Respawn()
    {
        transform.position = spawnPoint;
    }
}