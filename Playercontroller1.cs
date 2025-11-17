using UnityEngine;

[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(Rigidbody2D))] // Rigidbody2D 필수!
public class Playercontroller1 : MonoBehaviour
{
    // --- 드래그 입력 변수
    private Vector2 dragStartPos;
    private Vector2 dragEndPos;
    private bool isDragging = false;

    // --- 물리 및 이동 변수
    private Rigidbody2D rb;
    private bool isMoving = false; // 이동 시작 여부

    [Header("발사 관련 설정")]
    public float launchPower = 2f;
    public float dragSensitivity = 1f;
    public float maxSpeed = 10f; // 터널링 방지 보조용 최대 속도 제한

    [Header("반사 관련 설정")]
    public int maxBounceCount = 3;
    private int currentBounceCount;

    [Header("목표물")]
    public Transform goal;
    public float goalRadius = 0.5f;

    private float lastBounceTime = 0f;
    private float bounceCooldown = 0.05f; // 50ms 쿨타임

    // --- 초기 위치 저장
    private readonly Vector2 startPosition = new Vector2(-0.01f, -4.6f);

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // Rigidbody2D 설정 (터널링 방지 핵심)
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        // Continuous 모드는 고속 이동 시 터널링을 줄여줍니다.
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        ResetPlayer(); // 초기화 함수를 Start에서 호출
    }

    void Update()
    {
        HandleInput();

        // R키 입력 체크 → 위치 초기화
        if (Input.GetKeyDown(KeyCode.R))
        {
            ResetPlayer();
        }
    }

    void FixedUpdate()
    {
        // isMoving 상태를 rb.velocity로 업데이트
        isMoving = rb.linearVelocity.sqrMagnitude > 0.001f;

        if (!isMoving) return;

        // 속도 제한 (터널링 방지 보조)
        if (rb.linearVelocity.magnitude > maxSpeed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
        }

        CheckGoal(); // 목표물 체크
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // isMoving 상태가 아니면 충돌 처리 무시 (발사 전)
        if (!isMoving) return;

        // 충돌 지점의 법선 벡터 가져오기
        Vector2 normal = collision.contacts[0].normal;

        // Wall 태그 처리
        if (collision.collider.CompareTag("Wall"))
        {
            if (currentBounceCount > 0)
            {
                if (Time.time - lastBounceTime > bounceCooldown)
                {
                    // ⭐ 코드로 반사 강제 구현 ⭐
                    rb.linearVelocity = Vector2.Reflect(rb.linearVelocity, normal);

                    // ⭐ 최소 속도 보정
                    if (rb.linearVelocity.magnitude < 1.0f)
                        rb.linearVelocity = rb.linearVelocity.normalized * 1.0f;

                    currentBounceCount--;
                    lastBounceTime = Time.time; // 마지막 반사 시간 갱신
                }
            }
            else
            {
                StopMovement();
            }
        }
        // InvisibleWall 태그 처리
        else if (collision.collider.CompareTag("InvisibleWall"))
        {
            // InvisibleWall은 '반사 횟수가 0일 때' 멈춤 및 실패
            if (currentBounceCount == 0)
            {
                StopMovement();
                //GameManager.Instance.OnLose();
            }
            else
            {
                // 횟수가 남았으면 충돌 감지 후에도 그냥 통과 (반사 없음)
            }
        }
        // Goal 태그 처리
        else if (collision.collider.CompareTag("Goal"))
        {
            // HealthWithUI2D 컴포넌트를 가져오기
            HealthWithUI2D goalHealth = collision.collider.GetComponent<HealthWithUI2D>();
            if (goalHealth == null)
            {
                Debug.LogError("Goal에 HealthWithUI2D 스크립트가 없음!");
                return;
            }

            // 이미 죽었는지 체크
            if (goalHealth.CurrentHealth <= 0)
            {
                StopMovement();
                GameManager.Instance.OnWin();
                return;
            }

            // 대미지 주기
            goalHealth.TakeDamage(1);

            // 대미지 이후 죽었는지 체크
            if (goalHealth.CurrentHealth <= 0)
            {
                StopMovement();
                GameManager.Instance.OnWin();
            }
            else
            {
                Debug.Log("Goal 피격했지만 아직 살아있음.");
            }
        }
    }


    // 플레이어 초기화 함수
    public void ResetPlayer()
    {
        rb.position = startPosition;
        rb.linearVelocity = Vector2.zero;  // linearVelocity -> velocity
        isMoving = false;
        isDragging = false;
        currentBounceCount = maxBounceCount;
    }

    // 이동 정지 처리
    private void StopMovement()
    {
        rb.linearVelocity = Vector2.zero;  // linearVelocity -> velocity
        isMoving = false;
    }

    private void HandleInput()
    {
        if (isMoving) return;

        if (Input.GetMouseButtonDown(0))
        {
            dragStartPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            isDragging = true;
            currentBounceCount = maxBounceCount;
        }

        if (Input.GetMouseButtonUp(0) && isDragging)
        {
            dragEndPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector2 launchDir = (dragStartPos - dragEndPos).normalized;
            float rawPower = (dragStartPos - dragEndPos).magnitude;

            float finalPower = Mathf.Clamp(rawPower * launchPower * dragSensitivity, 0f, maxSpeed);

            rb.linearVelocity = launchDir * finalPower;  // linearVelocity -> velocity
            isDragging = false;
        }
    }


    private void CheckGoal()
    {
        if (goal == null) return;

        float dist = Vector2.Distance(rb.position, goal.position);
        if (dist < goalRadius && currentBounceCount == 0)
        {
            StopMovement();
            GameManager.Instance.OnWin();
        }
    }
}