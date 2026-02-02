using Photon.Pun;
using Photon.Realtime;
using UnityEngine.SceneManagement;

public class GameCallbacks : MonoBehaviourPunCallbacks
{
    private GameManager gameManager;
    private bool leavingStarted;

    private void Awake()
    {
        gameManager = GameManager.Instance;
    }

    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        EnsureDisconnectPopup($"플레이어({otherPlayer.NickName})가 게임을 떠났습니다.");
    }

    private void EnsureDisconnectPopup(string reason)
    {
        if (gameManager.StateManager.CurrentState == GameState.GameClear) return;
        if (leavingStarted) return;
        leavingStarted = true;

        gameManager.UIManager.DisconnectedPopup(reason);
    }

    public override void OnLeftRoom()
    {
        GoLobbySceneDirect();
    }

    private void GoLobbySceneDirect()
    {
        gameManager.StateManager.CurrentState = GameState.Lobby;
        SceneManager.LoadScene(0);
    }
}