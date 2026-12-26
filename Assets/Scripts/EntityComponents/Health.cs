using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    [SerializeField] private int _totalHealth = 100;

    [Header("Graphics")] 
    [SerializeField] private Flash _flashEffect;
    [Space(10)]
    [SerializeField] private Slider _value;
    [SerializeField] private TextMeshProUGUI _textValue;
    
    private int _currentHealth;
    public bool IsAlive => _currentHealth > 0;
    
    private void Start()
    {
        _currentHealth = _totalHealth;
        UpdateUI();
    }

    public void HealDamage(int amount)
    {
        if (amount <= 0) return;

        _currentHealth = Mathf.Clamp(_currentHealth + amount, 0, _totalHealth);
        UpdateUI();
    }

    public void TakeDamage(int amount)
    {
        StartCoroutine(_flashEffect.FlashRoutine());
        _currentHealth = Mathf.Clamp(_currentHealth - amount, 0, _totalHealth);
        UpdateUI();
    }

    private void UpdateUI()
    {
        _value.maxValue = _totalHealth;
        _value.value = _currentHealth;
        _textValue.text = $"{_currentHealth}/{_totalHealth}";
        
    }   
    
}
