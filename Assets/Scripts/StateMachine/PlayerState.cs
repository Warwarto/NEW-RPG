using UnityEngine;

public abstract class PlayerState : EntityState
{
    protected Player player;
    protected PlayerInputSet input;
    protected Player_SkillManager skillManager;
    protected Camera mainCamera;

    public PlayerState(Player player, stateMachine stateMachine, string animBoolName) : base(stateMachine, animBoolName)
    {
        this.player = player;

        anim = player.anim;
        rb = player.rb;
        input = player.input;
        stats = player.stats;
        skillManager = player.skillManager;
    }

    public override void Enter()
    {
        base.Enter();

        if (mainCamera != Camera.main)
            mainCamera = Camera.main;
    }

    public override void Update()
    {
        base.Update();

        if (player.rb.linearVelocity.y < player.maxFallSpeed)
            player.Setvelocity(player.rb.linearVelocity.x, player.maxFallSpeed);

        Vector2 worldMousePosition = GetWorldMousePosition();

        skillManager.swordFlying.GetMousePosition(worldMousePosition);

        if (input.Player.Dash.WasPressedThisFrame() && CanDash())
        {
            skillManager.dash.SetSkillOnCooldown();

            player.SetCanDashInAir(false);

            stateMachine.ChangeState(player.dashState);
        }
    }

    public override void UpdateAnimationParameters()
    {
        base.UpdateAnimationParameters();

        anim.SetFloat("yVelocity", rb.linearVelocity.y);
    }

    public bool CanDash()
    {
        if (player.canDashInAir == false)
            return false;

        if (skillManager.dash.CanUseSkill() == false)
            return false;

        if (stateMachine.currentState == player.dashState)
            return false;

        return (true);
    }



    protected Vector2 GetWorldMousePosition() => mainCamera.ScreenToWorldPoint(player.mousePosition);
}
