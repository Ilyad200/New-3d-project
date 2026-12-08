using System.Collections.Generic;

public interface IHaveDamageComponents
{
    void AddComponent(ISource source, DamageComponent component);
    List<DamageComponent> GetAll();
    List<DamageComponent> GetBySource(ISource source);
    List<DamageComponent> GetByTags(DamageTags tags);
    void RemoveBySource(ISource source);
}
