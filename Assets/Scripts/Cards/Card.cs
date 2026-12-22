using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

[RequireComponent(typeof(Collider2D))]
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
    
    private Collider2D _cardCollider;
    private SortingGroup _sortingGroup;
    
    private Vector3 _originalScale;
    private Vector3 _originalPosition;
    private int _originalSortingGroup;

    // Track whenever card is being dragged
    private static bool _isBeingDragged = false;
    
    public CardData CardData { get; private set; }
    
    private void Awake()
    {
        _cardCollider = GetComponent<Collider2D>();
        _sortingGroup = GetComponent<SortingGroup>();
    }

    void Start()
    {
        _originalScale = transform.localScale;
        _originalPosition = transform.localPosition;
        _originalSortingGroup = _sortingGroup.sortingOrder;
    }

    private void OnDestroy()
    {
        // Check if destroyed card is in fact being dragged card
        _isBeingDragged = false;
    }

    public void SetInteractable(bool interactable)
    {
        _cardCollider.enabled = interactable;
    }
    
    public void LoadCardData(CardData cardData)
    {
        CardData = cardData;
        _cardName.text = cardData.Name;
        _cardDescription.text = cardData.Description;
        _cardActionCost.text = $"{cardData.ActionCost}";
        _illustrationRenderer.sprite = cardData.Illustration;
    }
    
    private void OnMouseEnter()
    {
        if (_isBeingDragged) return;
        
        Debug.Log("Mouse enter");
        _sortingGroup.sortingOrder += 10;
        transform.localScale = _originalScale * _hoverScale;
        transform.localPosition += new Vector3(0, _hoverOffset, 0);
    }

    private void OnMouseExit()
    {
        if (_isBeingDragged) return;
        
        Debug.Log("Mouse exit");
        _sortingGroup.sortingOrder = _originalSortingGroup;
        transform.localScale = _originalScale;
        transform.localPosition = _originalPosition;
    }

    private void OnMouseDown()
    {
        _isBeingDragged = true;
    }

    private void OnMouseDrag()
    {
        gameObject.transform.position = GetMousePosition();
    }

    private void OnMouseUp()
    {
        Debug.Log("Mouse Up");
        _isBeingDragged = false;
        _sortingGroup.sortingOrder = _originalSortingGroup;
        transform.localScale = _originalScale;
        transform.localPosition = _originalPosition;
    }

    private Vector3 GetMousePosition()
    {
        var camera = Camera.main;
        if(camera == null) return Vector3.zero;
        
        // Position on the screen instead of world positions 
        Vector3 mousePosition = Mouse.current.position.ReadValue();
        mousePosition.z = transform.position.z - camera.transform.position.z;

        return camera.ScreenToWorldPoint(mousePosition);
    }
}
