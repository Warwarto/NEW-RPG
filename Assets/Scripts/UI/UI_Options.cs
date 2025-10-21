using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class UI_Options : MonoBehaviour
{
    private UI ui;

    [SerializeField] private Toggle miniHealthBar;

    [Space]
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private float mixerMultiplier = 25;

    [Header("BGM Volume Settings")]
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private string bgmParameter;

    [Header("SFX Volume Settings")]
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private string sfxParameter;

    private string mainMenu;
    private LanguageType language;
    [SerializeField] private TextList_DataSO textList;

    private void Awake()
    {
        mainMenu = "MainMenu";
        language = LanguageType.Chinese;
        LoadLanguage();
        ChangeLanguage(language);
    }

    private void Start()
    {
        LoadHealthBar();
    }

    public void ChangeLanguageToChinese() => ChangeLanguage(LanguageType.Chinese);
    public void ChangeLanguageToEnglish() => ChangeLanguage(LanguageType.English);

    private void ChangeLanguage(LanguageType type)
    {
        if (language == type) return;
        language = type;
        foreach (var item in textList.textList)
        {
            item.ChangeLanguageUsed(type);
        }
    }

    public void BGMSliderValue(float value) => SetVolumeSlider(bgmParameter, value);

    public void SFXSliderValue(float value) => SetVolumeSlider(sfxParameter, value);

    private void SetVolumeSlider(string sliderParameter, float value)
    {
        float newValue = Mathf.Log10(value) * mixerMultiplier;
        if (value == 0f)
            audioMixer.SetFloat(sliderParameter, -80f);
        else audioMixer.SetFloat(sliderParameter, newValue);
    }

    public void ReturnMainMenu()
    {
        Time.timeScale = 1f;
        GameManager.instance.ChangSceneByCheck(mainMenu);
    }

    public void LoadHealthBar()
    {
        miniHealthBar.isOn = PlayerPrefs.GetString("healthBarEnable", "True") == "True";
        miniHealthBar.onValueChanged.AddListener(OnHealthBarToggleChange);
        miniHealthBar.onValueChanged.AddListener(AudioManager.instance.ButtonClick);
    }

    private void OnHealthBarToggleChange(bool isOn)
    {
        ui = GetComponentInParent<UI>();
        PlayerPrefs.SetString("healthBarEnable", isOn.ToString());
        if (ui != null)
            ui.inGameUI.player.health.EnableHealthBar(isOn);
    }

    public void LoadLanguage()
    {
        if(PlayerPrefs.HasKey("languageInt"))
            language = (LanguageType)PlayerPrefs.GetInt("languageInt");
    }

    public void LoadParameter()
    {
        sfxSlider.value = PlayerPrefs.GetFloat(sfxParameter, .6f);
        bgmSlider.value = PlayerPrefs.GetFloat(bgmParameter, .6f);
    }

    private void OnEnable()
    {
        LoadParameter();
    }

    private void OnDisable()
    {
        PlayerPrefs.SetFloat(sfxParameter, sfxSlider.value);
        PlayerPrefs.SetFloat(bgmParameter, bgmSlider.value);

        PlayerPrefs.SetInt("languageInt", ((int)language));
    }
}
