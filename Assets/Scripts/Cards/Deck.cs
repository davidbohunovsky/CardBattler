using System;
using System.Collections.Generic;
using UnityEngine;

public class Deck : MonoBehaviour
{
   private const float DECK_VERTICAL_SPACING = 0.1f;
   
   [SerializeField] private PlayerHand _playerHand;
   [SerializeField] private GameObject _cardBackPrefab;
   
   [Header("Config")] 
   [SerializeField] private List<CardData> _drawPile;
   
   private void Start()
   {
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
   
   public CardData DrawCard()
   {
      if (_drawPile.Count <= 0) return null;
      
      // Draw and remove top card
      var topIndex = _drawPile.Count - 1;
      var cardData = _drawPile[topIndex];
      _drawPile.RemoveAt(topIndex);
      return cardData;
   }

   private void DrawDeckVisuals()
   {
      for (var i = 0; i < _drawPile.Count; i++)
      {
         var newCardBack = Instantiate(_cardBackPrefab, transform);
         newCardBack.transform.localPosition = new Vector3(0f, -i * DECK_VERTICAL_SPACING, 0f);
      }
   }

   private void OnMouseDown()
   {
      if(_drawPile.Count <= 0) 
         return;
      
      _playerHand.DrawNextCard();
   }
}
