using UnityEngine;

/// <summary>
/// 역할(Role):
///   - 플레이어/타겟을 향해 회전하며 이동하는 유도 탄 이동 전략.
///
/// 책임:
///   - currentAngle → targetAngle 보간
///   - 회전 후 직선 이동 수행
///
/// 규칙:
///   - homingTarget은 Bullet에 공용 필드로 제공되며, SO는 직접 참조하지 않는다.
///   - 회전 보간은 반드시 Mathf.MoveTowardsAngle 사용.
///
/// 확장:
///   - 곡선형 유도, 예측샷 유도는 새로운 Move SO 생성.
///
/// 주의:
///   - homingTarget 없으면 직선 이동으로 fallback.
/// </summary>

[CreateAssetMenu(menuName = "Bullet/Move/Homing")]
public class HomingMoveAsset : BulletMoveAsset
{
    public float baseSpeed = 4f;
    public float turnSpeed = 180f;   // deg/sec

    public override void OnSpawn(Bullet bullet)
    {
        bullet.CurrentSpeed = bullet.stats ? bullet.stats.speed : baseSpeed;
    }

    public override void Tick(Bullet bullet, float dt)
    {
        if (rotateBullet)
            bullet.transform.Rotate(Vector3.forward, rotateSpeed * Time.deltaTime);

        if (!bullet.target)
        {
            bullet.Position += bullet.Direction.normalized * bullet.CurrentSpeed * dt;
            return;
        }

        Vector2 toTarget = ((Vector2)bullet.target.position - bullet.Position).normalized;
        float currentAngle = Mathf.Atan2(bullet.Direction.y, bullet.Direction.x) * Mathf.Rad2Deg;
        float targetAngle = Mathf.Atan2(toTarget.y, toTarget.x) * Mathf.Rad2Deg;

        float maxDelta = turnSpeed * dt;
        float newAngle = Mathf.MoveTowardsAngle(currentAngle, targetAngle, maxDelta);

        bullet.Direction = new Vector2(Mathf.Cos(newAngle * Mathf.Deg2Rad),
                                       Mathf.Sin(newAngle * Mathf.Deg2Rad));

        bullet.Position += bullet.Direction.normalized * bullet.CurrentSpeed * dt;
    }

    public override string GetSummary()
    {
        return $"유도 이동 (Speed: {baseSpeed}, Turn: {turnSpeed})";
    }
}
