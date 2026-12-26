using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DeckData", menuName = "Scriptable Objects/DeckData")]
public class DeckData : ScriptableObject
{
    [SerializeField] private List<CardData> _cards = new();

    public IReadOnlyList<CardData> Cards => _cards;

    private void OnValidate()
    {
        if (_cards.Count > AppConstants.MAX_CARDS)
        {
            Debug.LogWarning($"{name}: a deck can have at most {AppConstants.MAX_CARDS} cards.", this);
            _cards.RemoveRange(AppConstants.MAX_CARDS, _cards.Count - AppConstants.MAX_CARDS);
        }
    }
}