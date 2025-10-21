using System.Linq;
using TMPro;
using UnityEngine;

public class UI_SkillTree : MonoBehaviour, iSaveable
{
    [SerializeField] private int skillPoints;
    [SerializeField] private TextMeshProUGUI pointsNumber;
    [SerializeField] private UI_TreeConnectHandler[] parentNodes;
    private UI_TreeNode[] allTreeNodes;
    public Player_SkillManager skillManager { get; private set; }

    private void Start()
    {
        UpdateAllConnection();
        updateSkillPointsUI();
    }

    public void UnlockDefaultSkills()
    {
        allTreeNodes = GetComponentsInChildren<UI_TreeNode>(true);
        skillManager = FindAnyObjectByType<Player_SkillManager>();

        foreach (var node in allTreeNodes)
            node.UnlockDefaultSkill();
    }

    [ContextMenu("Reset Skill Tree")]
    public void RefundAllSkills()
    {
        UI_TreeNode[] skillNodes = GetComponentsInChildren<UI_TreeNode>();

        foreach (var node in skillNodes)
            node.Refund();
    }
    public bool EnoughSkillPoints(int cost) => skillPoints >= cost;

    public void RemoveSkillPoints(int cost)
    {
        skillPoints -= cost;
        updateSkillPointsUI();
    }

    public void AddSkillPoints(int points)
    {
        skillPoints += points;
        updateSkillPointsUI();
    }

    private void updateSkillPointsUI() => pointsNumber.text = skillPoints.ToString();

    [ContextMenu("Update All Connections")]
    public void UpdateAllConnection()
    {
        foreach (var node in parentNodes)
            node.UpdateAllConnections();

        foreach (var node in parentNodes)
            node.UpdateAllConnections();
    }

    public void SaveData(ref GameData data)
    {
        data.skillPoints = skillPoints;

        data.skillTree.Clear();
        foreach (var skill in skillManager.allSkills)
        {
            foreach (var type in skill.upgradeTypes)
                data.skillTree.Add(type);
        }
    }

    public void LoadData(GameData data)
    {
        foreach (var upgradetype in data.skillTree)
        {
            UI_TreeNode node = allTreeNodes.FirstOrDefault(node => node.skillData.upgradeData.upgradeType == upgradetype);
            node.Unlock();
        }

        skillPoints = data.skillPoints;
    }
}
