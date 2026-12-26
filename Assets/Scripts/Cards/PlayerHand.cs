using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHand : MonoBehaviour
{
   [SerializeField] private Deck _deck = null;
   [SerializeField] private DiscardPile _discardPile = null;
   
   [Space(10)]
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

   private void OnEnable()
   {
      TurnEvents.OnPlayerTurnStart += EnableHand;
      TurnEvents.OnPlayerTurnEnd += DisableHand;

      PlayerEvents.OnCardDrawRequested += DrawNextCard;
   }



   private void EnableHand()
   {
      foreach (var card in _cardsInHand)
      {
         card.SetInteractable(true);
      }
   }

   private void DisableHand()
   {
      foreach (var card in _cardsInHand)
      {
         card.SetInteractable(false);
      }
   }

   private void OnDisable()
   {
      TurnEvents.OnPlayerTurnStart -= EnableHand;
      TurnEvents.OnPlayerTurnEnd -= DisableHand;
      
      PlayerEvents.OnCardDrawRequested -= DrawNextCard;
   }

   public void PlayCard(Card card)
   {
      _cardsInHand.Remove(card);
      _discardPile.DiscardCard(card.CardData);
      Destroy(card.gameObject);

      RepositionCards();
      PlayerEvents.CardPlayed(card.CardData);
   }
   
   public void DrawNextCard()
   {
      if (_cardSlots == null) return;
      if (_cardsInHand.Count >= _cardSlots.Length) return;
      
      var cardData = _deck.DrawCard();
      if (cardData == null) return; // Empty deck
      
      var nextSlotIndex = _cardsInHand.Count;
      
      var newCard = Instantiate(_cardPrefab, _cardSlots[nextSlotIndex].position, Quaternion.identity);
      newCard.LoadCardData(cardData);
      _cardsInHand.Add(newCard);
      _cardsInHand[nextSlotIndex].transform.SetParent(_cardSlots[nextSlotIndex]);
      
      // Fixed racing issue when last drawn card was Interactable
      if(!TurnSystem.Instance.ActionAvailable)
         newCard.SetInteractable(false);
   }

   private void RepositionCards()
   {
      for (int i = 0; i < _cardsInHand.Count; i++)
      {
         _cardsInHand[i].transform.SetParent(_cardSlots[i]);
         _cardsInHand[i].transform.position = _cardSlots[i].position;
      }
   }
}
