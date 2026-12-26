using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : Singleton<GameManager>
{
    [SerializeField] private GameObject _gameResult;
    [SerializeField] private TextMeshProUGUI _gameResultText;
    
    [Header("Config")]
    [SerializeField] private float _transitionDelay;
    
    public bool IsGameActive { get; private set; }
    
    protected override void Awake()
    {
        base.Awake();
        IsGameActive = true;
    }

    private void OnEnable()
    {
        EnemyEvents.OnEnemyDeath += HandleEnemyDeath;
        PlayerEvents.OnPlayerDeath += HandlePlayerDeath;
        
    }

    private void HandleEnemyDeath()
    {
        _gameResult.SetActive(true);
        _gameResultText.text = "VICTORY";
        IsGameActive = false;
        StartCoroutine(Restart());
    }

    private void HandlePlayerDeath()
    {
        _gameResult.SetActive(true);
        _gameResultText.text = "GAME OVER";
        IsGameActive = false;
        StartCoroutine(Restart());
    }
    
    private void OnDisable()
    {
        EnemyEvents.OnEnemyDeath -= HandleEnemyDeath;
        PlayerEvents.OnPlayerDeath-= HandlePlayerDeath;
    }

    private IEnumerator Restart()
    {
        yield return new WaitForSeconds(_transitionDelay);
        SceneManager.LoadScene("GameScene");
    }
}
