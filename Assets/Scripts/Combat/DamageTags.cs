using System;

[Flags]
public enum DamageTags
{
    None = 0,
    CanCrit = 1 << 0,
    CanBeBlocked = 1 << 1,
    Periodic = 1 << 2,
    AOE = 1 << 3,
    Melee = 1 << 4,
    Ranged = 1 << 5,
    CanTriggerOnHit = 1 << 6,
    CanApplyStatus = 1 << 7,
    LifestealEligible = 1 << 8,
    Resource_Pickaxe = 1 << 9,
    Resource_Axe = 1 << 10,
    Resource_Shovel = 1 << 11,
}