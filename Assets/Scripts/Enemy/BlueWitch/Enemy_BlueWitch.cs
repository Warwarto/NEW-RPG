using System.Collections;
using UnityEngine;

public class Enemy_BlueWitch : Enemy, ICounterable
{
    public bool CanBeCountered => canBeStunned;

    [Header("Hat Fly Details")]
    [SerializeField] private float hatFlySpeed;
    [SerializeField] private float hatFlyDuration;
    [SerializeField] private float hatFlyMin;
    [SerializeField] private float hatFlyMax;

    [Header("Hat Summon Details")]
    [SerializeField] private GameObject hatPrefab;

    public AttackObject_Hat currentHat { get; set; }
    private Coroutine tryShoot;

    protected override void Awake()
    {
        base.Awake();

        idleState = new Enemy_IdleState(this, stateMachine, "idle");
        battleState = new Enemy_BattleState(this, stateMachine, "battle");
        deadState = new BlueWitch_DeadState(this, stateMachine, "battle");

        tree.SetVariableValue("moveSpeed", battleMoveSpeed);
        tree.SetVariableValue("hatFlySpeed", hatFlySpeed);
        tree.SetVariableValue("hatFlyDuration", hatFlyDuration);
        tree.SetVariableValue("hatFlyMin", hatFlyMin);
        tree.SetVariableValue("hatFlyMax", hatFlyMax);
        tree.SetVariableValue("animator", anim);
    }

    public override void Update()
    {
        base.Update();

        UI.instance.inGameUI.UpdateHealthBar_Boss(health.GetHealthPercent(), questTargetID);
    }

    public void HandleCounter()
    {
        stunned = true;
    }

    public void SummonHat(Vector3 appearPosition)
    {
        GameObject cloudVfx = Instantiate(vfx.cloudVfx, appearPosition, Quaternion.identity);
        GameObject hat = Instantiate(hatPrefab, appearPosition, Quaternion.identity);
        currentHat = hat.GetComponent<AttackObject_Hat>();
        currentHat.SetTarget(target);
    }

    public void HatDisappear()
    {
        GameObject cloudVfx = Instantiate(vfx.cloudVfx, currentHat.transform.position, Quaternion.identity);
        Destroy(currentHat.gameObject);
    }

    public void HatShoot()
    {
        if (tryShoot != null) StopCoroutine(tryShoot);
        tryShoot = StartCoroutine(TryShootCo());
    }
    private IEnumerator TryShootCo()
    {
        currentHat.SetCanShoot(true);
        yield return new WaitForSeconds(0.5f);
        currentHat.SetCanShoot(false);
    }
}
