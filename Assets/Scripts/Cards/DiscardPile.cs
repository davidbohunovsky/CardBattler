using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class DiscardPile : MonoBehaviour
{
    private const float DECK_VERTICAL_SPACING = 0.25f;
    
    [SerializeField] private Card _cardBackPrefab;
    
    [Header("Debug")]
    [SerializeField] private List<CardData> _discardPile = new List<CardData>();

    public void DiscardCard(CardData card)
    {
        Debug.Log($"Discarding card: {card}");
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
}
