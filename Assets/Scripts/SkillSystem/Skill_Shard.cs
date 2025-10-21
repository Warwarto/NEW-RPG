using System.Collections;
using UnityEngine;

public class Skill_Shard : Skill_Base
{
    private SkillObject_Shard currentShard;
    private Entity_Health playerHealth;

    [SerializeField] private GameObject shardPrefab;
    [SerializeField] private float detonateTime = 2;

    [Header("Moving Shard Upgrade")]
    [SerializeField] private float shardSpeed = 7;

    [Header("Multicast Shard Upgrade")]
    [SerializeField] private int maxCharges = 3;
    private int currentCharges;
    private bool isRecharging;

    [Header("Teleport Shard Upgrade")]
    [SerializeField] private float shardExistDuration = 10;

    [Header("Health Rewind Shard Upgrade")]
    [SerializeField] private float savedHealthPercent;

    protected override void Awake()
    {
        base.Awake();
        currentCharges = maxCharges;
        playerHealth = GetComponentInParent<Entity_Health>();
    }

    public override void TryUseSkill()
    {
        if (!CanUseSkill()) return;

        if (Unlocked(SkillUpgradeType.Shard_MultiCast))
            HandleShardMulticast();

        else if (Unlocked(SkillUpgradeType.Shard_MoveToEnemy))
            HandleShardMoving();

        else if (Unlocked(SkillUpgradeType.Shard_TeleportHpRewind))
            HandleShardHealthRewind();

        else if (Unlocked(SkillUpgradeType.Shard_Teleport))
            HandleShardTeleprot();

        else if (Unlocked(SkillUpgradeType.Shard))
            HandleShardRegular();
    }

    private void HandleShardHealthRewind()
    {
        if (currentShard == null)
        {
            CreateShard();
            savedHealthPercent = playerHealth.GetHealthPercent();
        }
        else
        {
            SwapPlayerAndShard();
            playerHealth.SetHealthToPercent(savedHealthPercent);
        }
    }

    private void HandleShardTeleprot()
    {
        if (currentShard == null)
            CreateShard();
        else
            SwapPlayerAndShard();
    }

    private void SwapPlayerAndShard()
    {
        Vector3 shardPosition = currentShard.transform.position;
        Vector3 playerPosition = player.transform.position;

        currentShard.transform.position = playerPosition;
        player.TeleportPlayer(shardPosition);

        currentShard.Explode();
    }

    private void HandleShardMulticast()
    {
        if (currentCharges <= 0) return;

        CreateShard();

        currentShard.MoveTowardsClosestTarget(shardSpeed);

        currentCharges--;

        if (isRecharging == false)
            StartCoroutine(ShardRechargeCo());
    }

    private IEnumerator ShardRechargeCo()
    {
        isRecharging = true;

        while (currentCharges < maxCharges)
        {
            yield return new WaitForSeconds(cooldown);
            currentCharges++;
        }

        isRecharging = false;
    }

    private void HandleShardRegular()
    {
        CreateShard();

        SetSkillOnCooldown();
    }

    private void HandleShardMoving()
    {
        CreateShard();

        currentShard.MoveTowardsClosestTarget(shardSpeed);

        SetSkillOnCooldown();
    }

    public void CreateShard()
    {
        float detonateTime = GetDetonationTime();

        GameObject shard = Instantiate(shardPrefab, transform.position, Quaternion.identity);

        currentShard = shard.GetComponent<SkillObject_Shard>();

        currentShard.SetupShard(this);

        if (Unlocked(SkillUpgradeType.Shard_Teleport))
            currentShard.onExplode += ForceCooldown;
    }

    public void CreateRawShard()
    {
        bool canMove = Unlocked(SkillUpgradeType.Shard_MoveToEnemy);

        GameObject shard = Instantiate(shardPrefab, transform.position, Quaternion.identity);

        shard.GetComponent<SkillObject_Shard>().SetupShard(this, detonateTime, canMove, shardSpeed);
    }

    public float GetDetonationTime()
    {
        if (Unlocked(SkillUpgradeType.Shard_Teleport))
            return shardExistDuration;

        return detonateTime;
    }

    private void ForceCooldown()
    {
        if (OnCoolDown() == false)
        {
            SetSkillOnCooldown();
            currentShard.onExplode -= ForceCooldown;
        }
    }
}
