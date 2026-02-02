using TMPro;
using UnityEngine;

public class CollectionCount : MonoBehaviour
{
    private GameManager gameManager;
    private TMP_Text countText;

    private int currentCount;
    private int demandCount;

    private void Awake()
    {
        gameManager = GameManager.Instance;

        countText = GetComponentInChildren<TMP_Text>();
    }

    private void OnEnable()
    {
        gameManager.ObjectiveManager.OnCollect += Collect;
        gameManager.StateManager.OnGameStateChanged += ResetCount;
    }

    private void OnDisable()
    {
        gameManager.ObjectiveManager.OnCollect -= Collect;
        gameManager.StateManager.OnGameStateChanged -= ResetCount;
    }

    public void InitCollectionCount(int demand)
    {
        currentCount = 0;
        demandCount = demand;
        gameManager.StateManager.isPossibleClear = false;
        SetCollectionCount(currentCount, demandCount);
    }

    private void Collect()
    {
        currentCount++;
        SetCollectionCount(currentCount, demandCount);
        if (currentCount == demandCount)
        {
            gameManager.StateManager.isPossibleClear = true;
        }
        else gameManager.StateManager.isPossibleClear = false;
    }

    private void ResetCount(GameState gameState)
    {
        if (gameState == GameState.GameOver || gameState == GameState.StageClear)
        {
            currentCount = 0;
            gameManager.StateManager.isPossibleClear = false;
            SetCollectionCount(currentCount, demandCount);
        }
    }

    private void SetCollectionCount(int currnet, int demand)
    {
        countText.text = $"{currnet} : {demand}";
    }
}