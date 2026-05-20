using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CircleCollider2D))]
public class CircleResizeHandle : MonoBehaviour
{
    #region Public

    [Header("Constraints")]
    public float m_minRadius = 0.5f;
    public float m_maxRadius = 5f;

    #endregion


    #region Unity API

    void Start()
    {
        m_mainCamera = Camera.main;
        _myCollider = GetComponent<CircleCollider2D>();

     
        _parentShape = GetComponentInParent<CircleShape>();

        if (_parentShape != null)
        {
            UpdatePositionOnBorder(_parentShape.Radius);
        }
    }

    void Update()
    {
        if (Mathf.Approximately(Time.timeScale, 0f) || _parentShape == null) return;

        Mouse mouse = Mouse.current;
        if (mouse == null) return;

        Vector2 mouseScreenPos = mouse.position.ReadValue();
        Vector3 mouseWorldPos = m_mainCamera.ScreenToWorldPoint(mouseScreenPos);
        mouseWorldPos.z = 0f;

        if (mouse.leftButton.wasPressedThisFrame && _myCollider.OverlapPoint(mouseWorldPos))
        {
            _isResizing = true;
        }

        if (mouse.leftButton.wasReleasedThisFrame)
        {
            _isResizing = false;
        }

        if (_isResizing)
        {
      
            float newRadius = Vector2.Distance(_parentShape.transform.position, mouseWorldPos);

            newRadius = Mathf.Clamp(newRadius, m_minRadius, m_maxRadius);

            _parentShape.Radius = newRadius;

            UpdatePositionOnBorder(newRadius);
        }
        else
        {
          
            UpdatePositionOnBorder(_parentShape.Radius);
        }
    }

    #endregion


    #region Main API

    private void UpdatePositionOnBorder(float currentRadius)
    {
        Vector3 localPos = transform.localPosition;
        localPos.x = currentRadius;
        transform.localPosition = localPos;
    }

    #endregion


    #region Private

    private Camera m_mainCamera;
    private CircleCollider2D _myCollider;
    private CircleShape _parentShape;
    private bool _isResizing = false;

    #endregion
}