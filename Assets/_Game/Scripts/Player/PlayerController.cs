using UnityEngine;

/// <summary>
/// FPSプレイヤーの移動・視点操作を管理するコンポーネント
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("移動設定")]
    [SerializeField] private float walkSpeed = 3.0f;   // 歩き速度
    [SerializeField] private float runSpeed  = 6.0f;   // 走り速度

    [Header("視点設定")]
    [SerializeField] private float mouseSensitivity = 2.0f; // マウス感度
    [SerializeField] private float maxLookAngle     = 80.0f; // 見上げ/見下ろしの限界角度

    // 内部参照
    private Rigidbody _rb;
    private Camera    _camera;
    private float     _verticalRotation = 0f; // カメラの上下角度

    // ------------------------------
    // Unity ライフサイクル
    // ------------------------------

    private void Awake()
    {
        _rb     = GetComponent<Rigidbody>();
        _camera = GetComponentInChildren<Camera>();

        // カーソルをゲーム画面に固定・非表示
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible   = false;
    }

    private void Update()
    {
        HandleMouseLook(); // 視点操作はUpdateで（入力の滑らかさ優先）
    }

    private void FixedUpdate()
    {
        HandleMovement(); // 物理移動はFixedUpdateで（Rigidbody操作のため）
    }

    // ------------------------------
    // 移動処理
    // ------------------------------

    private void HandleMovement()
    {
        // WASD入力取得
        float h = Input.GetAxisRaw("Horizontal"); // A/D
        float v = Input.GetAxisRaw("Vertical");   // W/S

        // プレイヤーの向いている方向を基準に移動方向を計算
        Vector3 moveDir = (transform.forward * v + transform.right * h).normalized;

        // Shiftキーで走り切替
        float speed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;

        // Rigidbodyで移動（Y軸速度は重力のため維持）
        Vector3 velocity = moveDir * speed;
        velocity.y = _rb.linearVelocity.y;
        _rb.linearVelocity = velocity;
    }

    // ------------------------------
    // 視点操作処理
    // ------------------------------

    private void HandleMouseLook()
    {
        // マウスの移動量取得
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        // 左右：プレイヤー本体をY軸回転
        transform.Rotate(0f, mouseX, 0f);

        // 上下：カメラのみX軸回転（首振り）
        _verticalRotation -= mouseY;
        _verticalRotation  = Mathf.Clamp(_verticalRotation, -maxLookAngle, maxLookAngle);
        _camera.transform.localRotation = Quaternion.Euler(_verticalRotation, 0f, 0f);
    }
}