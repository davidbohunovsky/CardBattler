using System;
using UnityEngine;

public static class EnemyEvents 
{
    public static event Action<CardData> OnEnemyHit;
    public static event Action OnEnemyDeath;

    public static void EnemyHit(CardData card) => OnEnemyHit?.Invoke(card);
    public static void EnemyDeath() => OnEnemyDeath?.Invoke();
}
