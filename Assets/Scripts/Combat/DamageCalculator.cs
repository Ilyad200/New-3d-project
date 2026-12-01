using UnityEngine;

public static class DamageCalculator
{
    public static float Calculate(DamageContext context)
    {
        float total = 0f;
        foreach (var component in context.Components)
        {
            total += ApplyModifiers(component, context);
            // позже сопротивления и пробивание: здесь, отдельно для каждой части
        }
        return total;
    }

    private static float ApplyModifiers(DamageComponent component, DamageContext context)
    {
        float flat = 0f;
        float multiplier = 1f;

        foreach (var modifier in context.Modifiers)
        {
            if (!modifier.Condition.Matches(component.Type, component.DamageTags)) continue;

            if (modifier.ModifierType == ModifierType.Flat) flat += modifier.Value;
            else multiplier *= 1f + modifier.Value;
        }

        return Mathf.Max(0f, (component.Amount + flat) * multiplier);
    }
}