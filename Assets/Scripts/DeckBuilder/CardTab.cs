using System;
using TMPro;
using UnityEngine;

public class CardTab : MonoBehaviour
{
    [SerializeField] private TextMeshPro _cardName;
    [SerializeField] private TextMeshPro _cardActionCost;
    [SerializeField] private SpriteRenderer _illustrationRenderer;

    [Header("Graphics")]
    [SerializeField] private SpriteRenderer _bgRenderer;
    [SerializeField] private Color _defaultColor;
    [SerializeField] private Color _hoverColor;
    
    private CardData _cardData;

    private void Start()
    {
        _bgRenderer.color = _defaultColor;
    }

    public void LoadCardTabData(CardData cardData)
    {
        _cardData = cardData;
        
        _cardName.text = cardData.name;
        _cardActionCost.text = $"{cardData.ActionCost}";
        _illustrationRenderer.sprite = cardData.Illustration;

    }

    private void OnMouseEnter()
    {
        _bgRenderer.color = _hoverColor;
    }

    private void OnMouseExit()
    {
        _bgRenderer.color = _defaultColor;
    }

    private void OnMouseDown()
    {
        DeckEvents.RemoveCardFromDeck(_cardData);
    }
}
