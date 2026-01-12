using UnityEngine;

// Định nghĩa các loại Player
public enum PlayerType
{
    Type1, // Ví dụ: Đỏ
    Type2, // Ví dụ: Xanh
    Type3, // Ví dụ: Vàng
    Type4  // [ĐẶC BIỆT]: Phải nhảy ra khỏi Map
}

public class IceGoal_PolarRescue : MonoBehaviour
{
    [Header("=== SETTINGS ===")]
    public PlayerType goalType; // Loại đích này dành cho ai

    [Header("=== VISUALS ===")]
    [Tooltip("Kéo object hiển thị dấu Tích (V) vào đây")]
    public GameObject correctVisual; 
    
    [Tooltip("Kéo object hiển thị dấu Chéo (X) vào đây")]
    public GameObject wrongVisual;   

    void Start()
    {
        // Ẩn visual khi bắt đầu
        ResetVisuals();
    }

    // Hàm gọi khi Player đi vào ô này
    public void OnPlayerEnter(PlayerType incomingType)
    {
        ResetVisuals();

        if (incomingType == goalType)
        {
            // Cùng loại -> Hiện visual ĐÚNG
            if (correctVisual) correctVisual.SetActive(true);
        }
        else
        {
            // Khác loại -> Hiện visual SAI
            if (wrongVisual) wrongVisual.SetActive(true);
        }
    }

    // Hàm gọi khi Player rời khỏi ô này
    public void OnPlayerExit()
    {
        ResetVisuals();
    }

    private void ResetVisuals()
    {
        if (correctVisual) correctVisual.SetActive(false);
        if (wrongVisual) wrongVisual.SetActive(false);
    }
}