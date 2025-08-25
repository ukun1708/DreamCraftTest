using System;
using System.Collections;
using UnityEngine;

public enum GameState
{
    StartGame,
    Lose
}

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public InputManager InputManager { get; private set; }
    public bool IsInitialized { get; private set; }

    public GameState State;
    public event Action<GameState> OnGameStateChanged;

    private void Awake()
    {
        instance = this;
        StartCoroutine(InitGameManager());
    }

    private IEnumerator InitGameManager()
    {
        yield return CreateManagers();
        InputManager.Init();

        IsInitialized = true;
    }

    private IEnumerator CreateManagers()
    {
        InputManager = new();
        yield return null;
    }

    private IEnumerator Start()
    {
        yield return new WaitUntil(() => IsInitialized);
        UpdateGameState(GameState.StartGame);
    }

    public void UpdateGameState(GameState newState)
    {
        State = newState;
        OnGameStateChanged?.Invoke(newState);
    }
}
