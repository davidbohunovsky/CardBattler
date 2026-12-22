using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    private void OnEnable()
    {
        PlayerEvents.OnCardPlayed += HandleCardPlayed;
    }

    private void HandleCardPlayed(CardData card)
    { }
    
    private void OnDisable()
    {
        PlayerEvents.OnCardPlayed -= HandleCardPlayed;
    }
}
