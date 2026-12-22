using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game Settings")]
    [SerializeField] private int startingLives = 3;

    public int CurrentLives { get; private set;  }
    public bool IsGameOver { get; private set;  }

    public event Action<int> OnLivesChanged;
    public event Action OnGameOver;

    private void Awake()
    {
        // Enforce singleton
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        CurrentLives = startingLives;
        IsGameOver = false;
        OnLivesChanged?.Invoke(CurrentLives);
    }

    public void LoseLife()
    {
        if (IsGameOver) return;

        CurrentLives = Mathf.Max(0, CurrentLives - 1);
        OnLivesChanged?.Invoke(CurrentLives);
        Debug.Log($"Life lost! Remaining lives: {CurrentLives}");

        if (CurrentLives <= 0)
        {
            TriggerGameOver();
        }
    }

    private void TriggerGameOver()
    {
        IsGameOver = true;
        OnGameOver?.Invoke();
        Debug.Log("GAME OVER");
    }
}
