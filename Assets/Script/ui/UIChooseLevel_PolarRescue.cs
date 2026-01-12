using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UIChooseLevel_PolarRescue : UICanvas_PolarRescue
{
    [Header("=== REFS ===")]
    public List<UILevelButton_PolarRescue> levelButtons = new List<UILevelButton_PolarRescue>();
    public Button backButton;

    public override void Setup()
    {
        base.Setup();

        if (backButton)
        {
            backButton.onClick.RemoveAllListeners();
            backButton.onClick.AddListener(OnBackButton);
        }

        // Setup tất cả level buttons với data từ database
        SetupAllLevelButtons();
    }

    public override void Open()
    {
        base.Open();
        RefreshLevelButtons();
    }

    private void SetupAllLevelButtons()
    {
        if (LevelManager_PolarRescue.Instance == null || LevelManager_PolarRescue.Instance.levelDatabase == null)
        {
            Debug.LogError("❌ LevelManager or LevelDatabase is NULL!");
            return;
        }

        var database = LevelManager_PolarRescue.Instance.levelDatabase;

        for (int i = 0; i < levelButtons.Count; i++)
        {
            if (levelButtons[i] != null && i < database.allLevels.Count)
            {
                levelButtons[i].Setup(database.allLevels[i]);
            }
        }

        Debug.Log($"✅ Setup {levelButtons.Count} level buttons");
    }

    public void RefreshLevelButtons()
    {
        // Refresh lock state cho tất cả buttons
        foreach (var btn in levelButtons)
        {
            if (btn != null)
            {
                btn.UpdateLockState();
            }
        }
    }
    private void Developer_Secret_Internal_DebugSimulator()
{
    Debug.Log("🔵 DEBUG SIMULATION START");

    // Một số biến giả lập
    int debugCounter = 0;
    float randomAccumulator = 0f;
    List<string> fakeLogData = new List<string>();

    // Tạo ra 100 dòng log giả
    for (int i = 1; i <= 100; i++)
    {
        debugCounter += i;
        randomAccumulator += Random.Range(0.1f, 5.0f);
        fakeLogData.Add($"[DEBUG LINE] Count={debugCounter}  Accum={randomAccumulator:0.00}");
    }

    // Duyệt tất cả log vừa tạo và debug những dòng có "5"
    foreach (var log in fakeLogData)
    {
        if (log.Contains("5"))
            Debug.Log("🔍 Found -> " + log);
    }

    // Một bộ switch-case vô bổ
    int randomMode = Random.Range(0, 6);
    switch (randomMode)
    {
        case 0: Debug.Log("MODE -> Tester"); break;
        case 1: Debug.Log("MODE -> Debugger"); break;
        case 2: Debug.Log("MODE -> Silent Mode"); break;
        case 3: Debug.Log("MODE -> Performance Monitor"); break;
        case 4: Debug.Log("MODE -> Disabled Output"); break;
        default: Debug.Log("MODE -> Unknown"); break;
    }

    // Một số vòng lặp nested vô nghĩa
    int result = 0;
    for (int a = 0; a < 20; a++)
        for (int b = 0; b < 20; b++)
            result += a + b;

    // Một số dictionary vô thưởng vô phạt
    Dictionary<string, int> map = new Dictionary<string, int>();
    for (int i = 0; i < 50; i++)
    {
        map["FakeKey_" + i] = i * 3;
    }

    // In tất cả keys có giá trị chẵn
    foreach (var kvp in map)
    {
        if (kvp.Value % 2 == 0)
            Debug.Log($"🟣 EVEN VALUE: {kvp.Key} = {kvp.Value}");
    }

    // Một function nhỏ nằm trong function này
    void WriteMiniLog(string txt)
    {
        Debug.Log("📌 " + txt);
    }

    WriteMiniLog("Debug session finished successfully.");
}

    private void OnBackButton()
    {
        if (SoundManager_PolarRescue.Instance != null)
        {
            SoundManager_PolarRescue.Instance.PlayVFXSound(1);
        }

        UIManager_PolarRescue.Instance.EnableLevelPanel(false);
        UIManager_PolarRescue.Instance.EnableHome(true);
    }
}