using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Bullet : MonoBehaviour
{
    [Header("참조 SO")]
    public BulletStatsAsset stats;
    public BulletMoveProfile moveProfile;
    [SerializeField] public BulletPool OwnerPool;

    [Header("유도용 타겟(옵션)")]
    public Transform homingTarget;

    // 상태값
    public Vector2 Position
    {
        get => transform.position;
        set => transform.position = value;
    }

    public Vector2 Direction { get; set; }
    public float CurrentSpeed { get; set; }
    public Vector2 StartPos { get; set; }
    public float SpawnTime { get; set; }

    [Header("탄 지속시간")]
    public float lifeTimer;

    public void Init(BulletStatsAsset stats, BulletMoveProfile moveProfile,
                     Vector2 dir, Transform homingTarget = null)
    {
        this.stats = stats;
        this.moveProfile = moveProfile;
        this.Direction = dir.normalized;
        this.homingTarget = homingTarget;

        StartPos = Position;
        SpawnTime = Time.time;
        lifeTimer = 0f;

        CurrentSpeed = stats ? stats.speed :
                       moveProfile ? moveProfile.baseSpeed : 5f;
    }

    void Update()
    {
        float dt = Time.deltaTime;

        TickMove(dt);
        TickRotation(dt);
        TickLifetime(dt);
    }

    void TickMove(float dt)
    {
        if (moveProfile == null)
        {
            // 기본 직선
            Position += Direction * CurrentSpeed * dt;
            return;
        }

        switch (moveProfile.moveType)
        {
            case BulletMoveType.Straight:
                MoveStraight(dt);
                break;
            case BulletMoveType.Sine:
                MoveSine(dt);
                break;
            case BulletMoveType.Accel:
                MoveAccel(dt);
                break;
            case BulletMoveType.Homing:
                MoveHoming(dt);
                break;
        }
    }

    void TickLifetime(float dt)
    {
        float lifetime = stats ? stats.lifetime : 5f;
        lifeTimer += dt;
        if (lifeTimer >= lifetime)
            Despawn();
    }

    // ==== 타입별 이동 구현 ====

    void MoveStraight(float dt)
    {
        Position += Direction * CurrentSpeed * dt;
    }

    void TickRotation(float dt)
    {
        if (moveProfile.rotateBullet)
        {
            // Z축 기준 회전 (2D 탄막)
            transform.Rotate(0f, 0f, moveProfile.rotateSpeed * dt);
        }
    }

    void MoveSine(float dt)
    {
        float t = Time.time - SpawnTime;

        Vector2 forward = Direction.normalized;
        Vector2 side = new Vector2(-forward.y, forward.x);

        float amp = moveProfile.sineAmplitude;
        float freq = moveProfile.sineFrequency;

        Vector2 offset =
            forward * (CurrentSpeed * t) +
            side * (Mathf.Sin(t * freq) * amp);

        Position = StartPos + offset;
    }

    void MoveAccel(float dt)
    {
        CurrentSpeed += moveProfile.accel * dt;
        Position += Direction * CurrentSpeed * dt;
    }

    void MoveHoming(float dt)
    {
        if (homingTarget == null)
        {
            // 타겟 없으면 그냥 직선
            MoveStraight(dt);
            return;
        }

        Vector2 toTarget = ((Vector2)homingTarget.position - Position).normalized;
        float currentAngle = Mathf.Atan2(Direction.y, Direction.x) * Mathf.Rad2Deg;
        float targetAngle = Mathf.Atan2(toTarget.y, toTarget.x) * Mathf.Rad2Deg;

        float maxDelta = moveProfile.homingTurnSpeed * dt;
        float newAngle = Mathf.MoveTowardsAngle(currentAngle, targetAngle, maxDelta);

        Direction = new Vector2(Mathf.Cos(newAngle * Mathf.Deg2Rad),
                                Mathf.Sin(newAngle * Mathf.Deg2Rad));

        Position += Direction * CurrentSpeed * dt;
    }

    // ==== 충돌 / 소멸 ====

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
