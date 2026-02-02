using Photon.Pun;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerDisconnectedPopup : MonoBehaviour
{
    [SerializeField] private TMP_Text reasonText;
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private Button lobbyButton;

    private Coroutine timerCo;
    private bool isLeaving;

    private void Awake()
    {
        lobbyButton.onClick.AddListener(GoToLobby);
    }

    private void OnEnable()
    {
        isLeaving = false;
    }

    private void OnDisable()
    {
        if (timerCo != null)
        {
            StopCoroutine(timerCo);
            timerCo = null;
        }
    }

    public void Init(string reason)
    {
        gameObject.SetActive(true);
        reasonText.text = reason;

        if (timerCo != null)
            StopCoroutine(timerCo);

        timerCo = StartCoroutine(StartTimer(5f));
    }

    IEnumerator StartTimer(float time)
    {
        float t = time;
        while (t > 0)
        {
            int sec = Mathf.CeilToInt(t);
            timeText.text = sec.ToString("00");

            t -= Time.unscaledDeltaTime;
            yield return null;
        }

        timeText.text = "00";
        GoToLobby();
    }

    private void GoToLobby()
    {
        if (isLeaving) return;
        isLeaving = true;

        if (timerCo != null)
        {
            StopCoroutine(timerCo);
            timerCo = null;
        }

        if (PhotonNetwork.InRoom)
            PhotonNetwork.LeaveRoom();
        else
            SceneManager.LoadScene(0);

        gameObject.SetActive(false);
    }
}