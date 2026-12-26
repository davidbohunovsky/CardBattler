using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : Singleton<GameManager>
{
    [SerializeField] private TextMeshProUGUI _gameResultText;
    
    [Header("Config")]
    [SerializeField] private float _transitionDelay;
    
    private void OnEnable()
    {
        EnemyEvents.OnEnemyDeath += HandleEnemyDeath;
        PlayerEvents.OnPlayerDeath += HandlePlayerDeath;
        
    }

    private void HandleEnemyDeath()
    {
        _gameResultText.text = "VICTORY";
        StartCoroutine(Restart());
    }

    private void HandlePlayerDeath()
    {
        _gameResultText.text = "GAME OVER";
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
