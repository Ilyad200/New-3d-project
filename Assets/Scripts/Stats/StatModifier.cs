using System;

public class StatModifier
{
    public ISource Source { get; }

    public Guid Id { get; }
    public ModifierType Type { get; }
    public float Value { get; }


    public StatModifier(ISource source, Guid id, ModifierType type, float value)
    {
        Id = id;
        Type = type;
        Value = value;
        Source = source;
    }
}
