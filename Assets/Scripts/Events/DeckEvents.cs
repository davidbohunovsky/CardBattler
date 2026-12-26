using System;
using UnityEngine;

public static class DeckEvents
{
    public static event Action<CardData> OnRemoveCardFromDeck;
    public static event Action<CardData> OnAddCardToDeck;
    public static event Action OnDeckUpdated;
    
    public static void RemoveCardFromDeck(CardData cardData) => OnRemoveCardFromDeck?.Invoke(cardData);
    public static void AddCardToDeck(CardData cardData) => OnAddCardToDeck?.Invoke(cardData);
    
    public static void DeckUpdated() => OnDeckUpdated?.Invoke();
    
}
