using System.Collections.Generic;

public class EntityDamageComponents : IHaveDamageComponents
{
    private readonly List<DamageComponent> components = new();

    public void AddComponent(ISource source, DamageComponent component)
    {
        components.Add(new DamageComponent(source, component.Amount, component.Type, component.DamageTags));
    }
    public List<DamageComponent> GetAll()
    {
        return components;
    }
    public List<DamageComponent> GetBySource(ISource source)
    {
        List<DamageComponent> result = new List<DamageComponent>();
        foreach (var component in components)
        {
            if (component.Source == source)
                result.Add(component);
        }
        return result;
    }
    public List<DamageComponent> GetByTags(DamageTags tags)
    {
        List<DamageComponent> result = new();
        foreach (var component in components)
        {
            if ((component.DamageTags & tags) == tags)
                result.Add(component);
        }
        return result;
    }
    public void RemoveBySource(ISource source)
    {
        components.RemoveAll(x => x.Source == source);
    }
}
