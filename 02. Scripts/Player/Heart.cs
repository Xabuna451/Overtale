using UnityEngine;

public class Heart : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] private BattleContext battleContext;
    [Header("역참조")]
    public SansAnim sans;

    [Header("피격 판정")]
    [SerializeField] private LayerMask bulletLayer = -1;   // Bullet 레이어만 선택
    [SerializeField] private float hitRadius = 0.45f;
    [SerializeField] private Transform hitCheckCenter;

    [Header("무적 / 깜빡임")]
    [SerializeField] private float invincibleDuration = 1.0f;  // 무적 시간
    [SerializeField] private float flashInterval = 0.1f;       // 깜빡임 간격

    // 내부 상태
    private Collider2D[] hitBuffer = new Collider2D[64];

    private bool isInvincible = false;
    private float invincibilityTimer = 0f;
    private float flashTimer = 0f;

    [Header("Player")]
    [Space(20)]
    public int hp = 20;
    public int maxHp = 20;
    public float speed = 5f;
    public bool isFocusMode = false;
    public int AtkDmg = 5;         // 적 때릴 때만 사용
    public bool canMove;

    SpriteRenderer _spriteRenderer;

    // 이동 관련
    Vector2 input;
    Rigidbody2D _rigidbody;
    ContactFilter2D _filter;
    RaycastHit2D[] _hits = new RaycastHit2D[4];

    void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _rigidbody = GetComponent<Rigidbody2D>();

        // 벽 충돌용 필터
        _filter = new ContactFilter2D();
        _filter.useTriggers = true;
        _filter.SetLayerMask(LayerMask.GetMask("Wall"));

        if (!battleContext) battleContext = FindFirstObjectByType<BattleContext>();
    }

    void Update()
    {
        // 입력 처리
        if (battleContext != null && battleContext.Input != null && canMove)
        {
            input = battleContext.Input.Move;
            isFocusMode = battleContext.Input.FocusHeld;
        }
        else
        {
            input = Vector2.zero;
            isFocusMode = false;
        }

        // 피격 판정
        CheckHit();

        // 무적/깜빡임 업데이트
        UpdateInvincibility();

        OnDrawGizmosSelected();
    }

    void FixedUpdate()
    {
        Vector2 moveDir = input;
        float moveDist = Time.fixedDeltaTime * (isFocusMode ? speed / 2f : speed);

        int hitCount = _rigidbody.Cast(moveDir, _filter, _hits, moveDist);
        if (hitCount == 0)
        {
            _rigidbody.MovePosition(_rigidbody.position + moveDir * moveDist);
        }
        else
        {
            Vector2 n = _hits[0].normal;
            Vector2 slide = moveDir - Vector2.Dot(moveDir, n) * n;
            _rigidbody.MovePosition(_rigidbody.position + slide.normalized * moveDist);
        }
    }

    void OnDestroy()
    {
        StopAllCoroutines();
    }

    // ============================ 피격 / 무적 ============================

    public void Damaged(int dmg)
    {
        if (isInvincible || hp <= 0) return;

        hp -= dmg;

        if (hp <= 0)
        {
            hp = 0;
            Debug.Log("플레이어 디짐");

            if (battleContext != null && battleContext.Battle != null)
                battleContext.Battle.OnPlayerDead();

            gameObject.SetActive(false);
            return;
        }

        // 무적 시작
        isInvincible = true;
        invincibilityTimer = invincibleDuration;
        flashTimer = 0f;

        // 첫 프레임 색상
        if (_spriteRenderer != null)
            _spriteRenderer.color = Color.black;

        if (sans != null)
            sans.FlashEye(1f);
    }

    [System.Obsolete]
    private void CheckHit()
    {
        if (isInvincible || hp <= 0) return;

        Vector2 center = hitCheckCenter
            ? (Vector2)hitCheckCenter.position
            : (Vector2)transform.position;

        int count = Physics2D.OverlapCircleNonAlloc(center, hitRadius, hitBuffer, bulletLayer);
        if (count <= 0) return;

        int maxDamage = 0;

        // 1) 이번 프레임에 닿은 탄들 중 "최대 데미지" 한 번만 적용
        for (int i = 0; i < count; i++)
        {
            var bullet = hitBuffer[i] ? hitBuffer[i].GetComponent<Bullet>() : null;
            if (bullet == null) continue;

            int dmg = (bullet.stats != null) ? bullet.stats.damage : 1;
            if (dmg > maxDamage) maxDamage = dmg;
        }

        if (maxDamage > 0)
        {
            Damaged(maxDamage);
        }

        // 2) 맞은 탄들 전부 제거(풀 반환)
        for (int i = 0; i < count; i++)
        {
            var bullet = hitBuffer[i] ? hitBuffer[i].GetComponent<Bullet>() : null;
            if (bullet != null)
            {
                bullet.Despawn();
            }

            hitBuffer[i] = null;
        }
    }

    void UpdateInvincibility()
    {
        if (!isInvincible) return;

        float dt = Time.deltaTime;
        invincibilityTimer -= dt;
        flashTimer += dt;

        // 깜빡임
        if (_spriteRenderer != null && flashInterval > 0f)
        {
            while (flashTimer >= flashInterval)
            {
                flashTimer -= flashInterval;

                _spriteRenderer.color =
                    (_spriteRenderer.color == Color.white) ? Color.black : Color.white;
            }
        }

        if (invincibilityTimer <= 0f)
        {
            isInvincible = false;
            invincibilityTimer = 0f;
            flashTimer = 0f;

            if (_spriteRenderer != null)
                _spriteRenderer.color = Color.white;
        }
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        if (hitCheckCenter)
        {
            Gizmos.color = new Color(1, 0, 0, 0.3f);
            Gizmos.DrawSphere(hitCheckCenter.position, hitRadius);
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(hitCheckCenter.position, hitRadius);
        }
    }
#endif
}
