using UnityEngine;

namespace FPSFinal
{
    // [3D 전용] 1인칭 플레이어 — CharacterController(3D) + Perspective Camera
    // WASD: 카메라가 바라보는 3D 공간 기준 전후좌우 이동
    // 마우스 X: 몸통 Y축 회전 / 마우스 Y: 카메라 X축 회전 (위아래 조준)
    // Space: Y축 점프 (중력 적용) / Shift: 달리기 (+alpha)
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        public float walkSpeed = 5f;
        public float runSpeed = 8f;
        public float jumpHeight = 1.2f;
        public float mouseSensitivity = 2f;
        public Transform playerCamera;
        float xRotation = 0f;
        float gravity = -9.81f;
        Vector3 velocity;
        CharacterController controller;

        void Start()
        {
            controller = GetComponent<CharacterController>();
            if (playerCamera == null && Camera.main != null) playerCamera = Camera.main.transform;
            // 카메라는 반드시 Perspective(원근) — 직교(Orthographic) 아님을 명시
            var cam = playerCamera ? playerCamera.GetComponent<Camera>() : Camera.main;
            if (cam) { cam.orthographic = false; cam.fieldOfView = 75f; }
            Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false;
        }

        void Update()
        {
            if (GameManager.Instance != null &&
                (GameManager.Instance.IsGameOver || GameManager.Instance.IsGameClear)) return;
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
            xRotation = Mathf.Clamp(xRotation - mouseY, -85f, 85f);
            if (playerCamera) playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
            transform.Rotate(Vector3.up * mouseX);

            bool grounded = controller.isGrounded;
            if (grounded && velocity.y < 0) velocity.y = -2f;
            float speed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;
            Vector3 move = transform.right * Input.GetAxis("Horizontal")
                         + transform.forward * Input.GetAxis("Vertical");
            controller.Move(move * speed * Time.deltaTime);
            if (Input.GetButtonDown("Jump") && grounded)
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            velocity.y += gravity * Time.deltaTime;
            controller.Move(velocity * Time.deltaTime);
        }
    }
}
