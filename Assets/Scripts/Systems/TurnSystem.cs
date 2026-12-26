using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class TurnSystem : Singleton<TurnSystem>
{
    private enum TurnState {Player, Enemy}
    
    [SerializeField] private int _turnWaitTime = 3;
    [SerializeField] private float _bossDelayTime = 0.5f;

    [Header("Player Config")] 
    [SerializeField] private int _playerActionsPerTurn = 1;
    [SerializeField] private int _drawActionCost = 1;
    [SerializeField] private int _reshuffleCost = 3;
    [SerializeField] private TextMeshProUGUI _playerActionsText;

    [Header("Turn Visual")] 
    [SerializeField] private TextMeshProUGUI _turnStateText;
    
    private int _availableActions;
    private TurnState _currentTurnState = TurnState.Player;
        
    public bool ActionAvailable => _availableActions > 0;
    
    private void Start()
    {
        StartPlayerTurn();
    }

    private void OnEnable()
    {
        PlayerEvents.OnCardPlayed += CardPlayed;
        PlayerEvents.OnCardDrawRequested += CardRequested;
        PlayerEvents.OnReshuffleRequested += ReshuffleRequested;
        
        EnemyEvents.OnEnemyDeath += ClearTurnDisplay;
        PlayerEvents.OnPlayerDeath += ClearTurnDisplay;
    }
    
    private void OnDisable()
    {
        PlayerEvents.OnCardPlayed -= CardPlayed;
        PlayerEvents.OnCardDrawRequested -= CardRequested;  
        PlayerEvents.OnReshuffleRequested -= ReshuffleRequested;
        
        EnemyEvents.OnEnemyDeath -= ClearTurnDisplay;
        PlayerEvents.OnPlayerDeath -= ClearTurnDisplay;
    }

    private void ClearTurnDisplay()
    {
        _turnStateText.text = "";
    }

    #region Turn System
    
    private void StartPlayerTurn()
    {
        _currentTurnState = TurnState.Player;
        _turnStateText.text = "Player turn";
        _availableActions = _playerActionsPerTurn;
        UpdateActionUI();
        TurnEvents.PlayerTurnStart();
    }

    private void EndPlayerTurn()
    {
        TurnEvents.PlayerTurnEnd();
        StartCoroutine(WaitBetweenTurns());
    }

    private IEnumerator StartEnemyTurn()
    {
        _currentTurnState = TurnState.Enemy;
        _turnStateText.text = "Enemy turn";
        yield return new WaitForSeconds(_bossDelayTime);
        HandleEnemyTurn();
    }

    private IEnumerator EndEnemyTurn()
    {
        TurnEvents.EnemyTurnEnd();
        yield return new WaitForSeconds(_bossDelayTime);
        StartCoroutine(WaitBetweenTurns());
    }

    private IEnumerator WaitBetweenTurns()
    {
        for (int i = _turnWaitTime; i > 0; i--)
        {
            _turnStateText.text = $"{i}...";
            yield return new WaitForSeconds(1);
        }
        //yield return new WaitForSeconds(_turnWaitTime);

        if (GameManager.Instance.IsGameActive)
        {
            if (_currentTurnState != TurnState.Player)
                StartPlayerTurn();
            else
            {
                StartCoroutine(StartEnemyTurn());
            }
        }
    }

    private void HandleEnemyTurn()
    {
        TurnEvents.EnemyTurnStart();
        StartCoroutine(EndEnemyTurn());
        
    }

    #endregion
    
    #region Player Actions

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
    
    private void ConsumeActions(int amount)
    {
        _availableActions = Mathf.Clamp(_availableActions - amount, 0, _playerActionsPerTurn);
        UpdateActionUI();
        
        if (_availableActions <= 0)
        {
            EndPlayerTurn();
        }
    }

    private void UpdateActionUI()
    {
        _playerActionsText.text = $"Available<br>Actions: {_availableActions}";
    }
    
    #endregion
}
