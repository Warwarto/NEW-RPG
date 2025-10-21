using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Audio/Audio Database")]
public class Audio_DataSO : ScriptableObject
{
    public List<AudioClipData> player;
    public List<AudioClipData> UI;

    [Header("Level BGM")]
    public List<AudioClipData> mainMenu;
    public List<AudioClipData> level;

    [Header("Enemy")]
    public List<AudioClipData> skeleton;
    public List<AudioClipData> blueWitch;
    public List<AudioClipData> hat;

    [Header("Objects SFX")]
    public List<AudioClipData> objects;

    private Dictionary<string, AudioClipData> clipCollection;

    private void OnEnable()
    {
        clipCollection = new Dictionary<string, AudioClipData>();

        AddToCollection(player);
        AddToCollection(UI);

        AddToCollection(mainMenu);
        AddToCollection(level);

        AddToCollection(skeleton);
        AddToCollection(blueWitch);
        AddToCollection(hat);

        AddToCollection(objects);
    }

    public AudioClipData Get(string audioName)
    {
        return clipCollection.TryGetValue(audioName, out var data) ? data : null;
    }

    public void AddToCollection(List<AudioClipData> listToAdd)
    {
        foreach (var data in listToAdd)
        {
            if (data != null && !clipCollection.ContainsKey(data.audioName))
                clipCollection.Add(data.audioName, data);
        }
    }
}

[System.Serializable]
public class AudioClipData
{
    public string audioName;
    public List<AudioClip> clips = new List<AudioClip>();
    [Range(0f, 1f)] public float volume = 1f;

    public AudioClip GetRandomClip()
    {
        if (clips == null || clips.Count == 0)
            return null;

        return clips[Random.Range(0, clips.Count)];
    }
}

