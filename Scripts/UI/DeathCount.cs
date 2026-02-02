using Photon.Pun;
using TMPro;
using UnityEngine;

public class DeathCount : MonoBehaviour
{
    private GameManager gameManager;

    private TMP_Text countText;

    private int deathCount;

    private void Awake()
    {
        gameManager = GameManager.Instance;

        countText = GetComponentInChildren<TMP_Text>();
    }

    private void Start()
    {
        if (PhotonNetwork.CurrentRoom.CustomProperties.TryGetValue("Death", out var stage))
            deathCount = (int)stage;
        else
            deathCount = 0;

        SetDeathCount(deathCount);
    }

    private void OnEnable()
    {
        if (gameManager != null)
            gameManager.StateManager.OnGameStateChanged += IncreaseDeathCount;
    }

    private void OnDisable()
    {
        if (gameManager != null)
            gameManager.StateManager.OnGameStateChanged -= IncreaseDeathCount;
    }

    private void IncreaseDeathCount(GameState gameState)
    {
        if (gameState != GameState.GameOver && gameState != GameState.GameClear) return;

        if (gameState == GameState.GameOver)
        {
            deathCount++;
            SetDeathCount(deathCount);
        }

        if (PhotonNetwork.IsMasterClient)
            gameManager.DataManager.saveData.death = deathCount;
    }

    private void SetDeathCount(int count)
    {
        countText.text = $"Death : {count}";
    }
}