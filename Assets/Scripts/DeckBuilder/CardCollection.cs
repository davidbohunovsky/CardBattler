using System;
using System.Collections.Generic;
using UnityEngine;

public class CardCollection : MonoBehaviour
{
    [SerializeField] private List<CardData> _availableCards;
    [SerializeField] private Transform[] _cardSlots;
    [SerializeField] private Card _cardPrefab;

    private void Start()
    {
        for (int i = 0; i < _availableCards.Count; i++)
        {
            AddCardToCollection(i);
        }
    }

    private void AddCardToCollection(int cardIndex)
    {
        var card = Instantiate(_cardPrefab, _cardSlots[cardIndex].position, Quaternion.identity);
        card.transform.parent = _cardSlots[cardIndex];
        card.LoadCardData(_availableCards[cardIndex]);
    }
}
