using System;
using UnityEngine;

public interface IHealthProvider
{
    float MaxHP { get; }
    float CurrentHP { get; }
    bool IsAlive { get; }
    public event Action<HealEventArgs> OnHealed;
    public event Action<float, float> OnMaxHealthChanged;

    float Restore(float value);
    float Reduce(float value, out bool killed);

    public void Revival(float amount);
}
