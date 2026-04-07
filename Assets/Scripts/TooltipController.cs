using UnityEngine;
using TMPro;

/// <summary>
/// Hiển thị tooltip tên bộ phận (tiếng Việt) khi hover chuột lên GunPart.
/// Gắn script này lên Canvas GameObject.
///
/// Setup trong Unity:
///   Canvas
///   └── TooltipPanel  (Image, anchored BottomLeft)
///       └── TooltipText (TextMeshProUGUI)
/// </summary>
public class TooltipController : MonoBehaviour
{
    [Header("References")]
    public GunPartManager gunPartManager;

    [Tooltip("RectTransform của panel tooltip (Image + Text)")]
    public RectTransform tooltipPanel;

    [Tooltip("TextMeshProUGUI để hiển thị tên bộ phận")]
    public TextMeshProUGUI tooltipText;

    [Header("Cài đặt")]
    [Tooltip("Khoảng cách offset tooltip so với con trỏ chuột (pixels)")]
    public Vector2 tooltipOffset = new Vector2(18f, -18f);

    private Canvas _canvas;

    void Start()
    {
        _canvas = GetComponent<Canvas>();
        if (_canvas == null)
            _canvas = GetComponentInParent<Canvas>();

        if (gunPartManager != null)
        {
            gunPartManager.OnPartHovered   += ShowTooltip;
            gunPartManager.OnPartUnhovered += HideTooltip;
        }
        else
        {
            Debug.LogWarning("[TooltipController] GunPartManager chưa được assign.");
        }

        HideTooltip();
    }

    void OnDestroy()
    {
        if (gunPartManager != null)
        {
            gunPartManager.OnPartHovered   -= ShowTooltip;
            gunPartManager.OnPartUnhovered -= HideTooltip;
        }
    }

    void Update()
    {
        if (tooltipPanel != null && tooltipPanel.gameObject.activeSelf)
            UpdatePosition();
    }

    // ---------------------------------------------------------------
    // Show / Hide
    // ---------------------------------------------------------------

    void ShowTooltip(GunPart part)
    {
        if (tooltipText  != null) tooltipText.text = part.partNameVN;
        if (tooltipPanel != null) tooltipPanel.gameObject.SetActive(true);
        UpdatePosition();
    }

    void HideTooltip()
    {
        if (tooltipPanel != null)
            tooltipPanel.gameObject.SetActive(false);
    }

    // ---------------------------------------------------------------
    // Position clamped to screen edges
    // ---------------------------------------------------------------

    void UpdatePosition()
    {
        if (tooltipPanel == null || _canvas == null) return;

        Vector2 mousePos = Input.mousePosition;

        if (_canvas.renderMode == RenderMode.ScreenSpaceOverlay)
        {
            tooltipPanel.position = mousePos + tooltipOffset;
        }
        else
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _canvas.transform as RectTransform,
                mousePos,
                _canvas.worldCamera,
                out Vector2 localPos
            );
            tooltipPanel.localPosition = localPos + tooltipOffset;
        }

        ClampToScreen();
    }

    void ClampToScreen()
    {
        // Lấy 4 góc của tooltip panel trong world space
        Vector3[] corners = new Vector3[4];
        tooltipPanel.GetWorldCorners(corners);

        // corners: [0]=bottomLeft, [1]=topLeft, [2]=topRight, [3]=bottomRight
        float overRight  = corners[2].x - Screen.width;
        float overTop    = corners[2].y - Screen.height;
        float underBottom = corners[0].y;

        Vector3 pos = tooltipPanel.position;

        if (overRight  > 0) pos.x -= overRight;
        if (overTop    > 0) pos.y -= overTop;
        if (underBottom < 0) pos.y -= underBottom;

        tooltipPanel.position = pos;
    }
}
