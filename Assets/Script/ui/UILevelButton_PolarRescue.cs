using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UILevelButton_PolarRescue : MonoBehaviour
{
    [Header("=== REFS ===")]
    public Button button;
    public TextMeshProUGUI levelNumberText;
    public Image thumbnailImage;
    public GameObject lockIcon;
    public GameObject unlockIcon;

    private LevelDatabase.LevelInfo levelInfo;

    public void Setup(LevelDatabase.LevelInfo info)
    {
        levelInfo = info;

        if (levelNumberText)
        {
            levelNumberText.text = info.levelNumber.ToString();
        }

        if (thumbnailImage && info.levelThumbnail)
        {
            thumbnailImage.sprite = info.levelThumbnail;
        }

        UpdateLockState();

        // Setup button click
        if (button)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(OnButtonClick);
        }
    }

    public void UpdateLockState()
    {
        if (levelInfo == null) return;

        bool isUnlocked = levelInfo.isUnlocked;

        if (lockIcon) lockIcon.SetActive(!isUnlocked);
        if (unlockIcon) unlockIcon.SetActive(isUnlocked);

        if (button) button.interactable = isUnlocked;

        // Visual feedback
        if (thumbnailImage)
        {
            Color color = thumbnailImage.color;
            color.a = isUnlocked ? 1f : 0.5f;
            thumbnailImage.color = color;
        }
    }

    private void OnButtonClick()
    {
        if (levelInfo == null || !levelInfo.isUnlocked) return;

        Debug.Log($"🎮 Loading Level {levelInfo.levelNumber}");

        // Play click sound
        if (SoundManager_PolarRescue.Instance != null)
        {
            SoundManager_PolarRescue.Instance.PlayVFXSound(1);
        }

        // Load level
        if (LevelManager_PolarRescue.Instance != null)
        {
            LevelManager_PolarRescue.Instance.LoadLevel(levelInfo.levelNumber);
        }
    }
}