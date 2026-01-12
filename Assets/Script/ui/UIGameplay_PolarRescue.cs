using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIGameplay_PolarRescue : UICanvas_PolarRescue
{
    [Header("=== BUTTONS ===")]
    public Button homeButton;
    public Button resetButton;
    public Button pauseButton;

    [Header("=== MOBILE CONTROLS ===")]
    public Button moveUpButton;
    public Button moveDownButton;
    public Button moveLeftButton;
    public Button moveRightButton;
    public Button switchPlayerButton;

    [Header("=== INFO ===")]
    public TextMeshProUGUI levelNumberText;
    public TextMeshProUGUI levelNameText;

    // Biến để theo dõi level hiện tại nhằm tự động update khi Next Level
    private int _cachedLevelNumber = -999;
    

    public override void Setup()
    {
        base.Setup();

        if (homeButton)
        {
            homeButton.onClick.RemoveAllListeners();
            homeButton.onClick.AddListener(OnHomeButton);
        }

        if (resetButton)
        {
            resetButton.onClick.RemoveAllListeners();
            resetButton.onClick.AddListener(OnResetButton);
        }

        if (pauseButton)
        {
            pauseButton.onClick.RemoveAllListeners();
            pauseButton.onClick.AddListener(OnPauseButton);
        }

        // Setup các nút điều khiển
        SetupMobileControls();
    }
    
    

    private void SetupMobileControls()
    {
        if (moveUpButton)
        {
            moveUpButton.onClick.RemoveAllListeners();
            moveUpButton.onClick.AddListener(() => OnMoveButton(Vector2Int.up));
        }

        if (moveDownButton)
        {
            moveDownButton.onClick.RemoveAllListeners();
            moveDownButton.onClick.AddListener(() => OnMoveButton(Vector2Int.down));
        }

        if (moveLeftButton)
        {
            moveLeftButton.onClick.RemoveAllListeners();
            moveLeftButton.onClick.AddListener(() => OnMoveButton(Vector2Int.left));
        }

        if (moveRightButton)
        {
            moveRightButton.onClick.RemoveAllListeners();
            moveRightButton.onClick.AddListener(() => OnMoveButton(Vector2Int.right));
        }

        if (switchPlayerButton)
        {
            switchPlayerButton.onClick.RemoveAllListeners();
            switchPlayerButton.onClick.AddListener(OnSwitchPlayer);
        }
    }
    

    public override void Open()
    {
        base.Open();

        // Đảm bảo Canvas Group hiển thị đúng
        CanvasGroup canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = true;
            canvasGroup.interactable = true;
        }

        SetupMobileControls();

        // ✅ GỌI REFRESH CÓ DELAY KHI VỪA MỞ (Xử lý trường hợp Reset)
        RefreshUIWithDelay();
    }

    // ✅ TỰ ĐỘNG PHÁT HIỆN KHI LEVEL THAY ĐỔI (Xử lý trường hợp Next Level)
    private void Update()
    {
        if (LevelManager_PolarRescue.Instance != null)
        {
            // Nếu số level thay đổi (nghĩa là vừa qua màn mới)
            if (LevelManager_PolarRescue.Instance.currentLevelNumber != _cachedLevelNumber)
            {
                _cachedLevelNumber = LevelManager_PolarRescue.Instance.currentLevelNumber;
                RefreshUIWithDelay();
            }
        }
    }

    // ✅ HÀM LÀM MỚI UI VỚI ĐỘ TRỄ (Để chờ Player cũ bị hủy hoàn toàn)
    private void RefreshUIWithDelay()
    {
        // Hủy các lệnh cũ nếu có để tránh gọi chồng chéo
        CancelInvoke(nameof(UpdateUIContent));

        // Đợi 0.1s rồi mới cập nhật (đủ thời gian để lệnh Destroy màn cũ thực thi)
        Invoke(nameof(UpdateUIContent), 0.1f);
    }

    // Hàm thực hiện cập nhật UI thực tế
    private void UpdateUIContent()
    {
        UpdateLevelInfo();
        UpdateSwitchButtonState();
    }

    private void UpdateLevelInfo()
    {
        if (LevelManager_PolarRescue.Instance == null || LevelManager_PolarRescue.Instance.levelDatabase == null) return;

        int currentLevel = LevelManager_PolarRescue.Instance.currentLevelNumber;
        LevelDatabase.LevelInfo levelInfo = LevelManager_PolarRescue.Instance.levelDatabase.GetLevel(currentLevel);

        if (levelInfo != null)
        {
            if (levelNumberText) levelNumberText.text = $"Level {levelInfo.levelNumber}";
            if (levelNameText) levelNameText.text = levelInfo.levelName;
        }
    }

    // ✅ KIỂM TRA SỐ LƯỢNG PLAYER ĐỂ ẨN/HIỆN NÚT
    private void UpdateSwitchButtonState()
    {
        if (switchPlayerButton == null) return;

        // Tìm tất cả player đang active
        var players = FindObjectsOfType<IcePlayerController_PolarRescue>();
        int activeCount = 0;

        foreach (var p in players)
        {
            // Kiểm tra kỹ hơn để chắc chắn không đếm player đang bị hủy
            if (p != null && p.gameObject.activeInHierarchy)
            {
                activeCount++;
            }
        }

        // Chỉ hiện nút khi có nhiều hơn 1 player
        if (activeCount > 1)
        {
            switchPlayerButton.gameObject.SetActive(true);
        }
        else
        {
            switchPlayerButton.gameObject.SetActive(false);
        }
    }

    private void OnMoveButton(Vector2Int direction)
    {
        if (IceGridManager_PolarRescue.Instance == null) return;

        var players = FindObjectsOfType<IcePlayerController_PolarRescue>();

        foreach (var player in players)
        {
            // Dùng Reflection để lấy biến private isControlActive
            bool isControlActive = false;
            var field = player.GetType().GetField("isControlActive",
                System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance);

            if (field != null) isControlActive = (bool)field.GetValue(player);

            if (player.gameObject.activeSelf && !player.hasExitedSafely && isControlActive)
            {
                player.OnMobileInput(direction);
                return;
            }
        }
    }

    private void OnSwitchPlayer()
    {
        if (IceGridManager_PolarRescue.Instance != null)
        {
            IceGridManager_PolarRescue.Instance.SwitchPlayer();
        }
    }

    private void OnHomeButton()
    {
        if (LevelManager_PolarRescue.Instance != null)
        {
            LevelManager_PolarRescue.Instance.BackToHome();
        }
    }

    private void OnResetButton()
    {
        if (LevelManager_PolarRescue.Instance != null)
        {
            LevelManager_PolarRescue.Instance.ResetCurrentLevel();
        }
    }

    private void OnPauseButton()
    {
        UIManager_PolarRescue.Instance.EnablePasue(true);
        UIManager_PolarRescue.Instance.PauseGame();
    }
}