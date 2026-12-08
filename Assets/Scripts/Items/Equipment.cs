using System;
using System.Collections.Generic;
using UnityEngine;

public class Equipment : SimpleItem, IEquipment, ISource
{
    private EquipmentSO _equipmentData;

    private bool _isEquipped;
    public bool IsEquipped => _isEquipped;
    public EquipmentSlot Slot => _equipmentData.Slot;
    public EquipmentSO Data => _equipmentData;
    public override ItemType Type => ItemType.Equipment;

    public SourceCategory Category => SourceCategory.Equipment;
    public string Name { get; }

    public Equipment(EquipmentSO equipmentSO) : base(equipmentSO)
    {
        _equipmentData = equipmentSO;
        _isEquipped = false;
    }

    public void Equip(ICombatSource owner)
    {
        _isEquipped = true;

        var ownerStats = owner.Stats;
        if (ownerStats != null)
        {
            foreach (var stat in _equipmentData.Stats)
            {
                ownerStats.GetStat(stat.StatId.StatType, stat.StatId.DamageType).AddModifier(this, Guid.NewGuid(), ModifierType.Flat, stat.Value);
            }
        }
        var ownerComponents = owner.DamageComponents;
        if (ownerComponents != null)
        {
            foreach (var component in _equipmentData.DamageComponents)
            {
                ownerComponents.AddComponent(this, component);
            }
        }
        var ownerModifiers = owner.DamageModifiers;
        if (ownerModifiers != null)
        {
            foreach (var modifier in _equipmentData.DamageModifier)
            {
                ownerModifiers.AddModifier(this, modifier);
            }
        }
    }

    public void Unequip(ICombatSource owner)
    {
        _isEquipped = false;

        var ownerStat = owner.Stats;
        if (ownerStat == null) return;

        foreach (var stat in _equipmentData.Stats)
        {
            ownerStat.GetStat(stat.StatId.StatType, stat.StatId.DamageType).RemoveAllFromSource(this);
        }
        owner.DamageComponents.RemoveBySource(this);
        owner.DamageModifiers.RemoveBySource(this);
    }
}