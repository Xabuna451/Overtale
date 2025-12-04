using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Heart : MonoBehaviour
{
    [Header("참조")]
    public SansAnim sans;

    // 내부 변수
    [Header("Player")]
    [Space(20)]
    public int hp = 20;
    public int maxHp = 20;
    public float speed = 5f;
    public bool isFocusMode = false;
    public int AtkDmg = 5;
    public bool canMove;
    SpriteRenderer _spriteRenderer;

    // 이동 관련
    Vector2 input;
    Rigidbody2D _rigidbody;
    ContactFilter2D _filter;
    RaycastHit2D[] _hits = new RaycastHit2D[4];

    /// <summary>
    /// 2025-10-02 플레이어가 모든 입력을 받는 로직
    /// </summary>


    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        // 물리 컴포넌트 세팅
        _rigidbody = GetComponent<Rigidbody2D>();

        // 벽 충돌용 필터
        _filter = new ContactFilter2D();
        _filter.useTriggers = true;                      // 트리거 충돌 방지
        _filter.SetLayerMask(LayerMask.GetMask("Wall")); // 벽 레이어만 충돌
    }
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        var inputMgr = BattleInputManager.Instance;

        if (inputMgr != null && canMove)
        {
            input = inputMgr.Move;
            isFocusMode = inputMgr.FocusHeld;
        }
        else
        {
            input = Vector2.zero;
            isFocusMode = false;
        }

        if (sans == null)
        {
            sans = FindObjectOfType<SansAnim>();
        }
    }

    void FixedUpdate()
    {
        Vector2 moveDir = input;
        float moveDist = Time.fixedDeltaTime * (isFocusMode ? speed / 2 : speed);

        // 벽 충돌 체크
        int hitCount = _rigidbody.Cast(moveDir, _filter, _hits, moveDist);
        if (hitCount == 0)
        {
            _rigidbody.MovePosition(_rigidbody.position + moveDir * moveDist);
        }
        else
        {
            Vector2 n = _hits[0].normal;
            Vector2 slide = moveDir - Vector2.Dot(moveDir, n) * n;  // 슬라이딩 벡터 계산
            _rigidbody.MovePosition(_rigidbody.position + slide.normalized * moveDist);
        }
    }

    private void OnDestroy()
    {
        StopAllCoroutines(); // 코루틴 쓸 때 습관적 작성
    }
    public void Damaged(int dmg)
    {
        StartCoroutine(Hit(dmg));
    }
    IEnumerator Hit(int dmg)
    {
        //Debug.Log($"플레이어 피격 -{dmg}HP");

        sans.FlashEye(1f); // 1초 동안 샌즈 눈 깜박거리기

        hp -= dmg;

        if (hp <= 0)
        {
            Debug.Log("플레이어 디짐");

            // 패배 알리기
            var bm = BattleManager.Instance;
            if (bm != null) bm.OnPlayerDead();

            this.gameObject.SetActive(false);
            yield break;
        }
        // 피격 이펙트
        for (int i = 0; i < 5; i++)
        {
            _spriteRenderer.color = Color.black;
            yield return new WaitForSeconds(0.1f);
            _spriteRenderer.color = Color.white;
            yield return new WaitForSeconds(0.1f);
        }


    }
}