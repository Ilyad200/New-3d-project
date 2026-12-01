using System;
using UnityEngine;

[Serializable]
public class DamageComponent
{
    public GameObject Source { get; private set; }
    public float Amount { get; private set; }
    public DamageType Type { get; private set; }

    // Тег для специфической фильтрации (например, "DoT", "AoE")
    public DamageTags DamageTags { get; private set; }

    public DamageComponent(GameObject source, float amount, DamageType type, DamageTags damageTags = DamageTags.None)
    {
        Source = source;
        Amount = amount;
        Type = type;
        DamageTags = damageTags;
    }
}
