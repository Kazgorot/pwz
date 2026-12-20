using UnityEngine;

namespace PvzPrototype
{
    [RequireComponent(typeof(CharacterController))]
    public class FirstPersonController : MonoBehaviour
    {
        [SerializeField] float moveSpeed = 3f;
        [SerializeField] float mouseSensitivity = 2f;
        [SerializeField] float gravity = -9.81f;
        [SerializeField] Transform cameraTransform;

        CharacterController controller;
        float verticalRotation;
        float verticalVelocity;

        public Transform CameraTransform
        {
            get => cameraTransform;
            set => cameraTransform = value;
        }

        void Awake()
        {
            controller = GetComponent<CharacterController>();
            if (cameraTransform == null && Camera.main != null)
                cameraTransform = Camera.main.transform;

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        void Update()
        {
            if (cameraTransform != null && Cursor.lockState == CursorLockMode.Locked)
            {
                float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
                float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

                verticalRotation -= mouseY;
                verticalRotation = Mathf.Clamp(verticalRotation, -85f, 85f);

                transform.Rotate(Vector3.up * mouseX);
                cameraTransform.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);
            }

            float horizontal = Input.GetAxis("Horizontal");
            float vertical = Input.GetAxis("Vertical");
            Vector3 move = transform.right * horizontal + transform.forward * vertical;
            move = Vector3.ClampMagnitude(move, 1f) * moveSpeed;

            if (controller.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2f;

            verticalVelocity += gravity * Time.deltaTime;
            controller.Move((move + Vector3.up * verticalVelocity) * Time.deltaTime);
        }
    }
}
