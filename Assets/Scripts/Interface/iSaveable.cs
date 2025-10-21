using UnityEngine;

public interface iSaveable  
{
    public void SaveData(ref GameData data);
    public void LoadData(GameData data);
}
