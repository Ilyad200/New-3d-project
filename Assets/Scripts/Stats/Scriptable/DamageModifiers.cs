using System;

[Serializable]
public struct DamageCondition
{
    public DamageType Type;           // None = любой тип
    public DamageTags RequiredTags;   // должны быть все
    public DamageTags ExcludedTags;   // не должно быть ни одного

    public bool Matches(DamageType type, DamageTags tags) =>
        (Type == DamageType.None || Type == type)
        && (tags & RequiredTags) == RequiredTags
        && (tags & ExcludedTags) == 0;
}

[Serializable]
public struct DamageModifier
{
    public object Source;
    public DamageCondition Condition;
    public ModifierType ModifierType;
    public float Value;               // 0.2 = +20% для Percentage
}