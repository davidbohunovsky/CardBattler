using System;
using System.Collections;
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

   [Header("Visuals")] 
   [SerializeField] private ParticleSystem _cardPlayVFX;
   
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
      
      PlayerEvents.OnCardActionCompleted += CardActionCompleted;
      PlayerEvents.OnCardDrawRequested += DrawNextCard;
   }
   
   private void EnableHand()
   {
      if (!TurnSystem.Instance.ActionAvailable) return;
      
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
      
      PlayerEvents.OnCardActionCompleted -= CardActionCompleted;
      PlayerEvents.OnCardDrawRequested -= DrawNextCard;
   }


   private void CardPlayer(CardData _) => DisableHand();

   private void CardActionCompleted() => EnableHand();


   public void PlayCard(Card card)
   {
      StartCoroutine(PlayCardWithDelay(card));
   }
   
   private IEnumerator PlayCardWithDelay(Card card)
   { 
      DisableHand();
      card.IsPlaying = true;
      
      var ps = Instantiate(_cardPlayVFX, card.transform.position, Quaternion.identity);
      ps.Play();
      Destroy(ps.gameObject, _cardPlayVFX.main.duration + 1f);
      
      _cardsInHand.Remove(card);
      _discardPile.DiscardCard(card.CardData);
      PlayerEvents.CardPlayed(card.CardData);
      
      yield return new WaitForSeconds(0.3f);
      
      Destroy(card.gameObject);
      RepositionCards();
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
