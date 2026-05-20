using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CircleShape))]
[RequireComponent(typeof(CircleCollider2D))]
public class CircleController : MonoBehaviour
{
    [Header("Size Settings")]
    public float minRadius = 0.5f;
    public float maxRadius = 5f;
    public float resizeSpeed = 0.05f;

    private CircleShape _circleShape;
    private CircleCollider2D _collider;
    private Camera _mainCamera;

    private bool _isDragging = false;
    private Vector3 _offset;

    void Start()
    {
        _mainCamera = Camera.main;
        _circleShape = GetComponent<CircleShape>();
        _collider = GetComponent<CircleCollider2D>();
    }

    void Update()
    {
        if (Mathf.Approximately(Time.timeScale, 0f)) return;

        Mouse mouse = Mouse.current;
        if (mouse == null) return;

        Vector2 mouseScreenPos = mouse.position.ReadValue();
        Vector3 mouseWorldPos = _mainCamera.ScreenToWorldPoint(mouseScreenPos);
        mouseWorldPos.z = 0f;

        if (mouse.leftButton.wasPressedThisFrame)
        {

            if (_collider.OverlapPoint(mouseWorldPos))
            {
                _isDragging = true;
                _offset = transform.position - mouseWorldPos;
            }
        }

        if (mouse.leftButton.wasReleasedThisFrame)
        {
            _isDragging = false;
        }

        if (_isDragging)
        {
            transform.position = mouseWorldPos + _offset;
        }

        if (_isDragging || _collider.OverlapPoint(mouseWorldPos))
        {
            float scrollInput = mouse.scroll.ReadValue().y;

            if (Mathf.Abs(scrollInput) > 0.01f)
            {

                float scrollDirection = Mathf.Sign(scrollInput);

                float newRadius = _circleShape.Radius + (scrollDirection * resizeSpeed);
                newRadius = Mathf.Clamp(newRadius, minRadius, maxRadius);

                _circleShape.Radius = newRadius;
            }
        }
    }
}
