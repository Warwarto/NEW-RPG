using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SocialPlatforms;

public class Player : Entity
{
    public static Player instance;
    public static event Action OnPlayerDeath;

    [Header("Camera details")]
    [SerializeField] private CameraOptimization cameraOptimization;

    public UI ui { get; private set; }
    public PlayerInputSet input { get; private set; }
    public Inventory_Player inventory { get; private set; }
    public Player_SkillManager skillManager { get; private set; }

    public Player_Health health { get; protected set; }
    public Player_VFX vfx { get; protected set; }
    public Entity_statusHandler statusHandler { get; protected set; }
    public Player_Combat combat { get; protected set; }
    public Player_Stats stats { get; protected set; }

    #region State Variables
    public Player_IdleState idleState { get; private set; }
    public Player_WalkState walkState { get; private set; }
    public Player_AiredState airedState { get; private set; }
    public Player_JumpState jumpState { get; private set; }
    public Player_FallState fallState { get; private set; }
    public Player_WallSlideState wallSlideState { get; private set; }
    public Player_WallJumpState wallJumpState { get; private set; }
    public Player_DashState dashState { get; private set; }
    public Player_BasicAttackState basicAttackState { get; private set; }
    public Player_JumpAttackState jumpAttackState { get; private set; }
    public Player_WeaknessState weaknessState { get; private set; }
    public Player_DeadState deadState { get; private set; }
    public Player_CounterAttackState counterAttackState { get; private set; }
    public Player_SwordThrowState swordThrowState { get; private set; }
    #endregion

    [Header("Attack details")]
    public Vector2[] attackVelocity;
    public Vector2 jumpAttackVelocity;
    public float attackVelocityDuration;
    public float attackResetTime;
    private Coroutine queuedAttackCo;

    [Space]
    [Header("Movement details")]
    public float moveSpeed;
    public float moveAudioInterval;
    [Header("Dash details")]
    public float dashDuration;
    public float dashSpeed;

    [Space]
    [Header("Air details")]
    [Range(0, 1)]
    public float inAirMoveMultiplier;
    public float jumpInputDelay;
    [Header("Jump details")]
    public float jumpForce;
    public float jumpResForce;
    [Header("Fall details")]
    public float maxFallSpeed;
    [Header("Wall clamp details")]
    [Range(0, 1)]
    public float wallSlideMultiplier;
    public Vector2 wallJumpForce;
    public float wallJumpTimer;

    public bool canJump { get; private set; }
    public bool canDashInAir { get; private set; }
    public Vector2 moveInput { get; private set; }
    public Vector2 mousePosition { get; private set; }

    private Vector3 safePosition;
    private Coroutine stopPlayerInputCo;
    private Coroutine resetJumpDelayCo;

    protected override void Awake()
    {
        base.Awake();
        instance = this;

        ui = FindAnyObjectByType<UI>();
        inventory = GetComponent<Inventory_Player>();
        skillManager = GetComponent<Player_SkillManager>();

        health = GetComponent<Player_Health>();
        vfx = GetComponent<Player_VFX>();
        statusHandler = GetComponent<Entity_statusHandler>();
        combat = GetComponent<Player_Combat>();
        stats = GetComponent<Player_Stats>();

        input = new PlayerInputSet();
        idleState = new Player_IdleState(this, stateMachine, "idle");
        walkState = new Player_WalkState(this, stateMachine, "move");
        airedState = new Player_AiredState(this, stateMachine, "jumpFall");
        jumpState = new Player_JumpState(this, stateMachine, "jumpFall");
        fallState = new Player_FallState(this, stateMachine, "jumpFall");
        wallSlideState = new Player_WallSlideState(this, stateMachine, "wallSlide");
        wallJumpState = new Player_WallJumpState(this, stateMachine, "jumpFall");
        dashState = new Player_DashState(this, stateMachine, "dash");
        basicAttackState = new Player_BasicAttackState(this, stateMachine, "basicAttack");
        jumpAttackState = new Player_JumpAttackState(this, stateMachine, "jumpAttack");
        weaknessState = new Player_WeaknessState(this, stateMachine, "weak");
        deadState = new Player_DeadState(this, stateMachine, "dead");
        counterAttackState = new Player_CounterAttackState(this, stateMachine, "counterAttack");
        swordThrowState = new Player_SwordThrowState(this, stateMachine, "swordThrow");

        canDashInAir = true;

        OnFlipped += cameraOptimization.CallTurn;
    }

    protected override void Start()
    {
        base.Start();
        stateMachine.Initialize(idleState);
    }

    public override void Update()
    {
        base.Update();
        stateMachine.updateActiveState();

        if (groundDetected) safePosition = transform.position;

        if (rb.linearVelocity.y < CameraManager.instance.fallSpeedYDampingChangeThreshold && !CameraManager.instance.isLerpingYDamping && !CameraManager.instance.lerpedFromPlayerFalling)
            CameraManager.instance.LerpYDamping(true);
        if (rb.linearVelocity.y >= 0f && !CameraManager.instance.isLerpingYDamping && CameraManager.instance.lerpedFromPlayerFalling)
        {
            CameraManager.instance.lerpedFromPlayerFalling = false;
            CameraManager.instance.LerpYDamping(false);
        }
    }

    public void ResetPosition()
    {
        TeleportPlayer(safePosition);
    }

    public void TeleportPlayer(Vector3 position)
    {
        transform.position = position;
        Setvelocity(0, rb.linearVelocity.y);
    }

    public void SetCanDashInAir(bool dash) => canDashInAir = dash;
    protected override IEnumerator SlowDownEntityCo(float duration, float slowMultiplier)
    {
        float originalMoveSpeed = moveSpeed;
        float originalJumpForce = jumpForce;
        Vector2 originalWallJumpForce = wallJumpForce;
        float originalDashSpeed = dashSpeed;
        Vector2[] originalAttackVelocity = attackVelocity;
        Vector2 originalJumpAttackVelocity = jumpAttackVelocity;
        float originalAnimSpeed = anim.speed;

        float speedMultiplier = 1 - slowMultiplier;

        moveSpeed *= speedMultiplier;
        jumpForce *= speedMultiplier;
        wallJumpForce *= speedMultiplier;
        dashSpeed *= speedMultiplier;
        for (int i = 0; i < attackVelocity.Length; i++)
            attackVelocity[i] *= speedMultiplier;
        jumpAttackVelocity *= speedMultiplier;
        anim.speed *= speedMultiplier;

        yield return new WaitForSeconds(duration);

        moveSpeed = originalMoveSpeed;
        jumpForce = originalJumpForce;
        wallJumpForce = originalWallJumpForce;
        dashSpeed = originalDashSpeed;
        attackVelocity = originalAttackVelocity;
        jumpAttackVelocity = originalJumpAttackVelocity;
        anim.speed = originalAnimSpeed;
    }

    public override void EntityDeath()
    {
        base.EntityDeath();
        OnPlayerDeath?.Invoke();
        stateMachine.ChangeState(deadState);
    }

    public void ResetJumpDelay()
    {
        if (resetJumpDelayCo != null)
            StopCoroutine(resetJumpDelayCo);
        resetJumpDelayCo = StartCoroutine(ResetJumpDelayCo());
    }
    private IEnumerator ResetJumpDelayCo()
    {
        canJump = true;
        yield return new WaitForSeconds(jumpInputDelay);
        canJump = false;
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
        stateMachine.ChangeState(basicAttackState);
    }

    public void StopPlayerInput(float duration)
    {
        if (stopPlayerInputCo != null) 
            StopCoroutine(stopPlayerInputCo);
        stopPlayerInputCo = StartCoroutine(StopPlayerInputCo(duration));
    }
    private IEnumerator StopPlayerInputCo(float duration)
    {
        input.Player.Disable();
        yield return new WaitForSeconds(duration);
        input.Player.Enable();
    }

    private void OnEnable()
    {
        input.Enable();

        input.Player.Mouse.performed += ctx => mousePosition = ctx.ReadValue<Vector2>();

        input.Player.Movement.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        input.Player.Movement.canceled += ctx => moveInput = Vector2.zero;

        input.Player.QuickItemSlot_1.performed += ctx => inventory.TryUseQuickItemInSlot(1);
        input.Player.QuickItemSlot_2.performed += ctx => inventory.TryUseQuickItemInSlot(2);
        
        input.Player.Skill_1.performed += ctx => skillManager.shard.TryUseSkill();
        input.Player.Skill_1.performed += ctx => skillManager.timeEcho.TryUseSkill();

        input.Player.Skill_3.performed += ctx => skillManager.swordFlying.TryUseSkill();

        ui.SetupControlsUI(input);
    }

    public void OnSpell()
    {
        skillManager.shard.TryUseSkill();
        skillManager.timeEcho.TryUseSkill();
    }

    private void OnDisable() => input.Disable();

    public override void SaveData(ref GameData data)
    {

    }

    public override void LoadData(GameData data)
    {

    }
}
