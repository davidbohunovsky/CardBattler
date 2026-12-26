using System;
using System.Collections;
using UnityEngine;

public class TurnSystem : MonoBehaviour
{
    [SerializeField] private float _turnWaitTime = 3f;
    
    private void OnEnable()
    {
        PlayerEvents.OnCardPlayed += CardPlayed;
    }

    private void CardPlayed(CardData card)
    {
        TurnEvents.PlayerTurnEnd();
        StartCoroutine(EnemyTurn());
    }

    private void OnDisable()
    {
        PlayerEvents.OnCardPlayed -= CardPlayed;
    }

    private IEnumerator EnemyTurn()
    {
        yield return new WaitForSeconds(_turnWaitTime);
        TurnEvents.EnemyTurnStart();
        
        yield return new WaitForSeconds(_turnWaitTime);
        TurnEvents.PlayerTurnStart();
        
    }
}
