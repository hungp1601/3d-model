using UnityEngine;

/// <summary>
/// Gắn script này lên từng bộ phận của súng.
/// Mỗi bộ phận sẽ tự lưu vị trí gốc và hỗ trợ hiệu ứng tách rời (explode view).
/// </summary>
[RequireComponent(typeof(Collider))]
public class GunPart : MonoBehaviour
{
    [Header("Thông tin bộ phận")]
    [Tooltip("Tên tiếng Việt hiển thị trong tooltip, ví dụ: Nòng súng")]
    public string partNameVN = "Bộ phận";

    [Header("Cài đặt tách rời (Explode)")]
    [Tooltip("Hướng và khoảng cách tách rời tính theo local space của Gun root")]
    public Vector3 explodedOffset = Vector3.up * 0.3f;

    [Tooltip("Tốc độ animation tách/ghép (higher = nhanh hơn)")]
    public float animationSpeed = 4f;

    // --- private state ---
    private Vector3 _originalLocalPosition;
    private bool    _isExploded  = false;
    private bool    _isAnimating = false;
    private Vector3 _targetPosition;

    public bool IsExploded => _isExploded;

    void Start()
    {
        _originalLocalPosition = transform.localPosition;
        _targetPosition        = _originalLocalPosition;
    }

    void Update()
    {
        if (!_isAnimating) return;

        transform.localPosition = Vector3.Lerp(
            transform.localPosition,
            _targetPosition,
            Time.deltaTime * animationSpeed
        );

        if (Vector3.Distance(transform.localPosition, _targetPosition) < 0.0005f)
        {
            transform.localPosition = _targetPosition;
            _isAnimating = false;
        }
    }

    /// <summary>Đổi trạng thái giữa tách & ghép.</summary>
    public void ToggleExplode()
    {
        _isExploded     = !_isExploded;
        _targetPosition = _isExploded
            ? _originalLocalPosition + explodedOffset
            : _originalLocalPosition;
        _isAnimating = true;
    }

    /// <summary>Buộc tách rời (nếu chưa tách).</summary>
    public void Explode()
    {
        if (_isExploded) return;
        _isExploded     = true;
        _targetPosition = _originalLocalPosition + explodedOffset;
        _isAnimating    = true;
    }

    /// <summary>Buộc ghép lại (nếu đang tách).</summary>
    public void ResetPart()
    {
        if (!_isExploded) return;
        _isExploded     = false;
        _targetPosition = _originalLocalPosition;
        _isAnimating    = true;
    }
}
