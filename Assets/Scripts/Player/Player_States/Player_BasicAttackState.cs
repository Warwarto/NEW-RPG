using UnityEngine;

public class Player_BasicAttackState : PlayerState
{
    public Player_BasicAttackState(Player player, stateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
        if (comboLimit != player.attackVelocity.Length)
        {
            Debug.LogWarning("I've adjusted combLimit,accroding to attack velocity array!");
            comboLimit = player.attackVelocity.Length;
        }
    }

    private float attackVelocityTimer;
    private float lastAttackTime;

    private bool comboAttackQueued;

    private int attackDir;
    private int comboIndex = 1;
    private int comboLimit = 3;
    private const int FirstComboIndex = 1;

    public override void Enter()
    {
        base.Enter();

        comboAttackQueued = false;

        comboIndex = ResetComboIndexIfNeeded(comboIndex, comboLimit, lastAttackTime);

        SyncAttackSpeed();

        attackDir = player.moveInput.x != 0 ? (int)player.moveInput.x : player.facingDir;

        anim.SetInteger("basicAttackIndex", comboIndex);

        ApplyAttackVelocity();
    }

    public override void Update()
    {
        base.Update();

        HandleAttackVelocity();

        if (input.Player.Attack.WasPressedThisFrame())
            comboAttackQueued = QueueNextAttack(comboIndex, comboLimit);

        if (triggerCalled)
            HandleStateExit();
    }

    public override void Exit()
    {
        base.Exit();

        comboIndex++;

        lastAttackTime = Time.time;
    }

    private void HandleStateExit()
    {
        if (comboAttackQueued)
        {
            anim.SetBool(animBoolName, false);
            player.EnterAttackStateWithDelay();
        }
        else
            stateMachine.ChangeState(player.idleState);
    }

    public bool QueueNextAttack(int comboIndex, int comboLimit) => comboIndex < comboLimit;

    private void HandleAttackVelocity()
    {
        attackVelocityTimer -= Time.deltaTime;

        if (attackVelocityTimer < 0)
            player.Setvelocity(0, rb.linearVelocity.y);
    }

    private void ApplyAttackVelocity()
    {
        Vector2 attackVelocity = player.attackVelocity[comboIndex - 1];
        attackVelocityTimer = player.attackVelocityDuration;
        player.Setvelocity(attackVelocity.x * attackDir, attackVelocity.y);
    }

    public int ResetComboIndexIfNeeded(int comboIndex, int comboLimit, float lastAttackTime)
    {
        if (comboIndex > comboLimit)
            comboIndex = FirstComboIndex;

        if (Time.time > lastAttackTime + player.attackResetTime)
            comboIndex = FirstComboIndex;

        return comboIndex;
    }
}
