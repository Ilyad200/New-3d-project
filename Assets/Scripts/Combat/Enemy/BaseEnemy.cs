using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public abstract class BaseEnemy : MonoBehaviour
{
    protected NavMeshAgent _agent;
    [SerializeField] protected string _deathSoundName;
    protected bool _canAttack = true;

    protected ICombatSource combatSource;

    protected Spawner _spawner;

    protected virtual void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        combatSource = GetComponent<ICombatSource>();
    }
    public virtual void Revive(Spawner spawner)
    {
        _spawner = spawner;

        _agent.speed = combatSource.Stats.GetStatValue(StatType.Speed);
        combatSource.Revive(combatSource.Stats.GetStatValue(StatType.Health));

        _canAttack = true;
    }
}
