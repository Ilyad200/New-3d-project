using System.Collections.Generic;

public interface IHaveDamageModifiers
{
    void AddModifier(ISource source, DamageModifier modifier);
    List<DamageModifier> GetAll();
    List<DamageModifier> GetBySource(ISource source);
    List<DamageModifier> GetByRequiredTags(DamageTags tags);
    List<DamageModifier> GetByExcludedTags(DamageTags tags);
    void RemoveBySource(ISource source);
}
