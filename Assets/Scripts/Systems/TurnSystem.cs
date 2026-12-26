using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class TurnSystem : Singleton<TurnSystem>
{
    [SerializeField] private float _turnWaitTime = 3f;

    [Header("Player Config")] 
    [SerializeField] private int _playerActionsPerTurn = 1;
    [SerializeField] private int _drawActionCost = 1;
    [SerializeField] private int _reshuffleCost = 3;
    [SerializeField] private TextMeshProUGUI _playerActionsText;

    private int _availableActions;

    public bool ActionAvailable => _availableActions > 0;
    
    private void Start()
    {
        _availableActions = _playerActionsPerTurn;
        UpdateActionUI();
    }

    private void OnEnable()
    {
        PlayerEvents.OnCardPlayed += CardPlayed;
        PlayerEvents.OnCardDrawRequested += CardRequested;
        PlayerEvents.OnReshuffleRequested += ReshuffleRequested;
    }

    private void ReshuffleRequested()
    {
       ConsumeActions(_reshuffleCost);
    }

    private void CardPlayed(CardData card)
    {
        ConsumeActions(card.ActionCost);
    }

    private void CardRequested()
    {
        ConsumeActions(_drawActionCost);
    }
    
    private void OnDisable()
    {
        PlayerEvents.OnCardPlayed -= CardPlayed;
        PlayerEvents.OnCardDrawRequested -= CardRequested;  
        PlayerEvents.OnReshuffleRequested -= ReshuffleRequested;
    }

    private IEnumerator EnemyTurn()
    {
        yield return new WaitForSeconds(_turnWaitTime);
        TurnEvents.EnemyTurnStart();
        
        yield return new WaitForSeconds(_turnWaitTime);
        _availableActions = _playerActionsPerTurn;
        UpdateActionUI();
        TurnEvents.PlayerTurnStart();
    }

    private void ConsumeActions(int amount)
    {
        _availableActions = Mathf.Clamp(_availableActions - amount, 0, _playerActionsPerTurn);
        UpdateActionUI();
        
        if (_availableActions <= 0)
        {
            TurnEvents.PlayerTurnEnd();
            StartCoroutine(EnemyTurn());
        }
    }

    private void UpdateActionUI()
    {
        _playerActionsText.text = $"Available Actions: {_availableActions}";
    }
}
