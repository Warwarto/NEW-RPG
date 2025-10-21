using Opsive.BehaviorDesigner.Runtime;
using System.Collections;
using UnityEngine;

public class Enemy : Entity
{
    protected BehaviorTree tree;

    public Enemy_Health health { get; protected set; }
    public Enemy_VFX vfx { get; protected set; }
    public Entity_statusHandler statusHandler { get; protected set; }
    public Entity_Combat combat { get; protected set; }
    public Entity_Stats stats { get; protected set; }
        
    [Header("Quest Info")]
    public string questTargetID;

    public Enemy_IdleState idleState;
    public Enemy_BattleState battleState;
    public Enemy_DeadState deadState;

    [Header("Sight Details")]
    public float sightAngleMin = 90;
    public float sightAngleMax = 180;
    public float sightRange = 20f;  
    public LayerMask whatIsPlayer;

    [Header("Battle Details")]
    public float battleMoveSpeed = 3;
    public float attackDistance = 2;
    public float targetLostDistance = 30;
    public float retreatDistance = 1;
    public Vector2 retreatVelocity;

    [Header("Stunned State Details")]
    public float stunnedDurantion = 1;
    public Vector2 stunnedVelocity = new Vector2(7, 7);
    public bool canBeStunned;

    [Header("Movement Details")]
    public float idleTime = 2;
    public float moveSpeed = 1.4f;

    public Transform target { get; set; }

    public bool stunned { get; set; }

    protected override void Awake()
    {
        base.Awake();
        tree = GetComponentInChildren<BehaviorTree>();
        health = GetComponent<Enemy_Health>();
        vfx = GetComponent<Enemy_VFX>();
        statusHandler = GetComponent<Entity_statusHandler>();
        combat = GetComponent<Entity_Combat>();
        stats = GetComponent<Entity_Stats>();

        tree.SetVariableValue("attackDistance",attackDistance);
        tree.SetVariableValue("retreatDistance",retreatDistance);
        tree.SetVariableValue("animator", anim);

        stunned = false;
        target = null;
    }

    protected override void Start()
    {
        base.Start();

        stateMachine.Initialize(idleState);
    }

    protected override IEnumerator SlowDownEntityCo(float duration, float slowMultiplier)
    {
        float originalMoveSpeed = moveSpeed;
        float originalBattleSpeed = battleMoveSpeed;
        float originalAnimSpeed = anim.speed;

        float speedMultiplier = 1 - slowMultiplier;

        moveSpeed = moveSpeed * speedMultiplier;
        battleMoveSpeed = battleMoveSpeed * speedMultiplier;
        anim.speed = anim.speed * speedMultiplier;

        yield return new WaitForSeconds(duration);

        moveSpeed = originalMoveSpeed;
        battleMoveSpeed = originalBattleSpeed;
        anim.speed = originalAnimSpeed;
    }

    public void EnableCounterWindow(bool enable) => canBeStunned = enable;

    public override void EntityDeath()
    {
        base.EntityDeath();

        stateMachine.ChangeState(deadState);
    }

    private void HandlePlayerDeath()
    {
        stateMachine.ChangeState(idleState);
        target = null;
    }

    public override void UpdateAnimationParameters()
    {
        base.UpdateAnimationParameters();

        if (moveSpeed != 0)
        {
            float battleAnimSpeedMultiplier = battleMoveSpeed / moveSpeed;
            anim.SetFloat("battleAnimSpeedMultiplier", battleAnimSpeedMultiplier);
        }
        anim.SetFloat("xVelocity", rb.linearVelocity.x);
    }

    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, new Vector3(transform.position.x + (facingDir * sightRange), transform.position.y));
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(transform.position, new Vector3(transform.position.x + (facingDir * attackDistance), transform.position.y));
        Gizmos.color = Color.green;
        Gizmos.DrawLine(transform.position, new Vector3(transform.position.x + (facingDir * retreatDistance), transform.position.y));
    }

    private void OnEnable()
    {
        Player.OnPlayerDeath += HandlePlayerDeath;
    }

    private void OnDisable()
    {
        Player.OnPlayerDeath -= HandlePlayerDeath;
    }
}
