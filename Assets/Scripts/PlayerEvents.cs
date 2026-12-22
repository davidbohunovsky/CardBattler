using System;
using UnityEngine;

public class PlayerEvents : MonoBehaviour
{
   public static event Action<CardData> OnCardPlayed;

   public static void CardPlayed(CardData card) => OnCardPlayed?.Invoke(card);
}
