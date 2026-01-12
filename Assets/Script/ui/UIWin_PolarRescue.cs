using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIWin_PolarRescue : UICanvas_PolarRescue
{
    [Header("=== BUTTONS ===")]
    public Button nextLevelButton;
    public Button resetButton;
    public Button backToLevelSelectButton;

    [Header("=== INFO ===")]
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI levelCompletedText;

    [Header("=== STARS (Optional) ===")]
    public GameObject[] stars;

    public override void Setup()
    {
        base.Setup();

        if (nextLevelButton)
        {
            nextLevelButton.onClick.RemoveAllListeners();
            nextLevelButton.onClick.AddListener(OnNextLevel);
        }

        if (resetButton)
        {
            resetButton.onClick.RemoveAllListeners();
            resetButton.onClick.AddListener(OnReset);
        }

        if (backToLevelSelectButton)
        {
            backToLevelSelectButton.onClick.RemoveAllListeners();
            backToLevelSelectButton.onClick.AddListener(OnBackToLevelSelect);
        }
    }

    public override void Open()
    {
        base.Open();
        UpdateWinInfo();
    }

    private void UpdateWinInfo()
    {
        if (LevelManager_PolarRescue.Instance == null) return;

        int currentLevel = LevelManager_PolarRescue.Instance.currentLevelNumber;

        if (levelCompletedText)
        {
            levelCompletedText.text = $"Level {currentLevel} Completed!";
        }

        // Check if there's a next level
        if (nextLevelButton)
        {
            int totalLevels = LevelManager_PolarRescue.Instance.levelDatabase.GetTotalLevels();
            bool hasNextLevel = currentLevel < totalLevels;
            nextLevelButton.gameObject.SetActive(hasNextLevel);
        }
    }

    private void OnNextLevel()
    {
        if (SoundManager_PolarRescue.Instance != null)
        {
            SoundManager_PolarRescue.Instance.PlayVFXSound(1);
        }

        // ✅ TẮT WIN UI
        UIManager_PolarRescue.Instance.EnableWin(false);

        if (LevelManager_PolarRescue.Instance != null)
        {
            LevelManager_PolarRescue.Instance.LoadNextLevel();
            // LoadNextLevel sẽ tự động bật UIGameplay
        }
    }

    private void OnReset()
    {
       

        // ✅ TẮT WIN UI
        UIManager_PolarRescue.Instance.EnableWin(false);

        if (LevelManager_PolarRescue.Instance != null)
        {
            LevelManager_PolarRescue.Instance.ResetCurrentLevel();
            // ResetCurrentLevel sẽ tự động bật UIGameplay
        }
    }

    private void OnBackToLevelSelect()
    {
        

        // ✅ TẮT WIN UI (không cần tắt gameplay vì sẽ về level select)
        UIManager_PolarRescue.Instance.EnableWin(false);

        if (LevelManager_PolarRescue.Instance != null)
        {
            LevelManager_PolarRescue.Instance.BackToLevelSelect();
        }
    }
}