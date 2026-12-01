using System.Collections.Generic;
using UnityEngine;

public class DamageContext
{
    private readonly List<DamageComponent> _components = new();
    private readonly List<DamageModifier> _modifiers = new();

    public ICombatSource Attacker { get; private set; }
    public ICombatSource Target { get; private set; }
    public IReadOnlyList<DamageComponent> Components => _components;
    public IReadOnlyList<DamageModifier> Modifiers => _modifiers;

    public DamageContext(ICombatSource attacker, ICombatSource target)
    {
        Attacker = attacker;
        Target = target;
    }

    // Метод для добавления частей урона
    public void AddComponent(DamageComponent component)
    {
        _components.Add(component);
    }
    // Удобный метод для быстрого добавления
    public void AddComponent(GameObject source, float amount, DamageType type, bool isCrit = false, DamageTags damageTags = DamageTags.None)
    {
        _components.Add(new DamageComponent(source, amount, type, damageTags));
    }

    public void AddModifier(DamageModifier modifier)
    {
        _modifiers.Add(modifier);
    }
}
