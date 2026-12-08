using System;
using UnityEngine;

public enum Faction { Player, Enemy, Neutral, Ally, Environment }

public interface ICombatSource : IDamageable, IHealable
{
    Faction Faction { get; }
    IHealthProvider HealthProvider { get; }
    IHaveStats Stats { get; }
    IHaveDamageComponents DamageComponents { get; }
    IHaveDamageModifiers DamageModifiers { get; }

    event Action<DamageEventArgs> OnDamaged;
    event Action<HealEventArgs> OnHealed;
    event Action<DamageContext> OnDied;
    event Action<float, float> OnRevived;

    void Revive(float amount);
}