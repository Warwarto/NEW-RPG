using Opsive.BehaviorDesigner.Runtime;
using UnityEngine;

public class Entity_SFX : MonoBehaviour
{
    private AudioSource audioSource;
    protected BehaviorTree tree;

    protected virtual void Awake()
    {
        audioSource = GetComponentInChildren<AudioSource>();
        tree = GetComponentInChildren<BehaviorTree>();
    }

    public void PlaySFX(string audioName) => AudioManager.instance.PlaySFX(audioName, audioSource);

    public void StartSFX(string audioName, bool start) => AudioManager.instance.StartSFX(audioName, audioSource, start);
}
