using UnityEngine;

public class Sword_AttackState : SwordState
{
    public Sword_AttackState(Sword sword, stateMachine stateMachine, string animBoolName) : base(sword, stateMachine, animBoolName)
    {
    }

    private float lastAttackTime;

    private bool comboAttackQueued;
    private bool flipped;

    public int comboIndex = 1;
    private int comboLimit = 3;

    private Vector2 dir;

    public override void Enter()
    {
        base.Enter();

        comboAttackQueued = false;
        flipped = false;

        comboIndex = sword.player.basicAttackState.ResetComboIndexIfNeeded(comboIndex, comboLimit, lastAttackTime);

        SyncAttackSpeed();

        if (sword.swordFlying.swordFlyingManager.GetSwordToMouseDir().x < 0)
            HandleFlip();

        anim.SetInteger("attackIndex", comboIndex);
    }

    public override void Update()
    {
        base.Update();

        if (sword.player.input.Player.Attack.WasPressedThisFrame())
            comboAttackQueued = sword.player.basicAttackState.QueueNextAttack(comboIndex, comboLimit);

        if (triggerCalled)
            HandleStateExit();
    }

    public override void Exit()
    {
        base.Exit();

        if (flipped) HandleFlip();

        comboIndex++;

        lastAttackTime = Time.time;
    }

    private void HandleStateExit()
    {
        if (comboAttackQueued)
        {
            anim.SetBool(animBoolName, false);

            sword.EnterAttackStateWithDelay();
        }
        else
            stateMachine.ChangeState(sword.stayIdleState);
    }

    private void HandleFlip()
    {
        FlipAnimation();
        FlipTargetCheck();
        flipped = !flipped;
    }

    private void FlipAnimation()
    {
        sword.anim.transform.Rotate(0, 180, 0);
    }

    private void FlipTargetCheck()
    {
        for (int i = 0; i < sword.swordFlying.attackChecks.Length; i++)
        {
            Vector3 position = sword.attackCheck[i].transform.localPosition;

            sword.attackCheck[i].transform.localPosition = new Vector3(position.x * -1, position.y, position.z);
        }
    }
}
