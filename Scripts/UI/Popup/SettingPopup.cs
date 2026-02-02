using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingPopup : MonoBehaviour
{
    [SerializeField] private Button backButton;

    [Header("Screen Mode")]
    [SerializeField] private Toggle fullscreenToggle;
    [SerializeField] private Toggle windowedToggle;

    [Header("Resolution")]
    [SerializeField] private TMP_Dropdown resolutionDropdown;
    private Resolution[] resolutions = new Resolution[]
    {
        new Resolution { width = 1920, height = 1080 },
        new Resolution { width = 1600, height = 900 },
        new Resolution { width = 1280, height = 720 },
    };

    [Header("Sound")]
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider sfxSlider;


    private GameManager gameManager;

    private void Awake()
    {
        gameManager = GameManager.Instance;

        backButton.onClick.AddListener(Back);

        fullscreenToggle.onValueChanged.AddListener(isOn => { if (isOn) SetScreen(true); });
        windowedToggle.onValueChanged.AddListener(isOn => { if (isOn) SetScreen(false); });

        resolutionDropdown.onValueChanged.AddListener(ChangeResolution);

        bgmSlider.onValueChanged.AddListener(ChangeBGMSound);
        sfxSlider.onValueChanged.AddListener(ChangeSFXSound);

        Init();
    }

    private void OnEnable()
    {
        Init();
    }

    private void Init()
    {
        bool isFullscreen = Screen.fullScreenMode == FullScreenMode.FullScreenWindow;

        fullscreenToggle.SetIsOnWithoutNotify(isFullscreen);
        windowedToggle.SetIsOnWithoutNotify(!isFullscreen);

        SetScreen(isFullscreen);

        Resolution currentResolution = new Resolution 
        { 
            width = Screen.width,
            height = Screen.height
        };
        int index = FindResolutionIndex(currentResolution);
        resolutionDropdown.SetValueWithoutNotify(index);

        bgmSlider.SetValueWithoutNotify(gameManager.SoundManager.BGM.volume);
        sfxSlider.SetValueWithoutNotify(gameManager.SoundManager.SFX.volume);
    }

    private int FindResolutionIndex(Resolution resolution)
    {
        for (int i = 0; i < resolutions.Length; i++)
        {
            if (resolutions[i].width == resolution.width && resolutions[i].height == resolution.height)
                return i;
        }
        return 0;
    }

    private void Back()
    {
        gameObject.SetActive(false);
    }

    private void SetScreen(bool fullscreen)
    {
        if (fullscreen)
        {
            Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
            resolutionDropdown.enabled = false;
        }
        else
        {
            Screen.fullScreenMode = FullScreenMode.Windowed;
            resolutionDropdown.enabled = true;
        }
    }

    private void ChangeResolution(int index)
    {
        Resolution resolution = resolutions[index];
        Screen.SetResolution(resolution.width, resolution.height, false);
    }

    private void ChangeBGMSound(float value)
    {
        gameManager.SoundManager.ChangeBGMVolume(value);
    }

    private void ChangeSFXSound(float value)
    {
        gameManager.SoundManager.ChangeSFXVolume(value);
    }
}