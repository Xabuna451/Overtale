using UnityEngine;

/// <summary>
/// 역할(Role):
///   - 가속(또는 감속) 이동을 담당하는 이동 전략.
///
/// 책임:
///   - 초기 속도 설정
///   - 매 프레임 속도 증가 + 직선 이동
///
/// 규칙:
///   - accel 값은 초당 증가량이며 deltaTime 기반.
///   - 속도 음수는 비권장(후진 이동 위험).
///
/// 확장:
///   - 곡선 가속, 변속 등은 새로운 Move SO로 작성.
///
/// 주의:
///   - BulletStats.speed가 있으면 그 값을 우선한다.
/// </summary>

[CreateAssetMenu(menuName = "Bullet/Move/Accel")]
public class AccelMoveAsset : BulletMoveAsset
{
    public float startSpeed = 2f;
    public float accel = 2f;

    public override void OnSpawn(Bullet bullet)
    {
        bullet.CurrentSpeed = bullet.stats ? bullet.stats.speed : startSpeed;
    }

    public override void Tick(Bullet bullet, float dt)
    {
        bullet.CurrentSpeed += accel * dt;
        bullet.Position += bullet.Direction.normalized * bullet.CurrentSpeed * dt;

        if (rotateBullet)
            bullet.transform.Rotate(Vector3.forward, rotateSpeed * Time.deltaTime);
    }

    public override string GetSummary()
    {
        return $"가속 이동 (Start: {startSpeed}, Accel: {accel})";
    }
}
