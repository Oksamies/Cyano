using UnityEngine;
using UnityEngine.InputSystem;

namespace Cyano.MonoBehaviours
{
    public class CameraController : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float _moveSpeed = 100f;
        [SerializeField] private float _fastMoveMultiplier = 5f;
        [SerializeField] private float _lookSensitivity = 0.5f;
        
        [Header("Limits")]
        [SerializeField] private float _minY = 10f;
        [SerializeField] private float _maxY = 5000f;

        private float _rotationX = 0f;
        private float _rotationY = 0f;

        private void Update()
        {
            HandleLook();
            HandleMovement();
        }

        private void HandleLook()
        {
            // Hold Right Mouse Button to look around
            if (Mouse.current.rightButton.isPressed)
            {
                // Hide cursor
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;

                Vector2 mouseDelta = Mouse.current.delta.ReadValue();
                
                _rotationX += mouseDelta.x * _lookSensitivity;
                _rotationY -= mouseDelta.y * _lookSensitivity;
                _rotationY = Mathf.Clamp(_rotationY, -90f, 90f);

                transform.localRotation = Quaternion.Euler(_rotationY, _rotationX, 0);
            }
            else
            {
                // Show cursor
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }

        private void HandleMovement()
        {
            float speed = _moveSpeed;
            if (Keyboard.current.leftShiftKey.isPressed)
            {
                speed *= _fastMoveMultiplier;
            }

            Vector3 inputDir = Vector3.zero;

            if (Keyboard.current.wKey.isPressed) inputDir += transform.forward;
            if (Keyboard.current.sKey.isPressed) inputDir -= transform.forward;
            if (Keyboard.current.aKey.isPressed) inputDir -= transform.right;
            if (Keyboard.current.dKey.isPressed) inputDir += transform.right;
            if (Keyboard.current.eKey.isPressed) inputDir += Vector3.up; // Up
            if (Keyboard.current.qKey.isPressed) inputDir -= Vector3.up; // Down

            if (inputDir != Vector3.zero)
            {
                transform.position += inputDir.normalized * speed * Time.deltaTime;
            }

            // Clamp Height
            Vector3 pos = transform.position;
            pos.y = Mathf.Clamp(pos.y, _minY, _maxY);
            transform.position = pos;
        }
    }
}
