using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private int _totalHealth = 100;
    
    private int _currentHealth;

    private void Start()
    {
        _currentHealth = _totalHealth;
    }

    public void HealDamage(int amount)
    {
        if (amount <= 0) return;

        _currentHealth = Mathf.Clamp(_currentHealth + amount, 0, _totalHealth);
        Debug.Log(_currentHealth);
    }
}
