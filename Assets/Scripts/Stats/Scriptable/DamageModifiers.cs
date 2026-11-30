using System;
using UnityEngine;

public class DamageModifier : ScriptableObject
{
    public DamageType Type { get; }
    public ModifierType ModifierType { get; }
    public float Amount { get; }
    public DamageModifier(DamageType type, ModifierType modifierType, float amount)
    {
        Type = type;
        ModifierType = modifierType;
        Amount = amount;
    }
}