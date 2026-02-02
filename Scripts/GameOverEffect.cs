using UnityEngine;

public class GameOverEffect : MonoBehaviour
{
    private CharacterDeath characterDeath;
    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void Init(CharacterDeath deathHandler)
    {
        characterDeath = deathHandler;
    }

    private void OffGameOver()
    {
        animator.SetBool("IsGameOver", false);
        gameObject.SetActive(false);
        characterDeath.ReturnSetting();
    }
}