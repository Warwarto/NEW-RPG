using UnityEngine;

public class Player_Combat : Entity_Combat
{
    [Header("Counter attack details")]
    [SerializeField] private float counterRecovery = .2f;

    protected override void Update()
    {
        base.Update();
    }

    public override void PerformAttack(out bool targetGotHit)
    {
        base.PerformAttack(out targetGotHit);

        if (targetGotHit) sfx.PlaySFX("player_attackHit");
        else sfx.PlaySFX("player_attackMiss");
    }

    public bool CounterAttackPerformed()
    {
        bool hasPerformedCounter = false;

        foreach (var target in GetDetectedColliders())
        {
            Debug.Log(target.gameObject.layer);


            ICounterable counterable = target.GetComponent<ICounterable>();

            if (counterable == null)
                continue;

            if (counterable.CanBeCountered)
            {
                counterable.HandleCounter();
                hasPerformedCounter = true;
            }
        }

        return hasPerformedCounter;
    }

    public float GetCounterRecoveryDuration() => counterRecovery;
}
