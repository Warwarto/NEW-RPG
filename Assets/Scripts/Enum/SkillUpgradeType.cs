public enum SkillUpgradeType
{
    None,

    // ------ Dash Tree ------
    Dash, // Dash to avoid demage

    // ------ Shard Tree ------
    Shard, // The shard explodes when touched by an enemy or time goes up
    Shard_MoveToEnemy, // Shard will move towards nearest enemy
    Shard_MultiCast, // Shard ability can have up to N charge.You can cast time all in a raw
    Shard_Teleport, // You can swap places with the last shard you created
    Shard_TeleportHpRewind, // When you swap places with shard,your HP is same as it was when you created shard

    // ------ Sword Throw Tree ------
    SwordThrow, // You can throw sword to damage enemies from range
    SwordThrow_Spin, // Your sword will spin at one point and damage enemies
    SwordThrow_Pierce, // Pierce sword will pierce N targets
    SwordThrow_Bounce, // Bounce sword will bounce between enemies

    // ------ TimeEcoh ------
    TimeEcho, // Create a clone of a player. It can take damage from enemies.
    TimeEcho_SingleAttack, // Time Echo can perform a singleattack
    TimeEcho_MultiAttack, // Time Echo can perform N attacks
    TimeEcho_ChanceToDuplicate, // Time Echo has a chance to create another time echo when attacks
    TimeEcho_Healwisp, // When time echo dies it creates a wips that flies towards the player to heal it.
                       // Heal is  to percantage of damage taken when died
    TimeEcho_cleansewisp, // Wisp will nowremovenegative effects from player
    TimeEcho_cooldownwisp, // Wisp will reduce cooldown of all skills by N second.

    // ------ Sword Flying ------
    SwordFlying, // 召唤一把跟随鼠标的飞剑，飞剑的伤害与速度相关
    SwordFlying_SpeedUp, // 飞剑的最大速度再次提升
    SwordFlying_Pierce, // 飞剑的最大速度提升
    SwordFlying_Spin, // 飞剑可以旋转，持续造成伤害
    SwordFlying_Attack, // 飞剑可以挥砍造成伤害
}
