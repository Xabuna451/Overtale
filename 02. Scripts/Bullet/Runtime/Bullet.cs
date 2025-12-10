using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// 역할(Role):
///   - 실제 화면에 존재하는 탄 1발.
///
/// 책임:
///   - 위치/방향/속도/수명 관리
///   - BulletMoveAsset에게 이동을 위임
///
/// 규칙:
///   - 이동 로직은 MoveAsset에만 둔다.
///   - Stage/Wave/턴 로직은 참조하지 않는다.
/// </summary>
/// 
public class Bullet : MonoBehaviour
{
    [Header("참조 SO")]
    public BulletStatsAsset stats;

    [Header("풀")]
    public BulletPool OwnerPool;

    [Header("이동 SO")]
    [FormerlySerializedAs("moveProfile")]
    public BulletMoveAsset moveAsset;

    [Header("유도용 타겟(옵션)")]
    public Transform target;

    // 상태값들 (런타임)
    public Vector2 Position
    {
        get => transform.position;
        set => transform.position = value;
    }

    public Vector2 Direction { get; set; }
    public float CurrentSpeed { get; set; }
    public Vector2 StartPos { get; set; }
    public float SpawnTime { get; set; }
    public float lifeTimer;

    void Update()
    {
        float dt = Time.deltaTime;

        // 이동
        moveAsset?.Tick(this, dt);

        // 수명
        TickLifetime(dt);
    }

    public void Init(BulletStatsAsset stats,
                     BulletMoveAsset move,
                     Vector2 dir,
                     Transform targetForMove = null)
    {
        this.stats = stats;
        this.moveAsset = move;
        this.Direction = dir.normalized;
        this.target = targetForMove;

        this.CurrentSpeed = stats ? stats.speed : 0f;
        this.StartPos = Position;
        this.lifeTimer = 0f;

        moveAsset?.OnSpawn(this);
    }

    void TickLifetime(float dt)
    {
        float lifetime = stats ? stats.lifetime : 5f;
        lifeTimer += dt;
        if (lifeTimer >= lifetime)
            Despawn();
    }

    ///<summary>
    /// ==== 충돌 / 소멸 ====
    // Heart와의 피격 판정은 Heart에서 OverlapCircle로 처리하므로
    // 여기서는 Heart에 데미지 주지 않는다.
    //
    // 벽이나 바운더리 처리용으로만 쓰고 싶으면
    // 필요에 따라 아래처럼 태그 체크해서 Despawn만 해도 됨.
    //
    // void OnTriggerEnter2D(Collider2D other)
    // {
    //     if (other.CompareTag("Wall") || other.CompareTag("Bounds"))
    //     {
    //         Despawn();
    //     }
    // }
    ///<summary>

    public void Despawn()
    {
        if (OwnerPool != null)
        {
            OwnerPool.Return(this);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}


