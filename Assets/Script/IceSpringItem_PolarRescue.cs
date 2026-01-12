using UnityEngine;
using DG.Tweening;

public class IceSpringItem_PolarRescue : MonoBehaviour
{
    void Start()
    {
        if (IceGridManager_PolarRescue.Instance)
        {
            IceGridManager_PolarRescue.Instance.RegisterSpring(this);
        }
    }

    public void OnPickedUp()
    {
        gameObject.SetActive(false);
    }

    // [NEW] Hàm văng lò xo ra ngoài map khi Player không nhặt
    public void DiscardEffect(IceGridManager_PolarRescue grid)
    {
        // Xóa khỏi danh sách quản lý ngay lập tức để không ai nhặt được nữa
        Vector2Int gridPos = grid.WorldToGrid(transform.position);
        
        // Logic tìm mép map gần nhất
        int distLeft = gridPos.x;
        int distRight = grid.width - 1 - gridPos.x;
        int distBot = gridPos.y;
        int distTop = grid.height - 1 - gridPos.y;

        int min = Mathf.Min(distLeft, distRight, distBot, distTop);
        Vector3 flyDir = Vector3.zero;

        if (min == distLeft) flyDir = Vector3.left;
        else if (min == distRight) flyDir = Vector3.right;
        else if (min == distBot) flyDir = Vector3.back; // Trong Unity 3D (x,z) thì back là -z
        else flyDir = Vector3.forward;

        // Tính điểm bay ra ngoài (xa hơn mép map 3 đơn vị)
        Vector3 targetPos = transform.position + flyDir * (min + 3) * grid.cellSize;

        // Hiệu ứng bay xoay vòng và biến mất
        transform.DOMove(targetPos, 0.6f).SetEase(Ease.InBack);
        transform.DORotate(new Vector3(360, 360, 0), 0.6f, RotateMode.FastBeyond360);
        transform.DOScale(Vector3.zero, 0.6f).OnComplete(() => {
            gameObject.SetActive(false);
        });
    }
}