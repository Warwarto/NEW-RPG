using System;
using UnityEditor;
using UnityEngine;

[CreateAssetMenu(menuName = "RPG Setup/Item Data/Item effect/Buff effect", fileName = "Item effect data - Buff")]
public class ItemEffect_Buff : ItemEffect_DataSO
{
    [SerializeField] private BuffEffectData[] buffsToApply;
    [SerializeField] private float duration;
    [SerializeField] private string source;

    private void OnValidate()
    {
#if UNITY_EDITOR
        source = Guid.NewGuid().ToString();
#endif
    }

    public override bool CanBeUsed(Player player)
    {
        this.player = player;
        return player.stats.CanApplyBuffof(source);
    }

    public override void ExecuteEffect()
    {
        player.stats.ApplyBuff(buffsToApply, duration, source);
        player = null;
    }
}
