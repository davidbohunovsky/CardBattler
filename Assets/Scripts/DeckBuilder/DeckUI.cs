using System.Collections.Generic;
using UnityEngine;

public class DeckUI : MonoBehaviour
{
   private const float VERTICAL_SPACING = 0.1f;
   
   [SerializeField] private CardTab _cardTabPrefab;

   private List<GameObject> _cardTabGameObjects;
   
   private void Start()
   {
      _cardTabGameObjects = new List<GameObject>();
      BuildUI();
   }

   private void OnEnable()
   {
      DeckEvents.OnDeckUpdated += DeckUpdated;
   }

   private void DeckUpdated() => BuildUI();
   
   private void OnDisable()
   {
      DeckEvents.OnDeckUpdated -= DeckUpdated;
   }

   private void BuildUI()
   {
      foreach (var cardTab in _cardTabGameObjects)
      {
         Destroy(cardTab.gameObject);
      }
      
      _cardTabGameObjects.Clear();
      var deck = DeckManager.Instance.CurrentDeck;
      for (int i = 0; i < deck.Count; i++)
      {
         var cardTab = Instantiate(_cardTabPrefab, transform, true);
         cardTab.LoadCardTabData(deck[i]);
         cardTab.transform.localPosition = new Vector3(0f, -i * VERTICAL_SPACING, 0f);
         _cardTabGameObjects.Add(cardTab.gameObject);
      }
   }
}
