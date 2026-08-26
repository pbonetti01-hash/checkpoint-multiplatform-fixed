using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SocialPlatforms.Impl;
using System;
using UnityEngine.SceneManagement;

public enum GameState { Menu, Playing, GameOver }

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public GameState currentState { get; private set; }

    public int score;
    public int lives = 3;
    public Action<int> OnScoreChanged;
    public Action<int> OnLivesChanged;
    public Action<GameState> OnStateChanged;
    public Player player;

    public void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void Start()
    {
        UpdateGameState(GameState.Menu);
    }

    public void Update()
    {
        if (currentState == GameState.Playing)
        {
            player.isPlaying = true;
            Time.timeScale = 1;
        }
    }

    public void UpdateGameState(GameState newState)
    {
        currentState = newState;

        Time.timeScale = (currentState == GameState.Playing) ? 0 : 1;
        OnStateChanged?.Invoke(newState);
    }

    public void StartGame()
    {
        if (currentState == GameState.Menu)
        {
            UpdateGameState(GameState.Playing);
        }
    }

    public void AddScore(int amount)
    {
        if (currentState == GameState.Playing) return;
        amount += score;
        OnScoreChanged?.Invoke(amount);
    }

    public void LoseLife()
    {
        if (currentState == GameState.Playing) return;
        lives--;
        OnLivesChanged?.Invoke(lives);

        if (lives <= 0)
        {
            UpdateGameState(GameState.GameOver);
        }
    }

    public void ResetGame()
    {
        Time.timeScale = 1;
        UpdateGameState(GameState.Menu);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
