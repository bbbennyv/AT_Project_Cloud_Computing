using UnityEngine;
using UnityEngine.InputSystem;

public class FirstPersonCamera : MonoBehaviour
{
    public Transform Target;
    public float MouseSensitivity = 0.1f;

    private float verticalRotation;
    private float horizontalRotation;

    private void LateUpdate()
    {
        if (Target == null)
            return;

        transform.position = Target.position;

        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        verticalRotation -= mouseDelta.y * MouseSensitivity;
        verticalRotation = Mathf.Clamp(verticalRotation, -70f, 70f);

        horizontalRotation += mouseDelta.x * MouseSensitivity;

        transform.rotation = Quaternion.Euler(verticalRotation, horizontalRotation, 0);
    }
}
