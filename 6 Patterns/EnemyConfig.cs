using UnityEngine;

[CreateAssetMenu(fileName = "EnemyConfig", menuName = "Enemy Config")]

public class EnemyConfig : ScriptableObject
{
    [SerializeField] private GameObject _prefab;
    [SerializeField] private float _attackDamage;
    [SerializeField] private string _type;
    [SerializeField] private int _health;
    [SerializeField] private int _damage;
    
    public GameObject Prefab => _prefab;
    public float AttackDamage => _attackDamage;
    public string Type => _type;
    public int Health => _health;
    public int Damage => _damage;
}