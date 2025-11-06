using UnityEngine;
using UnityEngine.InputSystem;

public class CameraMouseControl : MonoBehaviour
{
    [Header("Sensitivity Settings")]
    public float sensitivityX;
    public float sensitivityY;

    private float xRotation;
    private float yRotation;
    private Vector2 lookInput;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        float mouseX = lookInput.x * Time.deltaTime * sensitivityX;
        float mouseY = lookInput.y * Time.deltaTime * sensitivityY;

        yRotation += mouseX;
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        transform.rotation = Quaternion.Euler(xRotation, yRotation, 0);
    }

    // called automatically when the PlayerInput "Look" action triggers
    private void OnLook(InputValue value)
    {
        lookInput = value.Get<Vector2>();
    }
}
