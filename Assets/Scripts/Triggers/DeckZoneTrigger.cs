using System;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class DeckZoneTrigger : MonoBehaviour
{
   private void OnTriggerEnter2D(Collider2D collider)
   {
      if (collider.TryGetComponent(out Card card))
      {
         DeckEvents.AddCardToDeck(card.CardData);
      }
   }
}