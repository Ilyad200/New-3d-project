using UnityEngine;

public interface ISource
{
    SourceCategory Category { get; }
    string Name { get; }
}
