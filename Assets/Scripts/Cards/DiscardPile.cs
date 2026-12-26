using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class DiscardPile : MonoBehaviour
{
    private const float DECK_VERTICAL_SPACING = 0.25f;
    
    [SerializeField] private Card _cardBackPrefab;
    [SerializeField] private Deck _deck;
    
    [Header("Debug")]
    [SerializeField] private List<CardData> _discardPile = new List<CardData>();

    public void DiscardCard(CardData card)
    {
        _discardPile.Add(card);
        
        var discardedCard = Instantiate(_cardBackPrefab, transform);
        discardedCard.LoadCardData(card);
        discardedCard.SetInteractable(false);
        
        var sortingGroup = discardedCard.GetComponent<SortingGroup>();
        if (sortingGroup != null)
        {
            sortingGroup.sortingOrder = _discardPile.Count;
        }
        
        discardedCard.transform.SetParent(transform);
        discardedCard.transform.localPosition = new Vector3(0f, (_discardPile.Count - 1) * -DECK_VERTICAL_SPACING, 0f);
    }

    public void MoveCardsToDeck(List<CardData> drawPile)
    {
        if (drawPile == null) return;
        if(_discardPile.Count == 0) return;
        
        drawPile.AddRange(_discardPile);
        ClearPile();
    }

    private void ClearPile()
    {
        _discardPile.Clear();
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }
    }
    
    private void OnMouseDown()
    {
        if (!TurnSystem.Instance.ActionAvailable || _discardPile.Count <= 0)
            return;
            
        PlayerEvents.ReshuffleRequested();
        _deck.ReshuffleFromDiscardPile();
    }
}
