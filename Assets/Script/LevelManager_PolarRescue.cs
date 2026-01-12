using UnityEngine;

public class LevelManager_PolarRescue : Singleton<LevelManager_PolarRescue>
{
    [Header("=== DATABASE ===")]
    public LevelDatabase levelDatabase;

    [Header("=== CURRENT LEVEL ===")]
    public int currentLevelNumber = 0;
    private GameObject currentLevelInstance;

    [Header("=== SPAWN POINT ===")]
    public Transform levelSpawnPoint;

    private const string SAVE_KEY_PREFIX = "Level_";

    public override void Awake()
    {
        base.Awake();
        LoadAllLevelProgress();

        // Unlock level 1 by default
        if (!IsLevelUnlocked(1))
        {
            UnlockLevel(1);
        }
    }

    // === LOAD LEVEL ===
    public void LoadLevel(int levelNumber)
    {
        if (levelDatabase == null)
        {
            Debug.LogError("❌ LevelDatabase is NULL!");
            return;
        }

        LevelDatabase.LevelInfo levelInfo = levelDatabase.GetLevel(levelNumber);
        if (levelInfo == null)
        {
            Debug.LogError($"❌ Level {levelNumber} not found!");
            return;
        }

        if (!levelInfo.isUnlocked)
        {
            Debug.LogWarning($"⚠️ Level {levelNumber} is LOCKED!");
            return;
        }

        // Destroy old level
        if (currentLevelInstance != null)
        {
            Destroy(currentLevelInstance);
        }

        // Spawn new level
        Vector3 spawnPos = levelSpawnPoint ? levelSpawnPoint.position : Vector3.zero;
        currentLevelInstance = Instantiate(levelInfo.levelPrefab, spawnPos, Quaternion.identity);
        currentLevelNumber = levelNumber;

        Debug.Log($"✅ Loaded Level {levelNumber}: {levelInfo.levelName}");

        // Refresh game elements after a short delay
        if (IceGridManager_PolarRescue.Instance != null)
        {
            Invoke(nameof(RefreshGridManager), 0f);
        }

        // Open gameplay UI
        UIManager_PolarRescue.Instance.EnableWin(false);
        UIManager_PolarRescue.Instance.EnableHome(false);


        UIManager_PolarRescue.Instance.EnableLevelPanel(false);
        UIManager_PolarRescue.Instance.EnableGameplay(true);
    }

    private void RefreshGridManager()
    {
        if (IceGridManager_PolarRescue.Instance != null)
        {
            IceGridManager_PolarRescue.Instance.RefreshGameElements();
        }
    }

    // === RESET LEVEL ===
    public void ResetCurrentLevel()
    {
        if (currentLevelNumber > 0)
        {
            Debug.Log($"🔄 Resetting Level {currentLevelNumber}...");

            // ✅ TẮT TẤT CẢ UI TRƯỚC
            UIManager_PolarRescue.Instance.EnableWin(false);
        UIManager_PolarRescue.Instance.EnableGameplay(false);
        UIManager_PolarRescue.Instance.EnableHome(false);
        UIManager_PolarRescue.Instance.EnableLevelPanel(false);
            

            // Load lại level (sẽ tự động bật UIGameplay)
            LoadLevel(currentLevelNumber);
        }
        else
        {
            Debug.LogWarning("⚠️ No level to reset!");
        }
    }

    // === WIN LEVEL ===
    public void OnLevelWin()
    {
        Debug.Log($"🎉 Level {currentLevelNumber} COMPLETED!");

        // Unlock next level
        int nextLevelNumber = currentLevelNumber + 1;
        if (nextLevelNumber <= levelDatabase.GetTotalLevels())
        {
            UnlockLevel(nextLevelNumber);
        }

        // ✅ TẮT GAMEPLAY UI TRƯỚC KHI HIỆN WIN
        UIManager_PolarRescue.Instance.EnableGameplay(false);
        UIManager_PolarRescue.Instance.EnableWin(true);

        // Play win sound
        if (SoundManager_PolarRescue.Instance != null)
        {
            SoundManager_PolarRescue.Instance.PlayVFXSound(0); // Win sound index
        }
    }

    // === LOSE LEVEL (ANY PLAYER DIES) ===
    public void OnPlayerDied()
    {
        Debug.Log($"💀 Player died! Resetting level...");

        // Reset after short delay
        Invoke(nameof(ResetCurrentLevel), 1.5f);
    }

    // === NEXT LEVEL ===
    public void LoadNextLevel()
    {
        int nextLevel = currentLevelNumber + 1;
        if (nextLevel <= levelDatabase.GetTotalLevels())
        {
            LoadLevel(nextLevel);
        }
        else
        {
            Debug.Log("🎊 ALL LEVELS COMPLETED!");
            BackToLevelSelect();
        }
    }

    // === BACK TO LEVEL SELECT ===
    public void BackToLevelSelect()
    {
        // Destroy current level
        if (currentLevelInstance != null)
        {
            Destroy(currentLevelInstance);
            currentLevelInstance = null;
        }

        // Close all UI and open level select
        UIManager_PolarRescue.Instance.EnableWin(false);
        UIManager_PolarRescue.Instance.EnableGameplay(false);
        UIManager_PolarRescue.Instance.EnableHome(false);
        UIManager_PolarRescue.Instance.EnableLevelPanel(true);
    }

    // === BACK TO HOME ===
    public void BackToHome()
    {
        // Destroy current level
        if (currentLevelInstance != null)
        {
            Destroy(currentLevelInstance);
            currentLevelInstance = null;
        }

        // Close all UI and open home
        UIManager_PolarRescue.Instance.EnableWin(false);
        UIManager_PolarRescue.Instance.EnableGameplay(false);
        UIManager_PolarRescue.Instance.EnableLevelPanel(false);
        UIManager_PolarRescue.Instance.EnableHome(true);
    }

    // === UNLOCK/LOCK SYSTEM ===
    public void UnlockLevel(int levelNumber)
    {
        LevelDatabase.LevelInfo level = levelDatabase.GetLevel(levelNumber);
        if (level != null)
        {
            level.isUnlocked = true;
            SaveLevelProgress(levelNumber, true);
            Debug.Log($"🔓 Unlocked Level {levelNumber}");
        }
    }

    public bool IsLevelUnlocked(int levelNumber)
    {
        LevelDatabase.LevelInfo level = levelDatabase.GetLevel(levelNumber);
        return level != null && level.isUnlocked;
    }

    // === SAVE/LOAD SYSTEM ===
    private void SaveLevelProgress(int levelNumber, bool unlocked)
    {
        PlayerPrefs.SetInt(SAVE_KEY_PREFIX + levelNumber, unlocked ? 1 : 0);
        PlayerPrefs.Save();
    }

    private void LoadAllLevelProgress()
    {
        if (levelDatabase == null) return;

        foreach (var level in levelDatabase.allLevels)
        {
            int saved = PlayerPrefs.GetInt(SAVE_KEY_PREFIX + level.levelNumber, 0);
            level.isUnlocked = (saved == 1);
        }
    }

    // === RESET ALL PROGRESS ===
    public void ResetAllProgress()
    {
        if (levelDatabase == null) return;

        foreach (var level in levelDatabase.allLevels)
        {
            level.isUnlocked = false;
            PlayerPrefs.DeleteKey(SAVE_KEY_PREFIX + level.levelNumber);
        }

        // Unlock level 1
        UnlockLevel(1);
        PlayerPrefs.Save();

        Debug.Log("🗑️ Reset ALL progress!");
    }
}