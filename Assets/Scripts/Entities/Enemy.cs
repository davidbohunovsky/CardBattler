using System;
using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private GameObject _enemySprite;
    [SerializeField] private Animator _animationController;

    [Header("Components")] 
    [SerializeField] private Health _health;

    [Header("Config")]
    [SerializeField] private int _damage;
    
    private Vector3 _originalPosition;

    private void Start()
    {
        _originalPosition = _enemySprite.transform.position;
    }

    private void OnEnable()
    {
        TurnEvents.OnEnemyTurnStart += Attack;
        EnemyEvents.OnEnemyHit += HandleEnemyHit;
    }

    private void HandleEnemyHit(CardData card)
    {
        Debug.Log("Enemy Hit");
        _health.TakeDamage(card.AttackPower);

        if (!_health.IsAlive)
        {
            InvokeDeath();
        }
    }

    private void OnDisable()
    {
        TurnEvents.OnEnemyTurnStart -= Attack;
        EnemyEvents.OnEnemyHit -= HandleEnemyHit;
    }
    
    private void InvokeDeath()
    {
        _animationController.Play("Death");
        EnemyEvents.EnemyDeath();
    }
    
    
    #region Attack
  
    private void Attack()
    {
        StartCoroutine(AttackAnimation());
    }

    private IEnumerator AttackAnimation()
    {
        var targetPosition = _originalPosition - new Vector3(4f, 0f, 0f);
        float duration = 0.5f;
        float timeElapsed = 0f;

        while (timeElapsed < duration)
        {
            _enemySprite.transform.position = Vector3.Lerp(_originalPosition, targetPosition, timeElapsed / duration);
            timeElapsed += Time.deltaTime;
            yield return null;
        }

        _animationController.Play("Attack");
        PlayerEvents.PlayerHit(_damage);
        yield return new WaitForSeconds(0.75f);
        
        timeElapsed = 0f;
        
        while (timeElapsed < duration)
        {
            _enemySprite.transform.position = Vector3.Lerp(targetPosition, _originalPosition, timeElapsed / duration);
            timeElapsed += Time.deltaTime;
            yield return null;
        }
        
        _enemySprite.transform.position = _originalPosition;
        yield return null;
    }
    
    #endregion
}
