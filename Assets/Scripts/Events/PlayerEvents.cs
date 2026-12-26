using System;
using UnityEngine;

public static class PlayerEvents
{
    public static event Action OnReshuffleRequested;
    public static event Action OnCardDrawRequested;
   public static event Action<CardData> OnCardPlayed;
   public static event Action<int> OnPlayerHit;
   public static event Action OnPlayerDeath;
   public static event Action OnPlayerHealed;
   public static event Action OnCardActionCompleted;
    
   public static void CardPlayed(CardData card) => OnCardPlayed?.Invoke(card);
   
   public static void PlayerHit(int damage) => OnPlayerHit?.Invoke(damage);
   public static void PlayerDeath() => OnPlayerDeath?.Invoke();
   public static void CardDrawRequested() => OnCardDrawRequested?.Invoke();
   public static void  ReshuffleRequested() => OnReshuffleRequested?.Invoke();
   public static void PlayerHealed() => OnPlayerHealed?.Invoke();
   public static void CardActionCompleted() => OnCardActionCompleted?.Invoke();
}
