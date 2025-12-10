using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class HeartMovement : MonoBehaviour
{
    [Header("이동 설정")]
    public float speed = 5f;
    public bool canMove = false;
    public bool isFocusMode = false;

    private Heart heart;       // 컨텍스트
    private BattleContext context;    // 캐싱용

    // 이동 관련
    Vector2 input;
    Rigidbody2D _rigidbody;
    ContactFilter2D _filter;
    RaycastHit2D[] _hits = new RaycastHit2D[4];

    public Vector2 Position => _rigidbody ? _rigidbody.position : (Vector2)transform.position;

    public void Init(Heart heart)
    {
        this.heart = heart;
        this.context = heart?.Context;
    }

    void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();

        // 벽 충돌용 필터
        _filter = new ContactFilter2D();
        _filter.useTriggers = true;
        _filter.SetLayerMask(LayerMask.GetMask("Wall"));
    }

    public void InitFromBase(PlayerHeartStatAsset stats)
    {
        heart.baseStats = stats;
        speed = stats ? stats.baseSpeed : speed;
    }

    public void HandleInput()
    {
        if (context != null && context.Input != null && canMove)
        {
            input = context.Input.Move;
            isFocusMode = context.Input.FocusHeld;
        }
        else
        {
            input = Vector2.zero;
            isFocusMode = false;
        }
    }

    public void PhysicsMove()
    {
        if (_rigidbody == null) return;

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
}
