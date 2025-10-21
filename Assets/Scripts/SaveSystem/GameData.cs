using System;
using System.Collections.Generic;

[Serializable]
public class GameData
{
    public float playerHealth;

    public string[] lastCheckPoint;
    public SerializableDictionary<string, string> activeCheckPoints;
    public bool isChangeSceneByCheck;

    public SerializableDictionary<string, int> inventory;
    public SerializableDictionary<string, ItemType> equipedItems;
    public string[] quickItemSlots;

    public int skillPoints = 99;
    public List<SkillUpgradeType> skillTree;

    public bool chestOpen;

    public GameData()
    {
        lastCheckPoint = new string[2];
        activeCheckPoints = new SerializableDictionary<string, string>();

        inventory = new SerializableDictionary<string, int>();
        equipedItems = new SerializableDictionary<string, ItemType>();
        quickItemSlots = new string[2];

        skillTree = new List<SkillUpgradeType>();
    }
}
