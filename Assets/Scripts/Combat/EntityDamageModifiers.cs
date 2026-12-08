using System.Collections.Generic;
using UnityEngine;

public class EntityDamageModifiers : IHaveDamageModifiers
{
    private readonly List<DamageModifier> modifiers = new();

    public void AddModifier(ISource source, DamageModifier modifier)
    {
        modifiers.Add(modifier);
    }
    public List<DamageModifier> GetAll()
    {
        return modifiers;
    }
    public List<DamageModifier> GetBySource(ISource source)
    {
        List<DamageModifier> result = new List<DamageModifier>();
        foreach (var modifier in modifiers)
        {
            if (modifier.Source == source)
                result.Add(modifier);
        }
        return result;
    }
    public List<DamageModifier> GetByRequiredTags(DamageTags tags)
    {
        List<DamageModifier> result = new();
        foreach (var modifier in modifiers)
        {
            if ((modifier.Condition.RequiredTags & tags) == tags)
                result.Add(modifier);
        }
        return result;
    }
    public List<DamageModifier> GetByExcludedTags(DamageTags tags)
    {
        List<DamageModifier> result = new();
        foreach (var modifier in modifiers)
        {
            if ((modifier.Condition.ExcludedTags & tags) == tags)
                result.Add(modifier);
        }
        return result;
    }
    public void RemoveBySource(ISource source)
    {
        modifiers.RemoveAll(x => x.Source == source);
    }
}
