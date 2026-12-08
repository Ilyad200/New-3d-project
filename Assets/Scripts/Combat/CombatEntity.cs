using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.tvOS;

namespace Assets.Scripts.Combat
{
    public class CombatEntity : MonoBehaviour, ICombatSource
    {
        [SerializeField]
        private DamageStats baseStats;

        private readonly EntityStats _stats = new();
        private readonly EntityDamageComponents _damageComponents = new();
        private readonly EntityDamageModifiers _damageModifiers = new();

        public IHealthProvider HealthProvider { get; private set; }
        public Faction Faction { get; private set; }
        public IHaveStats Stats => _stats;
        public IHaveDamageComponents DamageComponents => _damageComponents;
        public IHaveDamageModifiers DamageModifiers => _damageModifiers;

        public event Action<DamageEventArgs> OnDamaged;
        public event Action<HealEventArgs> OnHealed;
        public event Action<DamageContext> OnDied;
        public event Action<float, float> OnRevived;

        private void Awake()
        {
            HealthProvider = GetComponent<IHealthProvider>();

            if (baseStats != null)
            {
                foreach (var kvp in baseStats.Stats)
                {
                    var stat = Stats.GetStat(kvp.StatId.StatType, kvp.StatId.DamageType);
                    stat.AddModifier(baseStats, Guid.NewGuid(), ModifierType.Flat, kvp.Value);
                }
            }
        }
        public void TakeDamage(DamageContext context)
        {
            float finalDamage = 0f;
            foreach (var component in context.Components)
            {
                finalDamage += component.Amount;
                Debug.Log($"[CombatEntity TakeDamage] damage: {component.Amount}; type: {component.Type}");
            }
            var previous = HealthProvider.CurrentHP;
            HealthProvider.Reduce(finalDamage, out bool killed);
            DamageEventArgs args = new()
            { 
                PreviousHP = previous,
                CurrentHP = HealthProvider.CurrentHP,
                MaxHP = HealthProvider.MaxHP,
                Context = context
            };
            OnDamaged?.Invoke(args);
            if (killed)
                OnDied?.Invoke(context);
        }

        public void Heal(HealContext context)
        {
            var previous = HealthProvider.CurrentHP;

            HealthProvider.Restore(context.BaseAmount);
            HealEventArgs args = new()
            {
                PreviousHP = previous,
                CurrentHP = HealthProvider.CurrentHP,
                MaxHP = HealthProvider.MaxHP,
                Context = context
            };
            OnHealed?.Invoke(args);
        }

        public void Revive(float amount)
        {
            Debug.Log($"[CombatEntity Revive] start");
            HealthProvider.Revival(amount);
            OnRevived?.Invoke(HealthProvider.CurrentHP, HealthProvider.MaxHP);
        }
    }
}
