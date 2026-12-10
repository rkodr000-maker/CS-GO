using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMotor : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float lookSensitivity = 2f;
    [SerializeField] private float mobileLookSensitivity = 0.12f;
    [SerializeField] private Transform cameraPivot;
    [SerializeField] private float jumpHeight = 1.1f;
    [SerializeField] private float gravity = -20f;

    private CharacterController controller;
    private float pitch;
    private float verticalVelocity;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (cameraPivot == null && Camera.main != null)
            cameraPivot = Camera.main.transform;
    }

    private void Update()
    {
        Look();
        Move();
    }

    private void Look()
    {
        if (cameraPivot == null) return;

        float yaw;
        float mouseY;
        if (MobileInputState.ControlsAvailable)
        {
            Vector2 touchDelta = MobileInputState.ConsumeLookDelta();
            yaw = touchDelta.x * mobileLookSensitivity;
            mouseY = touchDelta.y * mobileLookSensitivity;
        }
        else
        {
            yaw = Input.GetAxis("Mouse X") * lookSensitivity;
            mouseY = Input.GetAxis("Mouse Y") * lookSensitivity;
        }

        transform.Rotate(Vector3.up * yaw);
        pitch = Mathf.Clamp(pitch - mouseY, -80f, 80f);
        cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    private void Move()
    {
        Vector2 moveInput = MobileInputState.ControlsAvailable
            ? MobileInputState.Move
            : new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));

        Vector3 input = Vector3.ClampMagnitude(new Vector3(moveInput.x, 0f, moveInput.y), 1f);
        Vector3 motion = transform.TransformDirection(input) * moveSpeed;

        bool jumpPressed = MobileInputState.ControlsAvailable
            ? MobileInputState.ConsumeJump()
            : Input.GetButtonDown("Jump");

        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;
        if (controller.isGrounded && jumpPressed)
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

        verticalVelocity += gravity * Time.deltaTime;
        motion.y = verticalVelocity;
        controller.Move(motion * Time.deltaTime);
    }
}
