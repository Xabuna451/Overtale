using UnityEngine;

/// <summary>
/// 역할(Role):
///   - 탄 하나의 “이동 전략(Strategy)”을 담당하는 ScriptableObject.
///
/// 책임(Single Responsibility):
///   - Bullet 스폰 시 초기 변경(OnSpawn)
///   - Bullet 프레임별 이동 계산(Tick)
///
/// 규칙(Rules):
///   1) BulletMoveAsset은 순수한 이동 로직만 가진다.
///   2) BulletMoveAsset 내부에서 Bullet의 나머지 시스템(Stage/Wave/Pattern)을 참조하지 않는다.
///   3) BulletMoveAsset의 필드는 SO 설정값이므로 런타임에 수정하지 않는다.
///   4) BulletMoveAsset의 구체 타입을 외부 코드에서 다운캐스팅하지 않는다. (LSP 유지)
///
/// 확장(Extension Points):
///   - 새로운 이동 방식을 만들고 싶으면 BulletMoveAsset을 상속해서 구현.
///   - Emitter/WaveRunner/Bullet 등 기존 시스템을 수정할 필요 없음. (OCP 충족)
///
/// 주의사항(Notes):
///   - Homing/Orbit 등 특수 Move는 공용 필드만 Bullet이 제공해야 한다.
///   - Tick에서 Position/Direction을 반드시 갱신해야 한다.
/// </summary>



//[CreateAssetMenu(fileName = "BulletMoveAsset", menuName = "Scriptable Objects/BulletMoveAsset")]
public abstract class BulletMoveAsset : ScriptableObject
{
    public virtual void OnSpawn(Bullet bullet) { }
    public abstract void Tick(Bullet bullet, float deltaTime);

    public virtual string GetSummary() => string.Empty;

    [Header("총알 회전 옵션")]
    public bool rotateBullet = false;
    public float rotateSpeed = 180f; // 초당 회전 각도

    [Header("호밍(유도) 옵션")]
    public bool homing = false;             // 유도 켤지 여부
    public float homingTurnRateDeg = 180f;  // 1초에 몇 도까지 회전 가능한지
                                            // (값 높을수록 더 급하게 꺾임)

    /// <summary>
    /// homing=true 이고 bullet.target 이 있을 때,
    /// bullet.Direction 을 target 방향으로 조금씩 회전시켜주는 보조 함수.
    /// </summary>
    protected void ApplyHoming(Bullet bullet, float deltaTime)
    {
        if (!homing) return;
        if (bullet.target == null) return;

        Vector2 currentDir = bullet.Direction.normalized;
        if (currentDir.sqrMagnitude < 0.0001f) return;

        Vector2 toTarget = ((Vector2)bullet.target.position - bullet.Position).normalized;
        if (toTarget.sqrMagnitude < 0.0001f) return;

        // 이번 프레임에 허용되는 최대 회전 각도(라디안)
        float maxRadians = homingTurnRateDeg * Mathf.Deg2Rad * deltaTime;

        // Vector3.RotateTowards 를 써서 방향을 서서히 타겟 쪽으로 회전
        Vector3 newDir3 = Vector3.RotateTowards(
            new Vector3(currentDir.x, currentDir.y, 0f),
            new Vector3(toTarget.x, toTarget.y, 0f),
            maxRadians,
            0f);

        bullet.Direction = new Vector2(newDir3.x, newDir3.y).normalized;
    }
}

