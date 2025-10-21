using UnityEngine;

public class SkillObject_SwordFlying : SkillObject_Sword
{
    public Skill_SwordFlying swordFlyingManager { get; private set; }
    public Player player { get; private set; }
    private Sword sword;

    [Header("attackChecks")]

    public Transform[] attackChecks;
    [SerializeField] private float[] attackCheckRadius;
    [SerializeField] private Vector2 pierceSize;

    private Vector2 flyingVelocity;
    private float resistance;
    private float power;

    protected override void Awake()
    {
        if (attackChecks.Length != attackCheckRadius.Length)
            Debug.Log("attackChecks should be set correctly");

        base.Awake();
        sword = GetComponent<Sword>();
    }

    protected override void Update()
    {
        base.HandleComeback();

        transform.right = swordFlyingManager.GetDistanceBetweenMouseAndSword() > 2 ? rb.linearVelocity : new Vector2(1, 0);

        if (swordFlyingManager.GetDistanceBetweenMouseAndSword() < 1)
        {
            rb.linearVelocity = new Vector2(0, 0);
            return;
        }
        else HandleSwordFlying(swordFlyingManager.mousePosition);
    }

    public void SetupFlyingSword(Skill_SwordFlying swordFlyingManager)
    {
        this.swordFlyingManager = swordFlyingManager;

        flyingVelocity = new Vector2(.1f, 0);
        resistance = this.swordFlyingManager.resistance;
        power = this.swordFlyingManager.GetPower();
        player = this.swordFlyingManager.player;

        playerTransform = this.swordFlyingManager.transform.root;
        playerStats = this.swordFlyingManager.player.stats;
        damageScaleData = this.swordFlyingManager.damageScaleData;
    }

    public override void HandleComeback()
    {
        base.HandleComeback();
    }

    protected override void OnTriggerEnter2D(Collider2D collision)
    {

    }

    public void HandlePierceDamage()
    {
        DamageEnemiesInRectangele(transform, pierceSize);
    }

    public void HandleAttackDamage(int i)
    {
        DamageEnemiesInCircle(transform, attackChecks[i - 1], attackCheckRadius[i - 1]);
    }

    public void HandleSpinDamage()
    {
        DamageEnemiesInCircle(transform, .9f);
    }

    private void HandleSwordFlying(Vector2 mousePosition) => rb.linearVelocity = GetVelocity(mousePosition);

    private Vector2 GetVelocity(Vector2 mousePosition)
    {
        float forceValue = Mathf.Min(power / flyingVelocity.magnitude, swordFlyingManager.originalForce);

        Vector2 force = forceValue * GetForceDir(mousePosition);

        flyingVelocity += (force - GetResistanceForce(mousePosition)) * Time.deltaTime;

        return flyingVelocity;
    }

    private Vector2 GetResistanceForce(Vector2 mousePosition)
    {
        float length = (mousePosition - GetSwordPosition()).magnitude;

        if (length < 2)
            return 10f / length * GetForceDir(mousePosition);

        return resistance * flyingVelocity.normalized;
    }

    private Vector2 GetForceDir(Vector2 mousePosition)
    {
        Vector2 forceDir = (mousePosition - GetSwordPosition()).normalized;

        return forceDir;
    }

    public Vector2 GetSwordPosition() => transform.position;
}
