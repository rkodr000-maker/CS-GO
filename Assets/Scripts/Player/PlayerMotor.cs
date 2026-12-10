using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMotor : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float lookSensitivity = 2f;
    [SerializeField] private float mobileLookSensitivity = 1f;
    [SerializeField] private Transform cameraPivot;
    [SerializeField] private float jumpHeight = 1.1f;
    [SerializeField] private float gravity = -20f;

    private CharacterController controller;
    private float pitch;
    private float verticalVelocity;
    private MobileTouchControls mobileControls;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        controller.skinWidth = Mathf.Max(controller.skinWidth, 0.08f);
        controller.minMoveDistance = 0f;
        mobileControls = FindObjectOfType<MobileTouchControls>();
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
        Vector2 lookInput = Vector2.zero;
        if (mobileControls != null)
            lookInput += MobileTouchControls.ConsumeLook() * mobileLookSensitivity;
#if ENABLE_LEGACY_INPUT_MANAGER
        lookInput += new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) * lookSensitivity;
#endif
        transform.Rotate(Vector3.up * lookInput.x);
        pitch = Mathf.Clamp(pitch - lookInput.y, -80f, 80f);
        cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    private void Move()
    {
        Vector2 input = Vector2.zero;
#if ENABLE_LEGACY_INPUT_MANAGER
        input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
#endif
        if (mobileControls != null && MobileTouchControls.Move.sqrMagnitude > input.sqrMagnitude)
            input = MobileTouchControls.Move;

        input = Vector2.ClampMagnitude(input, 1f);
        Vector3 motion = transform.TransformDirection(new Vector3(input.x, 0f, input.y)) * moveSpeed;

        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        bool jump = false;
#if ENABLE_LEGACY_INPUT_MANAGER
        jump = Input.GetButtonDown("Jump");
#endif
        if (mobileControls != null)
            jump |= MobileTouchControls.ConsumeJump();

        if (controller.isGrounded && jump)
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

        verticalVelocity += gravity * Time.deltaTime;
        motion.y = verticalVelocity;
        controller.Move(motion * Time.deltaTime);
    }
}
