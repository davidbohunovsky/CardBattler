using UnityEngine;

[CreateAssetMenu(fileName = "CardData", menuName = "Scriptable Objects/CardData")]
public class CardData : ScriptableObject
{
    [SerializeField] private string _name;
    [SerializeField] private string _description;
    [SerializeField] private int _actionCost;
    [SerializeField] private Sprite _illustraction;
    [SerializeField] private int _attackPower;
    [SerializeField] private int _healPower;

    [Header("Visual")] 
    [SerializeField] private string _animationString = "Attack";
    
    public string Name => _name;
    public string Description => _description;
    public int ActionCost => _actionCost;
    public Sprite Illustration => _illustraction;
    public int AttackPower => _attackPower;
    public int HealPower => _healPower;
    public string AnimationString => _animationString;
}
