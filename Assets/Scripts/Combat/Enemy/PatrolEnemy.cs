using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public enum EnemyState
{
    Patrol,
    Wait,
    Chase,
    Attack
}

public class PatrolEnemy : BaseEnemy
{
    private Transform _target;
    [SerializeField] private float _patrolRadius = 10f;
    [SerializeField] private float _threshold = 1f;
    [SerializeField] private float _waitingTime = 1f;

    private Vector3 _nextPatrolPoint;
    private DetectionTrigger _trigger;
    private EnemyState _currentState;

    private Coroutine waitCoroutine;

    protected override void Awake()
    {
        base.Awake();
        _nextPatrolPoint = transform.position;
        _trigger = GetComponent<DetectionTrigger>();

        _trigger.OnPlayerIn += Chase;
    }
    private void OnDisable()
    {
        combatSource.OnDied -= Die;
        if (waitCoroutine != null)
        {
            StopCoroutine(waitCoroutine);
            waitCoroutine = null;
        }
    }
    public override void Revive(Spawner spawner)
    {
        base.Revive(spawner);

        _target = null;
        _currentState = EnemyState.Patrol;
        combatSource.OnDied += Die;

        _trigger.Collider.radius = combatSource.Stats.GetStatValue(StatType.DetectionRange);
    }

    private void FixedUpdate()
    {
        switch (_currentState)
        {
            case EnemyState.Patrol:
                if (Vector3.Distance(transform.position, _nextPatrolPoint) <= _agent.stoppingDistance + _threshold || _agent.pathStatus == NavMeshPathStatus.PathInvalid)
                {
                    waitCoroutine ??= StartCoroutine(Wait());
                }
                _agent.SetDestination(_nextPatrolPoint);
                break;
            case EnemyState.Chase:
                if (Vector3.Distance(transform.position, _target.position) <= combatSource.Stats.GetStatValue(StatType.AttackRange))
                {
                    _agent.ResetPath();
                    Attack();
                }
                else 
                {
                    _agent.SetDestination(_target != null ? _target.position : _nextPatrolPoint); 
                }
                break;
        }
        if (_target != null && Vector3.Distance(transform.position, _target.position) > combatSource.Stats.GetStatValue(StatType.DetectionRange) + _threshold)
        {
            Patrol();
        }
    }
    private IEnumerator Wait()
    {
        yield return new WaitForSeconds(_waitingTime);
        SetNewPatrolPoint();
        waitCoroutine = null;
    }
    private void SetNewPatrolPoint()
    {
        Vector2 offset = Random.insideUnitCircle * _patrolRadius;
        _nextPatrolPoint = (_spawner != null ? _spawner.transform.position : transform.position) +
                                new Vector3(offset.x, _spawner != null ? _spawner.transform.position.y : transform.position.y, offset.y);
    }
    private void Chase(Transform target)
    {
        if (waitCoroutine != null)
        {
            StopCoroutine(waitCoroutine);
            waitCoroutine = null;
        }
        _target = target;
        _currentState = EnemyState.Chase;
    }
    private void Patrol()
    {
        _target = null;
        _currentState = EnemyState.Patrol;
    }
    private void Attack()
    {
        if (!_canAttack) return;

        _canAttack = false;
        var targetCombatSource = _target.GetComponent<ICombatSource>();
        var context = new DamageContext(combatSource, targetCombatSource);
        foreach (var component in combatSource.DamageComponents.GetAll())
        {
            context.AddComponent(component);
        }
        foreach (var modifier in combatSource.DamageModifiers.GetAll())
        {
            context.AddModifier(modifier);
        }
        targetCombatSource?.TakeDamage(context);

        StartCoroutine(AttckReload());
    }
    private IEnumerator AttckReload()
    {
        yield return new WaitForSeconds(combatSource.Stats.GetStatValue(StatType.AttackSpeed));
        _canAttack = true;
    }
    private void Die(DamageContext context)
    {
        _agent.ResetPath();

        SoundManager.Instance.PlaySound(_deathSoundName);

        StopAllCoroutines();

        //var killerSkills = context.Source.GetComponent<IHaveSkills>();

        _spawner.OnEnemyDied(this);
    }

    private void OnDestroy()
    {
        _trigger.OnPlayerIn -= Chase;
    }

    private void OnDrawGizmos()
    {
        if (_spawner == null) return;

        Gizmos.color = Color.orange;
        Gizmos.DrawWireSphere(transform.position, combatSource.Stats.GetStatValue(StatType.DetectionRange));

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(_spawner.transform.position, _patrolRadius);
    }
}
