using System.Collections.Generic;
using UnityEngine;

public class DamageContext
{
    public ICombatSource Attacker { get; private set; }
    public ICombatSource Target { get; private set; }

    private List<DamageComponent> _components = new List<DamageComponent>();
    public IReadOnlyList<DamageComponent> Components => _components;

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
    public void AddComponent(GameObject source, float amount, DamageType type, bool isCrit = false, DamageModifier modifiers = null, DamageTags[] damageTags = null)
    {
        _components.Add(new DamageComponent(source, amount, type, isCrit, modifiers, damageTags));
    }
}
