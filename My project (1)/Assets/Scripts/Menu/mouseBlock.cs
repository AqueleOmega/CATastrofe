using UnityEngine;
using UnityEngine.InputSystem;

public class mouseBlock : MonoBehaviour
{
    private void OnEnable()
    {
        InputSystem.onActionChange += OnActionChange;
    }

    private void OnDisable()
    {
        InputSystem.onActionChange -= OnActionChange;
    }

    private void OnActionChange(object obj, InputActionChange change)
    {
        if (change == InputActionChange.ActionPerformed)
        {
            var inputAction = (InputAction)obj;

            if (inputAction.activeControl.device is Gamepad)
            {
                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.Locked;
            }
            else if (inputAction.activeControl.device is Mouse || inputAction.activeControl.device is Keyboard)
            {
                // Mouse ou teclado detectado: libera o mouse
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
            }
        }
    }
}


