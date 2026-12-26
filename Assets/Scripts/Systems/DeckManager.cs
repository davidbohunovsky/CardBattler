using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DeckManager : Singleton<DeckManager>
{
    [SerializeField] private DeckData _defaultDeck;
    [SerializeField] private List<CardData> _currentDeck = new List<CardData>();

    public List<CardData> CurrentDeck => _currentDeck;

    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(this);

        _currentDeck = _defaultDeck.Cards.ToList();
    }

    private void OnEnable()
    {
        DeckEvents.OnAddCardToDeck += AddCard;
        DeckEvents.OnRemoveCardFromDeck += RemoveCard;
    }

    private void AddCard(CardData card)
    {
        if (_currentDeck.Count >= AppConstants.MAX_CARDS)
            return;
        
        _currentDeck.Add(card);
        DeckEvents.DeckUpdated();
    }

    // TODO 
    // Removing card is not removing exact card we clicked on but the first with same CardData
    // To remove exact card we can
    // A: Sort cards by type so its not visually seen
    // B: Remove by index instead of CardData
    
    private void RemoveCard(CardData card)
    {
        _currentDeck.Remove(card);
        DeckEvents.DeckUpdated();
    }

    private void OnDisable()
    {
        DeckEvents.OnAddCardToDeck -= AddCard;
        DeckEvents.OnRemoveCardFromDeck -= RemoveCard;
    }
}
