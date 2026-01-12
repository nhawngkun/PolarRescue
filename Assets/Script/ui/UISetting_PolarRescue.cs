using UnityEngine;
using UnityEngine.UI;

public class UISetting_PolarRescue : UICanvas_PolarRescue
{
    [Header("Sliders")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    [Header("Fill Images")]
    [SerializeField] private Image musicFillImage;
    [SerializeField] private Image sfxFillImage;

    [Header("⭐ Buttons Tăng/Giảm")]
    [SerializeField] private Button musicPlusButton;
    [SerializeField] private Button musicMinusButton;
    [SerializeField] private Button sfxPlusButton;
    [SerializeField] private Button sfxMinusButton;

    [Header("Settings")]
    [SerializeField] private float volumeStep = 0.1f; // Mỗi lần tăng/giảm bao nhiêu

    public override void Setup()
    {
        base.Setup();
        InitializeVolume();
        SetupSliders();
        SetupButtons();
    }

    private void InitializeVolume()
    {
        // Lấy volume hiện tại từ SoundManager
        float musicVol = SoundManager_PolarRescue.Instance.GetMusicVolume();
        float sfxVol = SoundManager_PolarRescue.Instance.GetSFXVolume();

        if (musicSlider != null)
            musicSlider.value = musicVol;

        if (sfxSlider != null)
            sfxSlider.value = sfxVol;

        if (musicFillImage != null)
            musicFillImage.fillAmount = musicVol;

        if (sfxFillImage != null)
            sfxFillImage.fillAmount = sfxVol;
    }

    private void SetupSliders()
    {
        if (musicSlider != null)
        {
            musicSlider.onValueChanged.RemoveAllListeners();
            musicSlider.onValueChanged.AddListener(OnMusicSliderChanged);
        }

        if (sfxSlider != null)
        {
            sfxSlider.onValueChanged.RemoveAllListeners();
            sfxSlider.onValueChanged.AddListener(OnSFXSliderChanged);
        }
    }

    // ✅ SETUP BUTTONS TĂNG/GIẢM
    private void SetupButtons()
    {
        if (musicPlusButton != null)
        {
            musicPlusButton.onClick.RemoveAllListeners();
            musicPlusButton.onClick.AddListener(OnMusicPlus);
        }

        if (musicMinusButton != null)
        {
            musicMinusButton.onClick.RemoveAllListeners();
            musicMinusButton.onClick.AddListener(OnMusicMinus);
        }

        if (sfxPlusButton != null)
        {
            sfxPlusButton.onClick.RemoveAllListeners();
            sfxPlusButton.onClick.AddListener(OnSFXPlus);
        }

        if (sfxMinusButton != null)
        {
            sfxMinusButton.onClick.RemoveAllListeners();
            sfxMinusButton.onClick.AddListener(OnSFXMinus);
        }
    }

    // === SLIDER CALLBACKS ===
    public void OnMusicSliderChanged(float value)
    {
        SoundManager_PolarRescue.Instance.SetMusicVolume(value);

        if (musicFillImage != null)
            musicFillImage.fillAmount = value;
    }

    public void OnSFXSliderChanged(float value)
    {
        SoundManager_PolarRescue.Instance.SetSFXVolume(value);

        if (sfxFillImage != null)
            sfxFillImage.fillAmount = value;
    }

    // === ✅ BUTTON CALLBACKS - MUSIC ===
    private void OnMusicPlus()
    {
        if (musicSlider != null)
        {
            float newValue = Mathf.Clamp01(musicSlider.value + volumeStep);
            musicSlider.value = newValue;
        }

        // Play feedback sound
        if (SoundManager_PolarRescue.Instance != null)
        {
            SoundManager_PolarRescue.Instance.PlayVFXSound(1);
        }
    }

    private void OnMusicMinus()
    {
        if (musicSlider != null)
        {
            float newValue = Mathf.Clamp01(musicSlider.value - volumeStep);
            musicSlider.value = newValue;
        }

        // Play feedback sound
        if (SoundManager_PolarRescue.Instance != null)
        {
            SoundManager_PolarRescue.Instance.PlayVFXSound(1);
        }
    }

    // === ✅ BUTTON CALLBACKS - SFX ===
    private void OnSFXPlus()
    {
        if (sfxSlider != null)
        {
            float newValue = Mathf.Clamp01(sfxSlider.value + volumeStep);
            sfxSlider.value = newValue;
        }

        // Play feedback sound
        if (SoundManager_PolarRescue.Instance != null)
        {
            SoundManager_PolarRescue.Instance.PlayVFXSound(1);
        }
    }

    private void OnSFXMinus()
    {
        if (sfxSlider != null)
        {
            float newValue = Mathf.Clamp01(sfxSlider.value - volumeStep);
            sfxSlider.value = newValue;
        }

        // Play feedback sound
        if (SoundManager_PolarRescue.Instance != null)
        {
            SoundManager_PolarRescue.Instance.PlayVFXSound(1);
        }
    }

    // === BACK BUTTON ===
    public void Back()
    {
        UIManager_PolarRescue.Instance.EnableSettingPanel(false);
        UIManager_PolarRescue.Instance.EnableHome(true);

      
    }
}