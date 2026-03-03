using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float walkSpeed = 2.5f;
    public float runSpeed = 4.5f;
    public float gravity = -9.81f;
    public float jumpHeight = 1.2f;

    public Transform cameraTransform;
    CharacterController cc;
    Vector3 velocity;
    bool isGrounded => cc.isGrounded;

    // Input provider (from UI joystick)
    public VirtualJoystick moveJoystick;
    public VirtualJoystick lookJoystick;

    float cameraPitch = 0f;
    public float lookSensitivity = 2f;
    public float maxPitch = 70f;

    void Awake()
    {
        cc = GetComponent<CharacterController>();
        if (!cameraTransform) cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        Vector2 moveInput = moveJoystick ? moveJoystick.Direction : new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
        Vector2 lookInput = lookJoystick ? lookJoystick.Direction : new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));

        Vector3 forward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized;
        Vector3 desiredMove = (forward * moveInput.y + right * moveInput.x);
        bool running = Input.GetKey(KeyCode.LeftShift);
        float speed = running ? runSpeed : walkSpeed;

        cc.Move(desiredMove * (speed * Time.deltaTime));

        if (isGrounded && velocity.y < 0) velocity.y = -2f;
        if (Input.GetButtonDown("Jump") && isGrounded) velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        velocity.y += gravity * Time.deltaTime;
        cc.Move(velocity * Time.deltaTime);

        cameraPitch -= lookInput.y * lookSensitivity;
        cameraPitch = Mathf.Clamp(cameraPitch, -maxPitch, maxPitch);
        cameraTransform.localEulerAngles = new Vector3(cameraPitch, 0, 0);
        transform.Rotate(Vector3.up, lookInput.x * lookSensitivity);
    }
}