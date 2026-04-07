using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Gắn script này lên GameObject gốc của súng (Gun root).
/// Quản lý tất cả GunPart: raycast click/hover, tách tất cả, ghép lại.
/// </summary>
public class GunPartManager : MonoBehaviour
{
    [Header("Danh sách bộ phận")]
    [Tooltip("Để trống để tự động tìm tất cả GunPart trong children")]
    public List<GunPart> parts = new List<GunPart>();

    [Header("Camera")]
    [Tooltip("Để trống để dùng Camera.main")]
    public Camera mainCamera;

    // --- Events dùng bởi TooltipController ---
    public event System.Action<GunPart> OnPartHovered;
    public event System.Action          OnPartUnhovered;

    private GunPart _lastHovered;

    void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        // Tự động thu thập các GunPart trong children nếu chưa assign
        if (parts.Count == 0)
            parts.AddRange(GetComponentsInChildren<GunPart>());
    }

    void Update()
    {
        UpdateHover();

        if (Input.GetMouseButtonDown(0))
            HandleClick();
    }

    // ---------------------------------------------------------------
    // Click & Hover (Raycast)
    // ---------------------------------------------------------------

    void UpdateHover()
    {
        GunPart hitPart = RaycastPart();

        if (hitPart != null)
        {
            if (hitPart != _lastHovered)
            {
                _lastHovered = hitPart;
                OnPartHovered?.Invoke(hitPart);
            }
        }
        else
        {
            if (_lastHovered != null)
            {
                _lastHovered = null;
                OnPartUnhovered?.Invoke();
            }
        }
    }

    void HandleClick()
    {
        GunPart hitPart = RaycastPart();
        hitPart?.ToggleExplode();
    }

    GunPart RaycastPart()
    {
        if (mainCamera == null) return null;

        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            // Kiểm tra cả trên chính object bị hit lẫn parent
            return hit.collider.GetComponentInParent<GunPart>();
        }
        return null;
    }

    // ---------------------------------------------------------------
    // Public API cho UI Buttons
    // ---------------------------------------------------------------

    /// <summary>Tách rời tất cả các bộ phận.</summary>
    public void ExplodeAll()
    {
        foreach (GunPart part in parts)
            part.Explode();
    }

    /// <summary>Ghép lại tất cả các bộ phận.</summary>
    public void ResetAll()
    {
        foreach (GunPart part in parts)
            part.ResetPart();
    }
}
