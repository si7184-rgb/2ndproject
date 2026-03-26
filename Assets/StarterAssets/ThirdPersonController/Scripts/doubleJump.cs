using UnityEngine;
using UnityEngine.InputSystem; // 1. 신형 입력 시스템을 사용하겠다고 선언합니다. (새로 추가)

public class doubleJump : MonoBehaviour // 클래스 이름은 파일명과 같아야 합니다.
{
    public float jumpForce = 7f;

    private Rigidbody rb;
    private Animator anim;

    private bool Grounded = true;
    private bool canDoubleJump = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        anim = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        if (anim != null)
        {
            anim.SetBool("Grounded", Grounded);
        }

        // 2. 구형 코드(Input.GetButtonDown)를 지우고, 신형 코드(현재 키보드의 스페이스바가 눌렸는지)로 바꿉니다.
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (Grounded)
            {
                Debug.Log("1단 점프 성공!");
                Jump();
                canDoubleJump = true;
            }
            else if (canDoubleJump)
            {
                Debug.Log("2단 점프 발동!");
                Jump();
                canDoubleJump = false;
            }
        }
    }

    void Jump()
    {
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        Grounded = false;

        if (anim != null)
        {
            anim.SetTrigger("Jump");
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            Grounded = true;
            canDoubleJump = false;
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            Grounded = false;
        }
    }
}