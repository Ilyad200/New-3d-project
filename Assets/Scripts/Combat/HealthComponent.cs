using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class HealthComponent : MonoBehaviour, IHealthProvider
{
    private float _currentHP;
    private float _lastMaxHP;
    private IDamageFilter _filter;
    private Stat _maxHPStat;
    private bool clampDirty;

    public event Action<float, float> OnHealthChanged; //currentHP, maxHP

    public float CurrentHP => _currentHP;
    public float MaxHP => _maxHPStat.Value;
    public bool IsAlive => _currentHP > 0;

    public event Action<HealEventArgs> OnHealed;
    public event Action<float, float> OnMaxHealthChanged;

    private void Awake()
    {
        _filter = GetComponent<IDamageFilter>();
        _maxHPStat = GetComponent<IHaveStats>().GetStat(StatType.Health);
    }
    private void Start()
    {
        _currentHP = MaxHP;
        _lastMaxHP = MaxHP;
    }
    private void OnEnable() => _maxHPStat.Changed += OnMaxChanged;
    private void OnDisable() => _maxHPStat.Changed -= OnMaxChanged;
    public void OnMaxChanged(Stat stat) => clampDirty = true;

    private void LateUpdate()
    {
        if (!clampDirty) return;
        clampDirty = false;

        if (_lastMaxHP < MaxHP)
        {
            _currentHP += MaxHP - _lastMaxHP;
        }

        _lastMaxHP = MaxHP;
        _currentHP = Mathf.Min(_currentHP, MaxHP);
        OnMaxHealthChanged?.Invoke(_currentHP, MaxHP);
    }

    public void Heal(HealContext context)
    {
        if (!IsAlive) return;

        _currentHP = Mathf.Min(_currentHP + context.BaseAmount, MaxHP);
        OnHealed?.Invoke(new HealEventArgs
        {
            CurrentHP = _currentHP,
            MaxHP = MaxHP
        });
    }

    public float Reduce(float value, out bool killed)
    {
        var previous = _currentHP;
        _currentHP = Math.Max(0, _currentHP - value);
        
        killed = _currentHP <= 0;
        return previous - _currentHP;
    }   
    public float Restore(float value)
    {
        var previous = _currentHP;
        _currentHP = Math.Min(_maxHPStat.Value, _currentHP + value);
        return _currentHP - previous;
    }

    public void Revival(float amount)
    {
        _currentHP = amount;
    }
}