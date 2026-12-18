using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class EventManager : MonoBehaviour
{
    [Header("Scene")]
    [SerializeField] private bool gameplayScene;
    [SerializeField] private string gameplaySceneName = "SampleScene";

    [Header("Gameplay")]
    [SerializeField] private GameObject pauseScreen;
    [SerializeField] private Health playerHealth;

    private readonly Dictionary<Health, Action> enemyDeathHandlers = new Dictionary<Health, Action>();
    private bool paused;
    private bool gameEnded;
    private bool enemySetupValid = true;

    public int EnemiesRemaining => enemyDeathHandlers.Count;

    private void Start()
    {
        Time.timeScale = 1f;
        if (!gameplayScene)
        {
            SetCursorLocked(false);
            return;
        }

        if (pauseScreen != null) pauseScreen.SetActive(false);

        if (playerHealth == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) playerHealth = player.GetComponentInParent<Health>();
        }
        if (playerHealth != null) playerHealth.OnDeath += EndGame;

        foreach (GameObject enemy in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            Health health = enemy.GetComponent<Health>();
            if (health == null)
            {
                enemySetupValid = false;
                continue;
            }
            if (health.IsDead || enemyDeathHandlers.ContainsKey(health)) continue;
            Action handler = () => EnemyDied(health);
            enemyDeathHandlers.Add(health, handler);
            health.OnDeath += handler;
        }
        SetCursorLocked(true);
    }

    private void Update()
    {
        if (!gameplayScene || gameEnded || Keyboard.current == null ||
            !Keyboard.current.escapeKey.wasPressedThisFrame) return;

        SetPaused(!paused);
    }

    private void EnemyDied(Health health)
    {
        if (!enemyDeathHandlers.TryGetValue(health, out Action handler)) return;
        health.OnDeath -= handler;
        enemyDeathHandlers.Remove(health);
        if (EnemiesRemaining == 0 && enemySetupValid) EndGame();
    }

    private void EndGame()
    {
        if (gameEnded) return;
        gameEnded = true;
        SetPaused(true);
    }

    private void SetPaused(bool shouldPause)
    {
        paused = shouldPause;
        Time.timeScale = paused ? 0f : 1f;
        if (pauseScreen != null) pauseScreen.SetActive(paused);
        SetCursorLocked(!paused);
    }

    private static void SetCursorLocked(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }

    public void StartGame() => LoadScene(gameplaySceneName);
    public void Restart() => LoadScene(SceneManager.GetActiveScene().name);

    public void LoadScene(string sceneName)
    {
        if (string.IsNullOrWhiteSpace(sceneName) || !Application.CanStreamedLevelBeLoaded(sceneName))
        {
            return;
        }
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    private void OnDestroy()
    {
        if (playerHealth != null) playerHealth.OnDeath -= EndGame;
        foreach (KeyValuePair<Health, Action> entry in enemyDeathHandlers)
            if (entry.Key != null) entry.Key.OnDeath -= entry.Value;
        enemyDeathHandlers.Clear();
        Time.timeScale = 1f;
    }
}
