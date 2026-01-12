using UnityEngine;
using DG.Tweening;
using System.Collections;

public class IcePlayerController_PolarRescue : MonoBehaviour
{
    [Header("=== SETTINGS ===")]
    public PlayerType playerType;
    public float slideSpeedPerCell = 0.15f;
    public Color activeColor = Color.white;
    public Color inactiveColor = Color.gray;

    [Header("=== VISUALS ===")]
    public GameObject activeIndicator;

    [Header("=== SPRING SETTINGS ===")]
    public bool startWithSpring = false;
    public GameObject springVisualModel;

    [Header("=== REFS ===")]
    public Animator animator;
    public Renderer modelRenderer;
    public GameObject deathParticle;

    [HideInInspector] public Vector2Int gridPos;
    [HideInInspector] public bool hasExitedSafely = false;

    private IceGridManager_PolarRescue gridManager;
    private bool isMoving = false;
    private bool isDead = false;
    private bool isControlActive = false;

    private Vector3 originalScale;
    private IceGoal_PolarRescue currentStandingGoal = null;
    private bool hasSpring = false;

    // ✅ SỬA: Lưu cả Vector3 vị trí gốc (Local Position) để tránh cộng dồn
    private Vector3 initialIndicatorLocalPos;
    private Vector3 initialIndicatorScale;

    void Start()
    {
        gridManager = IceGridManager_PolarRescue.Instance;
        originalScale = transform.localScale;

        if (springVisualModel) springVisualModel.SetActive(false);

        if (activeIndicator)
        {
            // ✅ LƯU VỊ TRÍ GỐC VÀ SCALE GỐC
            initialIndicatorScale = activeIndicator.transform.localScale;
            initialIndicatorLocalPos = activeIndicator.transform.localPosition;

            activeIndicator.SetActive(false);
        }

        if (gridManager)
        {
            gridPos = gridManager.WorldToGrid(transform.position);
            transform.position = gridManager.GridToWorld(gridPos);
            // Lúc start coi như đang dừng tại chỗ
            CheckStatusAtCurrentCell(true);
        }

        if (startWithSpring) EquipSpring();
    }

    public void EquipSpring()
    {
        if (hasSpring) return;
        hasSpring = true;
        if (springVisualModel) springVisualModel.SetActive(true);
    }

    public void SetControlActive(bool active)
    {
        if (hasExitedSafely)
        {
            if (activeIndicator) activeIndicator.SetActive(false);
            return;
        }

        isControlActive = active;
        if (modelRenderer) modelRenderer.material.color = active ? activeColor : inactiveColor;

        if (activeIndicator)
        {
            activeIndicator.SetActive(active);
        }
    }

    void Update()
    {
        if (isDead || isMoving || !isControlActive || hasExitedSafely) return;

        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) Move(Vector2Int.up);
        else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow)) Move(Vector2Int.down);
        else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)) Move(Vector2Int.left);
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) Move(Vector2Int.right);
    }

    public void OnMobileInput(Vector2Int direction)
    {
        if (isDead || isMoving || !isControlActive || hasExitedSafely) return;
        Move(direction);
    }

    private void Move(Vector2Int dir)
    {
        if (SoundManager_PolarRescue.Instance != null)
        {
            SoundManager_PolarRescue.Instance.PlayVFXSound(2);
        }
        StartCoroutine(SlideRoutine(dir));
    }

    private IEnumerator SlideRoutine(Vector2Int dir)
    {
        isMoving = true;
        if (animator) animator.SetBool("truot", true);
        RotateToDirection(dir);

        while (true)
        {
            Vector2Int nextPos = gridPos + dir;
            Vector3 nextWorldPos = gridManager.GridToWorld(nextPos);

            bool blockedByWall = gridManager.HasWallBetween(gridPos, nextPos);
            GameObject frontPlayerObj = (!blockedByWall) ? GetPlayerAtPos(nextPos) : null;

            if (blockedByWall || frontPlayerObj != null)
            {
                if (!hasSpring)
                {
                    BumpEffect(dir);
                }
                else
                {
                    Vector2Int backPos = gridPos - dir;
                    bool blockedBackByWall = !gridManager.HasFloor(backPos) || gridManager.HasWallBetween(gridPos, backPos);
                    GameObject backPlayerObj = GetPlayerAtPos(backPos);

                    bool isSandwiched = (blockedBackByWall || backPlayerObj != null) && (frontPlayerObj != null || backPlayerObj != null);

                    if (isSandwiched)
                    {
                        GameObject partner = frontPlayerObj != null ? frontPlayerObj : backPlayerObj;
                        yield return StartCoroutine(FunnyStuckRoutine(dir, partner));
                    }
                    else if (!blockedBackByWall && backPlayerObj == null)
                    {
                        yield return StartCoroutine(SpringBounceRoutine(dir));
                    }
                    else
                    {
                        BumpEffect(dir);
                    }
                }
                break;
            }

            yield return transform.DOMove(nextWorldPos, slideSpeedPerCell).SetEase(Ease.Linear).WaitForCompletion();
            gridPos = nextPos;

            IceSpringItem_PolarRescue item = gridManager.GetSpringAt(gridPos);
            if (item != null)
            {
                if (!hasSpring)
                {
                    item.OnPickedUp();
                    EquipSpring();
                    if (SoundManager_PolarRescue.Instance != null)
                    {
                        SoundManager_PolarRescue.Instance.PlayVFXSound(3);
                    }
                }
                else { item.DiscardEffect(gridManager); }
            }

            // ĐANG TRƯỢT: Không biến hình
            CheckStatusAtCurrentCell(false);

            if (!gridManager.HasFloor(gridPos))
            {
                if (playerType == PlayerType.Type4) StartCoroutine(ExitGridSuccessRoutine(dir));
                else StartCoroutine(DieRoutine(dir));
                yield break;
            }
        }

        if (animator) animator.SetBool("truot", false);
        isMoving = false;

        // ĐÃ DỪNG: Xử lý biến hình
        CheckStatusAtCurrentCell(true);

        gridManager.CheckWinCondition();
    }

    private void CheckStatusAtCurrentCell(bool isStopping)
    {
        IceGoal_PolarRescue goalAtPos = gridManager.GetGoalAt(gridPos);

        if (currentStandingGoal != null && currentStandingGoal != goalAtPos)
        {
            currentStandingGoal.OnPlayerExit();
            currentStandingGoal = null;
        }

        if (goalAtPos != null)
        {
            currentStandingGoal = goalAtPos;
            currentStandingGoal.OnPlayerEnter(playerType);

            if (isStopping)
            {
                // === DỪNG TẠI GOAL ===
                transform.DOKill();
                if (activeIndicator) activeIndicator.transform.DOKill();

                transform.DOScale(Vector3.one * 0.3f, 0.1f).OnComplete(() =>
                {
                    if (activeIndicator)
                    {
                        // ✅ FIX: Dùng toạ độ tuyệt đối (Vị trí gốc + 6 đơn vị UP)
                        // Không dùng phép cộng dồn vào vị trí hiện tại nữa
                        Vector3 targetPos = initialIndicatorLocalPos + Vector3.up * 6f;

                        activeIndicator.transform.DOLocalMove(targetPos, 0.2f);
                        activeIndicator.transform.DOScale(initialIndicatorScale * 4f, 0.2f).SetEase(Ease.OutBack);
                    }
                });
            }
            else
            {
                // Đang trượt qua Goal -> Reset
                ResetVisualsToNormal();
            }
        }
        else
        {
            // Không phải Goal -> Reset
            ResetVisualsToNormal();
        }
    }

    private void ResetVisualsToNormal()
    {
        Vector3 targetScale = originalScale;
        if (targetScale.x <= 0) targetScale = Vector3.one;

        transform.DOScale(targetScale, 0.1f);

        if (activeIndicator)
        {
            // ✅ FIX: Trả về đúng vị trí gốc ban đầu (tuyệt đối)
            activeIndicator.transform.DOLocalMove(initialIndicatorLocalPos, 0.1f);
            activeIndicator.transform.DOScale(initialIndicatorScale, 0.1f);
        }
    }

    private GameObject GetPlayerAtPos(Vector2Int pos)
    {
        Vector3 worldPos = gridManager.GridToWorld(pos);
        Collider[] hits = Physics.OverlapSphere(worldPos, 0.4f);
        foreach (var hit in hits)
        {
            if (hit.CompareTag("Player") && hit.gameObject != gameObject)
            {
                IcePlayerController_PolarRescue p = hit.GetComponent<IcePlayerController_PolarRescue>();
                if (p && !p.hasExitedSafely) return hit.gameObject;
            }
        }
        return null;
    }

    private IEnumerator FunnyStuckRoutine(Vector2Int dir, GameObject otherPlayer)
    {
        Vector3 originalPos = transform.position;
        Vector3 targetBump = originalPos + (Vector3)(Vector2)dir * 0.3f;
        transform.DOShakePosition(0.4f, 0.2f, 20, 90);
        if (otherPlayer != null) otherPlayer.transform.DOShakePosition(0.4f, 0.15f, 10, 90);
        for (int i = 0; i < 3; i++)
        {
            transform.DOMove(targetBump, 0.05f).SetEase(Ease.OutQuad);
            yield return new WaitForSeconds(0.05f);
            transform.DOMove(originalPos, 0.05f);
            yield return new WaitForSeconds(0.05f);
        }
        transform.DOPunchRotation(new Vector3(0, 0, 30), 0.3f);
        yield return new WaitForSeconds(0.3f);
        CheckStatusAtCurrentCell(true);
    }

    private IEnumerator SpringBounceRoutine(Vector2Int currentDir)
    {
        Vector3 originalPos = transform.position;
        Vector3 bumpTarget = originalPos + (Vector3)(Vector2)currentDir * 0.4f;
        yield return transform.DOMove(bumpTarget, 0.1f).SetEase(Ease.OutQuad).WaitForCompletion();
        Vector2Int backPos = gridPos - currentDir;
        Vector3 backWorldPos = gridManager.GridToWorld(backPos);
        yield return transform.DOMove(backWorldPos, 0.3f).SetEase(Ease.OutBack).WaitForCompletion();
        gridPos = backPos;
        CheckStatusAtCurrentCell(true);
    }

    private IEnumerator ExitGridSuccessRoutine(Vector2Int dir)
    {
        hasExitedSafely = true;
        isMoving = false;
        if (activeIndicator) activeIndicator.SetActive(false);
        if (animator) animator.SetBool("truot", false);
        Vector3 exitTarget = transform.position + (Vector3)(Vector2)dir * 2f + Vector3.up * 1f;
        transform.DOMove(exitTarget, 0.5f).SetEase(Ease.OutQuad);
        transform.DOScale(Vector3.zero, 0.5f).SetEase(Ease.InBack);
        yield return new WaitForSeconds(0.5f);
        gameObject.SetActive(false);
        gridManager.CheckWinCondition();
        gridManager.SwitchPlayer();
    }

    private void BumpEffect(Vector2Int dir)
    {
        Vector3 originalPos = transform.position;
        Vector3 targetBump = originalPos + (Vector3)(Vector2)dir * 0.2f;
        transform.DOMove(targetBump, 0.05f).OnComplete(() => { transform.DOMove(originalPos, 0.05f); });
    }

    private IEnumerator DieRoutine(Vector2Int dir)
    {
        isDead = true;
        if (animator) animator.SetTrigger("Die");

        Vector3 targetScale = originalScale;
        if (targetScale.x <= 0) targetScale = Vector3.one;
        transform.DOScale(targetScale, 0.2f);

        Vector3 fallTarget = transform.position + (Vector3)(Vector2)dir * 0.5f + Vector3.down * 5f;
        transform.DOMove(fallTarget, 1f).SetEase(Ease.InQuad);
        transform.DORotate(new Vector3(90, 0, 0), 0.5f);
        yield return new WaitForSeconds(0.8f);
        if (deathParticle) Instantiate(deathParticle, transform.position, Quaternion.identity);
        gameObject.SetActive(false);

        if (gridManager != null)
        {
            gridManager.OnPlayerDied();
        }
    }

    private void RotateToDirection(Vector2Int dir)
    {
        float ang = 0;
        if (dir == Vector2Int.down) ang = 180;
        else if (dir == Vector2Int.left) ang = -90;
        else if (dir == Vector2Int.right) ang = 90;
        transform.DORotate(new Vector3(0, ang, 0), 0.1f);
    }
}