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
        PlayerEvents.OnCardPlayed += HandleCardPlayed;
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
        PlayerEvents.OnCardPlayed -= HandleCardPlayed;
    }

    #region Attack
  
    private void Attack(CardData card)
    {
        StartCoroutine(PlayerAttackAnimation());
    }

    private IEnumerator PlayerAttackAnimation()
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
        
        _animationController.Play("Attack");
        yield return new WaitForSeconds(0.75f);
        
        timeElapsed = 0f;
        
        while (timeElapsed < duration)
        {
            _playerSprite.transform.position = Vector3.Lerp(targetPosition, _originalPosition, timeElapsed / duration);
            timeElapsed += Time.deltaTime;
            yield return null;
        }
        
        _playerSprite.transform.position = _originalPosition;
        yield return null;
    }
    
    #endregion
    
    #region Heal

    private void Heal(CardData card)
    {
        _healVFX.Play();
        _health.HealDamage(card.HealPower);
    }
    
    #endregion
}
