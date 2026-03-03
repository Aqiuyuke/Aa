using UnityEngine;

/// <summary>
/// 支持虚拟摇杆与按钮的 PlayerController（用于横屏手机）。
/// 把此脚本挂在 Player（带 CharacterController）的对象上，Camera 作为子对象挂到 headTransform。
/// 包含临时的 translate 调试开关和 Jump() 公共方法以便排查跳跃问题。
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerController_Mobile : MonoBehaviour
{
    [Header("移动参数")]
    public float walkSpeed = 2.5f;
    public float runSpeed = 4.5f;
    public float gravity = -9.81f;
    public float jumpHeight = 1.2f;

    [Header("引用")]
    public Transform headTransform; // 摄像机挂点（Player 下的 Camera）
    CharacterController cc;
    Vector3 velocity;

    [Header("UI 输入 (场景实例)")]
    public VirtualJoystick moveJoystick; // 左摇杆（移动）
    public VirtualJoystick lookJoystick; // 右摇杆（视角）
    public UIButton runButton; // 可选：奔跑按钮（按住）
    public UIButton jumpButton; // 可选：跳跃按钮（单击）
    public UIButton interactButton; // 可选：交互按钮

    [Header("视角")]
    float cameraPitch = 0f;
    public float lookSensitivity = 2f;
    public float maxPitch = 70f;

    [Header("调试开关")]
    [Tooltip("开启后用 transform.Translate 替代 CharacterController.Move（仅用于排查 CharacterController 问题）。运行时可开关。")]
    public bool useTranslateForDebug = false;
    [Tooltip("是否打印详细调试信息（会大量输出）")]
    public bool debugLogs = false;

    bool IsRunning => runButton ? runButton.IsPressed : false;

    void Awake()
    {
        cc = GetComponent<CharacterController>();
        if (!headTransform && Camera.main) headTransform = Camera.main.transform;
    }

    void Update()
    {
        // --- 读取输入 ---
        Vector2 moveInput = moveJoystick ? moveJoystick.Direction : new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
        Vector2 lookInput = lookJoystick ? lookJoystick.Direction : new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));

        // --- 方向计算（相对于摄像机朝向） ---
        if (headTransform == null)
        {
            if (Camera.main) headTransform = Camera.main.transform;
            else
            {
                if (debugLogs) Debug.LogWarning("PlayerController_Mobile: headTransform 未设置且没有 MainCamera。");
                return;
            }
        }

        Vector3 forward = Vector3.ProjectOnPlane(headTransform.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(headTransform.right, Vector3.up).normalized;
        Vector3 desiredMove = (forward * moveInput.y + right * moveInput.x);

        float speed = IsRunning ? runSpeed : walkSpeed;

        if (debugLogs)
        {
            Debug.Log($"[Player] moveInput={moveInput} desiredMove.magnitude={desiredMove.magnitude:F3} speed={speed} isRunning={IsRunning}");
        }

        // --- 移动（CharacterController 或 临时 Translate） ---
        if (useTranslateForDebug)
        {
            // 临时直接移动（仅用于调试，不处理碰撞/坡度）
            transform.Translate(desiredMove * (speed * Time.deltaTime), Space.World);
            if (debugLogs) Debug.Log($"Translate applied. New pos: {transform.position}");
        }
        else
        {
            if (cc == null) cc = GetComponent<CharacterController>();
            if (cc != null)
            {
                // 通过 CharacterController 移动水平分量（不包含垂直）
                Vector3 horizontalMove = desiredMove * speed * Time.deltaTime;
                cc.Move(horizontalMove);
            }
            else
            {
                if (debugLogs) Debug.LogWarning("CharacterController 丢失，无法使用 cc.Move()");
            }
        }

        // --- 重力与跳跃 ---
        if (cc == null) cc = GetComponent<CharacterController>();

        // 确保 velocity 在垂直方向累加重力
        if (cc != null && cc.isGrounded && velocity.y < 0) velocity.y = -2f;

        // 跳跃检测：优先使用 UI 的按钮状态（WasPressedThisFrame）
        bool jumpRequested = false;
        if (jumpButton != null)
        {
            // WasPressedThisFrame 在 LateUpdate 被重置为 false，因此 Update 中读取应能捕获到一帧点击
            jumpRequested = jumpButton.WasPressedThisFrame;
        }
        else
        {
            // 回退到键盘空格（便于在编辑器中测试）
            jumpRequested = Input.GetButtonDown("Jump");
        }

        if (jumpRequested)
        {
            if (cc != null)
            {
                if (cc.isGrounded)
                {
                    velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
                    if (debugLogs) Debug.Log($"Jump triggered. velocity.y={velocity.y}");
                }
                else
                {
                    if (debugLogs) Debug.Log("Jump requested but not grounded.");
                }
            }
            else
            {
                // 如果没有 CharacterController，直接尝试改变 transform（调试用）
                transform.position += Vector3.up * (jumpHeight * 0.5f);
                if (debugLogs) Debug.Log("Jump (fallback) applied via transform.position change.");
            }
        }

        // 应用重力
        velocity.y += gravity * Time.deltaTime;
        if (!useTranslateForDebug && cc != null)
        {
            cc.Move(velocity * Time.deltaTime);
        }
        else if (useTranslateForDebug)
        {
            // 如果使用 Translate 调试，手动移动高度以便看到跳跃效果（仅调试）
            transform.Translate(Vector3.up * velocity.y * Time.deltaTime, Space.World);
        }

        // --- 视角控制 ---
        cameraPitch -= lookInput.y * lookSensitivity;
        cameraPitch = Mathf.Clamp(cameraPitch, -maxPitch, maxPitch);
        if (headTransform != null) headTransform.localEulerAngles = new Vector3(cameraPitch, 0, 0);
        transform.Rotate(Vector3.up, lookInput.x * lookSensitivity);
    }

    /// <summary>
    /// 公开方法，方便使用 Unity Button 的 OnClick 直接调用以排查 UIButton 时序问题。
    /// 在 Inspector 的 Button -> On Click() 下添加 Player 对象并选择 PlayerController_Mobile -> Jump()
    /// </summary>
    public void Jump()
    {
        if (cc == null) cc = GetComponent<CharacterController>();
        if (cc != null)
        {
            if (cc.isGrounded)
            {
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
                if (debugLogs) Debug.Log("Jump() called -> jumped, velocity.y=" + velocity.y);
            }
            else
            {
                if (debugLogs) Debug.Log("Jump() called but not grounded");
            }
        }
        else
        {
            transform.position += Vector3.up * (jumpHeight * 0.5f);
            if (debugLogs) Debug.Log("Jump() fallback applied via transform.position.");
        }
    }
}