using UnityEngine;
// 새로운 입력 시스템을 사용하기 위해 추가해야 합니다.
using UnityEngine.InputSystem; 

[RequireComponent(typeof(Rigidbody2D))]
public class Owl : MonoBehaviour
{
    [Header("이동 설정")]
    public float moveSpeed = 8f;
    public float jumpForce = 12f;
    public float xBoundary = 8.5f;

    private Rigidbody2D rb;
    private float horizontalInput;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    void Update()
    {
        // 1. 새로운 Input System 방식으로 키 입력 받기
        // Keyboard.current를 통해 A, D 혹은 화살표 키 값을 가져옵니다.
        var keyboard = Keyboard.current;
        if (keyboard != null)
        {
            horizontalInput = 0;
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) horizontalInput = -1;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) horizontalInput = 1;

            // 2. 스페이스바 점프 (누른 순간 한 번만 실행)
            if (keyboard.spaceKey.wasPressedThisFrame)
            {
                Jump();
            }
        }

        // 3. 화면 밖으로 나가지 않도록 제한
        float clampedX = Mathf.Clamp(transform.position.x, -xBoundary, xBoundary);
        transform.position = new Vector2(clampedX, transform.position.y);
    }

    void FixedUpdate()
    {
        // 좌우 이동 물리 처리
        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);
    }

    void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }
}