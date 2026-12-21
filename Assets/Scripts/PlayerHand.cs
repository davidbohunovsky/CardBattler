using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHand : MonoBehaviour
{
   [SerializeField] private Deck _deck = null;
   [SerializeField] private Card _cardPrefab = null;
   [SerializeField] private Transform[] _cardSlots;
   
   [Header("Config")]
   [SerializeField] private int _startingHandSize = 2;

   private List<Card> _cardsInHand = new List<Card>();

   private void Start()
   {
      for (var i = 0; i < _startingHandSize; i++)
      {
         DrawNextCard();
      }
   }

   public void DrawNextCard()
   {
      if (_cardSlots == null) return;
      if (-_cardsInHand.Count >= _cardSlots.Length) return;
      
      var cardData = _deck.DrawCard();
      if (cardData == null) return; // Empty deck
      
      var nextSlotIndex = _cardsInHand.Count;
      
      var newCard = Instantiate(_cardPrefab, _cardSlots[nextSlotIndex].position, Quaternion.identity);
      newCard.LoadCardData(cardData);
      _cardsInHand.Add(newCard);
      _cardsInHand[nextSlotIndex].transform.SetParent(_cardSlots[nextSlotIndex]);
   }
}
