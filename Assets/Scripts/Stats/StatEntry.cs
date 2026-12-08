using System;
using UnityEngine;

[Serializable]
public struct StatEntry
{
    public StatId StatId;
    public ModifierType ModifierType;
    public float Value;
}
