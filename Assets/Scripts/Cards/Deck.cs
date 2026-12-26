using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Deck : MonoBehaviour
{
   private const float DECK_VERTICAL_SPACING = 0.1f;
   
   [SerializeField] private GameObject _cardBackPrefab;
   [SerializeField] private DiscardPile _discardPile;
   
   [Header("Config")] 
   [SerializeField] private List<CardData> _drawPile;
   
   private void Start()
   {
      _drawPile = DeckManager.Instance.CurrentDeck.ToList();
      
      Shuffle();
      DrawDeckVisuals();
   }

   public void Shuffle()
   {
      for (int i = 0; i < _drawPile.Count; i++)
      {
         var cardData = _drawPile[i];
         // Fisher-Yates Shuffle
         var randomIndex = UnityEngine.Random.Range(i, _drawPile.Count);
         _drawPile[i] = _drawPile[randomIndex];
         _drawPile[randomIndex] = cardData;
      }
   }

   public void ReshuffleFromDiscardPile()
   {
      _discardPile.MoveCardsToDeck(_drawPile);
      Shuffle();
      DrawDeckVisuals();
   }
   
   public CardData DrawCard()
   {
      if (_drawPile.Count <= 0) return null;
      
      // Draw and remove top card
      var topIndex = _drawPile.Count - 1;
      var cardData = _drawPile[topIndex];
      _drawPile.RemoveAt(topIndex);
      DrawDeckVisuals();
      return cardData;
   }

   private void DrawDeckVisuals()
   {
      foreach (Transform child in transform)
      {
         Destroy(child.gameObject);
      }
      
      for (var i = 0; i < _drawPile.Count; i++)
      {
         var newCardBack = Instantiate(_cardBackPrefab, transform);
         var renderer = newCardBack.GetComponent<SpriteRenderer>();
         if (renderer != null)
         {
            renderer.sortingOrder = i;
         }
         
         newCardBack.transform.localPosition = new Vector3(0f, -i * DECK_VERTICAL_SPACING, 0f);
      }
   }

   private void OnMouseDown()
   {
      if(_drawPile.Count <= 0) 
         return;
      
      if(TurnSystem.Instance.ActionAvailable)
         PlayerEvents.CardDrawRequested();
   }
}
