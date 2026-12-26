using System;
using UnityEngine;

public static class EnemyEvents 
{
    public static event Action<CardData> OnEnemyHit;

    public static void EnemyHit(CardData card) => OnEnemyHit?.Invoke(card);
}
