using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

public class CameraOrbitControl : MonoBehaviour
{
    public float rotateSpeed = 0.2f;
    public float zoomSpeed = 0.5f;
    public float minDistance = 2f;
    public float maxDistance = 12f;

    private CinemachineOrbitalFollow orbital;

    void Start()
    {
        orbital = GetComponent<CinemachineOrbitalFollow>();
    }

    void Update()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null) return;

        // ROTATE: only while right mouse button is held
        if (mouse.rightButton.isPressed)
        {
            Vector2 delta = mouse.delta.ReadValue();

            orbital.HorizontalAxis.Value += delta.x * rotateSpeed;

            float newVertical = orbital.VerticalAxis.Value - delta.y * rotateSpeed;
            Vector2 range = orbital.VerticalAxis.Range;
            orbital.VerticalAxis.Value = Mathf.Clamp(newVertical, range.x, range.y);
        }

        // ZOOM: scroll wheel changes the distance
        float scroll = mouse.scroll.ReadValue().y;
        if (scroll != 0f)
        {
            orbital.Radius = Mathf.Clamp(orbital.Radius - scroll * zoomSpeed, minDistance, maxDistance);
        }
    }
}