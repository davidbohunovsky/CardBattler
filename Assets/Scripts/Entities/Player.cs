using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Timeline;

public class Player : MonoBehaviour
{
    [SerializeField] private GameObject _playerSprite;
    [SerializeField] private Animator _animationController;
    
    [Header("Components")]
    [SerializeField] private Health _health;
    
    [Header("VFX")]
    [SerializeField] private ParticleSystem _healVFX;
    
    private Vector3 _originalPosition;
    
    private void Awake()
    {
        _originalPosition = gameObject.transform.position;
    }

    private void OnEnable()
    {
        PlayerEvents.OnPlayerHit += HandlePlayerHit;
        PlayerEvents.OnCardPlayed += HandleCardPlayed;
    }

    private void HandlePlayerHit(int damage)
    {
        _health.TakeDamage(damage);
        if (!_health.IsAlive)
        {
            InvokeDeath();
        }
    }
    
    private void HandleCardPlayed(CardData card)
    {
        if (card.AttackPower > 0) // Cardtype == Attack
        {
            Attack(card);
        }

        if (card.HealPower > 0)
        {
            Heal(card);
        }
    }
    
    private void OnDisable()
    {
        PlayerEvents.OnPlayerHit -= HandlePlayerHit;
        PlayerEvents.OnCardPlayed -= HandleCardPlayed;
    }

    private void InvokeDeath()
    {
        _animationController.Play("Death");
        PlayerEvents.PlayerDeath();
    }
    
    #region Attack
  
    private void Attack(CardData card)
    {
        StartCoroutine(PlayerAttackAnimation(card));
    }

    private IEnumerator PlayerAttackAnimation(CardData card)
    {
        var targetPosition = _originalPosition + new Vector3(4f, 0f, 0f);
        float duration = 0.5f;
        float timeElapsed = 0f;

        while (timeElapsed < duration)
        {
            _playerSprite.transform.position = Vector3.Lerp(_originalPosition, targetPosition, timeElapsed / duration);
            timeElapsed += Time.deltaTime;
            yield return null;
        }

        _animationController.Play(card.AnimationString);
        EnemyEvents.EnemyHit(card);
            
        yield return new WaitForSeconds(1f);
        
        timeElapsed = 0f;
        
        while (timeElapsed < duration)
        {
            _playerSprite.transform.position = Vector3.Lerp(targetPosition, _originalPosition, timeElapsed / duration);
            timeElapsed += Time.deltaTime;
            yield return null;
        }
        
        _playerSprite.transform.position = _originalPosition;
        PlayerEvents.CardActionCompleted();
        yield return null;
    }
    
    #endregion
    
    #region Heal

    private void Heal(CardData card)
    {
        _healVFX.Play();
        _health.HealDamage(card.HealPower);
        PlayerEvents.PlayerHealed();
        PlayerEvents.CardActionCompleted();
    }
    
    #endregion
}
