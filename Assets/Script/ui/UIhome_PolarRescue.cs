using UnityEngine;
using UnityEngine.UI;

public class UIhome_PolarRescue : UICanvas_PolarRescue
{
    [Header("Buttons")]
    public Button playButton;
    public Button settingsButton;
    public Button howToPlayButton;
    public Button resetProgressButton;

    public override void Setup()
    {
        base.Setup();
        SetupButtons();
    }

    private void SetupButtons()
    {
        if (playButton != null)
        {
            playButton.onClick.RemoveAllListeners();
            playButton.onClick.AddListener(OnPlay);
        }

        if (settingsButton != null)
        {
            settingsButton.onClick.RemoveAllListeners();
            settingsButton.onClick.AddListener(OnSettings);
        }

        if (howToPlayButton != null)
        {
            howToPlayButton.onClick.RemoveAllListeners();
            howToPlayButton.onClick.AddListener(OnHowToPlay);
        }

        if (resetProgressButton != null)
        {
            resetProgressButton.onClick.RemoveAllListeners();
            resetProgressButton.onClick.AddListener(OnResetProgress);
        }
    }

    private void OnPlay()
    {
        if (SoundManager_PolarRescue.Instance != null)
        {
            SoundManager_PolarRescue.Instance.PlayVFXSound(1);
        }

        UIManager_PolarRescue.Instance.EnableHome(false);
        UIManager_PolarRescue.Instance.EnableLevelPanel(true);
    }

    private void OnSettings()
    {
        if (SoundManager_PolarRescue.Instance != null)
        {
            SoundManager_PolarRescue.Instance.PlayVFXSound(1);
        }

        UIManager_PolarRescue.Instance.EnableHome(false);
        UIManager_PolarRescue.Instance.EnableSettingPanel(true);
    }

    private void OnHowToPlay()
    {
        if (SoundManager_PolarRescue.Instance != null)
        {

            SoundManager_PolarRescue.Instance.PlayVFXSound(1);}

        UIManager_PolarRescue.Instance.EnableHome(false);
        UIManager_PolarRescue.Instance.EnableHowToPlay(true);
    }

    private void OnResetProgress()
    {
        if (SoundManager_PolarRescue.Instance != null)
        {
            SoundManager_PolarRescue.Instance.PlayVFXSound(1);
        }

        // Confirm reset (you can add a confirmation dialog here)
        if (LevelManager_PolarRescue.Instance != null)
        {
            LevelManager_PolarRescue.Instance.ResetAllProgress();
            Debug.Log("🗑️ All progress has been reset!");
        }
    }
}