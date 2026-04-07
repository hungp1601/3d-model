using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Xử lý các nút UI: "Tách tất cả" và "Ghép lại".
/// Gắn script này lên bất kỳ GameObject nào trong Canvas.
///
/// Setup trong Unity:
///   Canvas
///   ├── TooltipPanel
///   ├── Button_ExplodeAll  (Text: "Tách tất cả")
///   └── Button_ResetAll    (Text: "Ghép lại")
/// </summary>
public class UIController : MonoBehaviour
{
    [Header("References")]
    public GunPartManager gunPartManager;

    [Header("Buttons")]
    public Button explodeAllButton;
    public Button resetAllButton;

    void Start()
    {
        if (gunPartManager == null)
        {
            Debug.LogWarning("[UIController] GunPartManager chưa được assign.");
            return;
        }

        explodeAllButton?.onClick.AddListener(gunPartManager.ExplodeAll);
        resetAllButton?.onClick.AddListener(gunPartManager.ResetAll);
    }
}
