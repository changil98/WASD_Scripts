using System;
using UnityEngine;

public enum GameState
{
    Lobby,
    Room,
    Playing,
    GameOver,
    StageClear,
    GameClear
}

public class StateManager : MonoBehaviour
{
    private GameState currentState = GameState.Lobby;
    public GameState CurrentState
    {
        get { return currentState; }
        set
        {
            currentState = value;
            OnGameStateChanged?.Invoke(currentState);
        }
    }

    public event Action<GameState> OnGameStateChanged;

    public event Action OnStageClear;
    public bool isPossibleClear = false;

    private bool initialized;

    public void Initialize()
    {
        if (initialized) return;
        initialized = true;
    }

    public void StageClear()
    {
        CurrentState = GameState.StageClear;
        OnStageClear?.Invoke();
    }
}