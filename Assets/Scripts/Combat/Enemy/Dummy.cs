using System;
using UnityEngine;

public class Dummy : MonoBehaviour
{
    public GameObject Owner { get; }
    public Faction Faction { get; }
    public int Level { get; }
    public bool IsValid { get; }


    private ICombatSource combatSource;

    private EntityDrops drops;

    private void Awake()
    {
        combatSource = GetComponent<ICombatSource>();

        drops = GetComponent<EntityDrops>();
    }
    private void OnEnable()
    {
        combatSource.OnDied += Die;
    }
    private void OnDisable()
    {
        combatSource.OnDied -= Die;
    }

    private void Die(DamageContext context)
    {
        combatSource.Heal(new HealContext(gameObject, combatSource.HealthProvider.MaxHP));
    }

    public float GetFlatBonus(DamageType type) => 0f;
    public float GetMultiplier(DamageType type) => 1f;
    public float GetArmorPenetration(DamageType type) => 0f;
}
