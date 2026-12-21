using System;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(SortingGroup))]
public class Card : MonoBehaviour
{
    [SerializeField] private TextMeshPro _cardName;
    [SerializeField] private TextMeshPro _cardDescription;
    [SerializeField] private TextMeshPro _cardActionCost;
    [SerializeField] private SpriteRenderer _illustrationRenderer;

    [Header("Config")]
    [SerializeField] private float _hoverScale = 2f;
    [SerializeField] private float _hoverOffset = 0.5f;
    
    private SortingGroup _sortingGroup;
    
    private Vector3 _originalScale;
    private Vector3 _originalPosition;
    private int _originalSortingGroup;

    private void Awake()
    {
        _sortingGroup = GetComponent<SortingGroup>();
    }

    void Start()
    {
        _originalScale = transform.localScale;
        _originalPosition = transform.localPosition;
        _originalSortingGroup = _sortingGroup.sortingOrder;
    }

    public void LoadCardData(CardData cardData)
    {
        _cardName.text = cardData.Name;
        _cardDescription.text = cardData.Description;
        _cardActionCost.text = $"{cardData.ActionCost}";
        _illustrationRenderer.sprite = cardData.Illustration;
    }

    private void OnMouseEnter()
    {
        Debug.Log("Mouse enter");
        _sortingGroup.sortingOrder += 10;
        transform.localScale = _originalScale * _hoverScale;
        transform.localPosition += new Vector3(0, _hoverOffset, 0);
    }

    private void OnMouseExit()
    {
        Debug.Log("Mouse exit");
        _sortingGroup.sortingOrder = _originalSortingGroup;
        transform.localScale = _originalScale;
        transform.localPosition = _originalPosition;
    }
}
