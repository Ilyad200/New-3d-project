using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DamageStats", menuName = "Game/Stats/DamageStats")]
public class DamageStats : ScriptableObject, ISource
{
    public List<StatEntry> Stats;

    public SourceCategory Category => SourceCategory.Stat;
    public string Name { get; private set; }
}
