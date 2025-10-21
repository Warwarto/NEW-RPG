using System.Collections;
using UnityEngine;

public class AudioManager : MonoBehaviour,iSaveable
{
    public static AudioManager instance;

    [SerializeField] private Audio_DataSO audioData;
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;

    private Coroutine currentBGMCo;
    private bool bgmShouldPlay;
    private string currentBGM;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        if (!bgmSource.isPlaying && bgmShouldPlay && !string.IsNullOrEmpty(currentBGM))
            NextBGM(currentBGM);

        if (bgmSource.isPlaying && !bgmShouldPlay)
            StopBGM();
    }

    public void StartBGM(string audioName)
    {
        bgmShouldPlay = true;
        if (currentBGM == audioName) return;
        NextBGM(audioName);
    }

    public void NextBGM(string audioName)
    {
        bgmShouldPlay = true;
        currentBGM = audioName;

        if (currentBGMCo != null)
            StopCoroutine(currentBGMCo);

        currentBGMCo = StartCoroutine(SwitchBGMCo(audioName));
    }

    public void StopBGM()
    {
        bgmShouldPlay = false;

        if (currentBGMCo != null)
            StopCoroutine(currentBGMCo);

        StartCoroutine(FadeVolumeCo(bgmSource, 0f, 1f));
    }

    private IEnumerator SwitchBGMCo(string audioName)
    {
        AudioClipData data = audioData.Get(audioName);
        AudioClip targetMusic = data.GetRandomClip();

        if (bgmSource.isPlaying)
            yield return FadeVolumeCo(bgmSource, 0f, 1f);

        bgmSource.clip = targetMusic;
        bgmSource.volume = 0;
        bgmSource.Play();

        StartCoroutine(FadeVolumeCo(bgmSource, data.volume, 1f));
    }

    private IEnumerator FadeVolumeCo(AudioSource source, float targetVolume, float duration)
    {
        float time = 0;
        float startVolume = source.volume;

        while (time < duration)
        {
            time += Time.deltaTime;

            source.volume = Mathf.Lerp(startVolume, targetVolume, time / duration);
            yield return null;
        }

        source.volume = targetVolume;
    }

    public void PlaySFX(string soundName, AudioSource sfxSource)
    {
        if (soundName == "")
        {
            sfxSource.Stop();
            return;
        }
        var clip = SetSource(soundName, sfxSource);
        sfxSource.loop = false;

        sfxSource.PlayOneShot(clip);
    }

    public void StartSFX(string soundName, AudioSource sfxSource, bool start)
    {
        if (start)
        {
            SetSource(soundName, sfxSource);
            sfxSource.loop = true;
            sfxSource.Play();
        }
        else sfxSource.Stop();
    }

    private AudioClip SetSource(string soundName, AudioSource sfxSource)
    {
        var data = audioData.Get(soundName);
        if (data == null) return null;

        var clip = data.GetRandomClip();
        if (clip == null) return null;

        sfxSource.clip = clip;
        sfxSource.pitch = Random.Range(.95f, 1.1f);
        sfxSource.volume = data.volume;
        return clip;
    }


    public void ButtonClick(bool b = true) => PlaySFX("button_click", sfxSource);

    public void SaveData(ref GameData data)
    {
        
    }

    public void LoadData(GameData data)
    {
        if (currentBGM == "BGM_battle") NextBGM("BGM_mainMenu");
    }
}
