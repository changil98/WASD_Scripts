using Photon.Pun;
using System;
using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    private GameManager gameManager;

    private PhotonView photonView;
    private TMP_Text timerText;

    private double startTime;
    private bool started;

    private int hour;
    private int minute;
    private int second;

    private void Awake()
    {
        gameManager = GameManager.Instance;

        photonView = GetComponent<PhotonView>();
        timerText = GetComponentInChildren<TMP_Text>();
    }

    private void OnEnable()
    {
        gameManager.StateManager.OnGameStateChanged += SaveTime;
    }

    private void OnDisable()
    {
        gameManager.StateManager.OnGameStateChanged -= SaveTime;
    }

    private void Start()
    {
        if (!PhotonNetwork.IsMasterClient) return;

        var props = PhotonNetwork.CurrentRoom.CustomProperties;

        int h = props.TryGetValue("Hour", out var hv) ? Convert.ToInt32(hv) : 0;
        int m = props.TryGetValue("Minute", out var mv) ? Convert.ToInt32(mv) : 0;
        double s = props.TryGetValue("Second", out var sv) ? Convert.ToDouble(sv) : 0.0;

        double savedElapsedSeconds = h * 3600d + m * 60d + s;

        photonView.RPC(nameof(RpcStartTimer), RpcTarget.AllBuffered, PhotonNetwork.Time, savedElapsedSeconds);
    }

    private void Update()
    {
        if (!started) return;

        double elapsed = PhotonNetwork.Time - startTime;
        if (elapsed < 0) elapsed = 0;

        int totalSeconds = (int)elapsed;

        hour = totalSeconds / 3600;
        minute = (totalSeconds % 3600) / 60;
        second = totalSeconds % 60;

        timerText.text = $"{hour:00} : {minute:00} : {second:00}";
    }

    [PunRPC]
    private void RpcStartTimer(double photonStartTime, double alreadyElapsedSeconds)
    {
        startTime = photonStartTime - alreadyElapsedSeconds;
        started = true;
    }

    [PunRPC]
    private void RpcStopTimer()
    {
        started = false;
    }

    private void SaveTime(GameState gameState)
    {
        if (gameState != GameState.GameOver && gameState != GameState.GameClear) return;

        if (PhotonNetwork.IsMasterClient)
        {
            gameManager.DataManager.saveData.hour = hour;
            gameManager.DataManager.saveData.minute = minute;
            gameManager.DataManager.saveData.second = second;
        }

        if (gameState == GameState.GameClear)
        {
            gameManager.UIManager.GameClear();
            if (PhotonNetwork.IsMasterClient)
                photonView.RPC(nameof(RpcStopTimer), RpcTarget.All);
        }
    }
}