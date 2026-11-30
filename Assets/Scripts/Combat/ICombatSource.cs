using System;
using UnityEngine;

public enum Faction { Player, Enemy, Neutral, Ally, Environment }

public interface ICombatSource : IDamageable, IHealable
{
    Faction Faction { get; }
    IHealthProvider HealthProvider { get; }
    IHaveStats Stats { get; }
    void Revive(float amount);

    event Action<DamageEventArgs> OnDamaged;
    event Action<HealEventArgs> OnHealed;
    event Action<DamageContext> OnDied;
    event Action<float, float> OnRevived;
}