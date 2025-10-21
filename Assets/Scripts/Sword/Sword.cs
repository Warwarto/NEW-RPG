using System.Collections;
using UnityEngine;

public class Sword : MonoBehaviour
{
    public Animator anim { get; private set; }
    public Rigidbody2D rb { get; private set; }
    public TrailRenderer[] trails { get; private set; }
    public TrailRenderer trail { get; private set; }
    public TrailRenderer trail_Pierce { get; private set; }

    public SkillObject_SwordFlying swordFlying { get; private set; }
    public Player player { get; private set; }

    public stateMachine stateMachine { get; private set; }

    public SwordState swordState;
    public Sword_IdleState idleState;
    public Sword_StayIdleState stayIdleState;
    public Sword_FlyingIdleState flyingIdleState;
    public Sword_AttackState attackState;
    public Sword_SpinState spinState;
    public Sword_PierceState pierceState;
    public Sword_PierceState_1 pierceState_1;
    public Sword_PierceState_2 pierceState_2;
    public Sword_PierceState_3 pierceState_3;


    private Coroutine queuedAttackCo;

    public Transform[] attackCheck;

    protected void Awake()
    {
        anim = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();
        trails = GetComponentsInChildren<TrailRenderer>();
        swordFlying = GetComponent<SkillObject_SwordFlying>();
        player = FindAnyObjectByType<Player>();

        stateMachine = new stateMachine();

        idleState = new Sword_IdleState(this, stateMachine, "idle");
        stayIdleState = new Sword_StayIdleState(this, stateMachine, "idle");
        flyingIdleState = new Sword_FlyingIdleState(this, stateMachine, "flyingIdle");
        attackState = new Sword_AttackState(this, stateMachine, "attack");
        spinState = new Sword_SpinState(this, stateMachine, "spin");
        pierceState = new Sword_PierceState(this, stateMachine, "flyingIdle");
        pierceState_1 = new Sword_PierceState_1(this, stateMachine, "flyingIdle");
        pierceState_2 = new Sword_PierceState_2(this, stateMachine, "flyingIdle");
        pierceState_3 = new Sword_PierceState_3(this, stateMachine, "flyingIdle");

        attackCheck = swordFlying.attackChecks;

        trail = trails[0];
        trail_Pierce = trails[1];
    }

    protected void Start()
    {
        stateMachine.Initialize(stayIdleState);
    }

    private void Update()
    {
        stateMachine.updateActiveState();
    }

    public void CurrentStateAnimationTrigger()
    {
        stateMachine.currentState.AnimationTrigger();
    }

    public void SwordAttackTrigger()
    {
        swordFlying.HandleAttackDamage(attackState.comboIndex);
    }

    public void EnterAttackStateWithDelay()
    {
        if (queuedAttackCo != null)
            StopCoroutine(queuedAttackCo);

        queuedAttackCo = StartCoroutine(EnterAttackStateWithDelayCo());
    }

    private IEnumerator EnterAttackStateWithDelayCo()
    {
        yield return new WaitForEndOfFrame();
        stateMachine.ChangeState(attackState);
    }
}
