using UnityEngine;

public class DoorButton : MonoBehaviour
{
    [SerializeField] private Animator[] doors;

    private GameManager gameManager;

    private Animator buttonAnimator;

    private void Awake()
    {
        gameManager = GameManager.Instance;

        buttonAnimator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        gameManager.StateManager.OnGameStateChanged += ResetDoor;
    }

    private void OnDisable()
    {
        gameManager.StateManager.OnGameStateChanged -= ResetDoor;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            SetDoorAnimator(true);
        }
    }

    private void ResetDoor(GameState gameState)
    {
        if (gameState != GameState.GameOver) return;

        SetDoorAnimator(false);
    }

    private void SetDoorAnimator(bool b)
    {
        buttonAnimator.SetBool("IsActive", b);

        foreach (var door in doors)
        {
            door.SetBool("IsOpen", b);
            var col = door.GetComponent<Collider2D>();
            col.enabled = !b;
        }
    }
}