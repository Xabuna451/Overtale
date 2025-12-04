using UnityEngine;
using UnityEngine.Serialization;

[RequireComponent(typeof(Collider2D))]
public class Bullet : MonoBehaviour
{
    [Header("참조 SO")]
    public BulletStatsAsset stats;
    [Header("풀")]
    public BulletPool OwnerPool;
    [Header("이동 SO")]
    [FormerlySerializedAs("moveProfile")] public BulletMoveAsset moveAsset;

    [Header("유도용 타겟(옵션)")]
    public Transform homingTarget;

    // 상태값들 (기존 그대로)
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

        // 이동은 무조건 SO에 위임
        if (moveAsset != null)
            moveAsset.Tick(this, dt);

        TickLifetime(dt);
    }

    public void Init(BulletStatsAsset stats,
                     BulletMoveAsset moveAsset,
                     Vector2 dir,
                     Transform homingTarget = null)
    {
        this.stats = stats;
        this.moveAsset = moveAsset;
        this.Direction = dir.normalized;
        this.homingTarget = homingTarget;

        StartPos = Position;
        SpawnTime = Time.time;
        lifeTimer = 0f;

        // 이동 SO 초기화
        if (this.moveAsset != null)
            this.moveAsset.OnSpawn(this);
    }

    void TickLifetime(float dt)
    {
        float lifetime = stats ? stats.lifetime : 5f;
        lifeTimer += dt;
        if (lifeTimer >= lifetime)
            Despawn();
    }

    // 충돌/Despawn 부분은 기존 코드 그대로 유지// ==== 충돌 / 소멸 ====

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Heart")
        {
            // TODO: Player 태그 체크 → 데미지 적용
            var heart = other.GetComponent<Heart>();
            if (heart != null) heart.Damaged(stats.damage);

            Despawn();
        }
    }

    void Despawn()
    {
        if (OwnerPool != null)
        {
            // 풀
            OwnerPool.Return(this);
        }
        else
        {
            // 풀 없이 단독으로 쓸 수도 있으니 fallback
            Destroy(gameObject);
        }
    }

}

