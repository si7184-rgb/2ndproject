using UnityEngine;

public class Coin : MonoBehaviour
{
    [Header("점수 설정")]
    public int scoreValue = 10;

    [Header("이동 설정")]
    public float speed = 2f;                // 코인의 이동 속도
    public float changeDirTime = 2f;        // 방향을 바꾸는 시간 (2초마다)
    public float maxDistance = 5f;          // 처음 위치에서 벗어날 수 있는 최대 거리

    private Vector3 startPos;               // 코인이 처음 생성된 위치 기억
    private Vector3 moveDirection;          // 현재 이동 중인 방향
    private float timer = 0f;               // 시간 측정용 타이머

    void Start()
    {
        // 게임이 시작될 때 현재 위치를 기억하고, 첫 무작위 방향을 정합니다.
        startPos = transform.position;
        PickRandomDirection();
    }

    void Update()
    {
        // 1. 타이머를 계속 증가시킵니다.
        timer += Time.deltaTime;

        // 2. 설정한 시간(changeDirTime)이 지나면 방향을 바꿉니다.
        if (timer >= changeDirTime)
        {
            PickRandomDirection();
            timer = 0f; // 타이머 초기화
        }

        // 3. 코인을 moveDirection 방향으로 이동시킵니다.
        transform.Translate(moveDirection * speed * Time.deltaTime, Space.World);

        // 4. 처음 위치에서 너무 멀어지면, 다시 시작 위치를 향해 돌아가게 만듭니다.
        if (Vector3.Distance(startPos, transform.position) >= maxDistance)
        {
            // 시작 위치를 향하는 방향으로 강제 전환
            moveDirection = (startPos - transform.position).normalized;
            timer = 0f; // 돌아가는 동안 방향이 안 바뀌게 타이머 초기화
        }
    }

    // X, Z 축(평면) 기준으로 무작위 방향을 고르는 함수입니다.
    void PickRandomDirection()
    {
        float randomX = Random.Range(-1f, 1f);
        float randomZ = Random.Range(-1f, 1f);

        // 공중으로 날아가거나 땅을 파고들지 않도록 Y축은 0으로 고정합니다.
        moveDirection = new Vector3(randomX, 0f, randomZ).normalized;
    }

    private void OnTriggerEnter(Collider other)
    {
        // [추가된 부분] 만약 부딪힌 물체가 "Wall" (벽) 이라면?
        if (other.CompareTag("Wall"))
        {
            // 이동 방향을 정반대로 뒤집고 타이머를 초기화합니다.
            moveDirection = -moveDirection;
            timer = 0f;
        }

        // [기존 부분] 플레이어와 부딪혔을 때 (점수 획득 및 서버 전송)
        if (other.CompareTag("Player"))
        {
            BackendManager.Instance.currentScore += scoreValue;
            Debug.Log("현재 점수: " + BackendManager.Instance.currentScore);

            BackendManager.Instance.UpdateScoreUI();

            Destroy(gameObject);
        }
    }
}