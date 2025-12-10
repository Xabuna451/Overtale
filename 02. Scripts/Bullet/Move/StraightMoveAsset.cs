using UnityEngine;

/// <summary>
/// 역할(Role):
///   - “직선 이동” 전략을 제공하는 Move SO.
///
/// 책임(Single Responsibility):
///   - 초기 속도 설정
///   - 매 프레임 직선 이동 계산
///
/// 규칙(Rules):
///   - 속도가 BulletStatsAsset.speed 없으면 baseSpeed 사용.
///   - 회전이나 흔들림 등 다른 이동은 담당하지 않는다.
///
/// 확장(Extension Points):
///   - 직선 이동에 추가 기능 넣고 싶으면 별도의 Move SO로 확장.
///
/// 주의사항(Notes):
///   - Tick에서 Direction.normalized 사용 필수.
/// </summary>


[CreateAssetMenu(menuName = "Bullet/Move/Straight")]
public class StraightMoveAsset : BulletMoveAsset
{
    public float baseSpeed = 5f;

    public override void OnSpawn(Bullet bullet)
    {
        // stats에 speed가 있으면 우선, 없으면 baseSpeed 사용
        bullet.CurrentSpeed = bullet.stats ? bullet.stats.speed : baseSpeed;
    }

    public override void Tick(Bullet bullet, float dt)
    {
        if (rotateBullet)
            bullet.transform.Rotate(Vector3.forward, rotateSpeed * Time.deltaTime);

        bullet.Position += bullet.Direction.normalized * bullet.CurrentSpeed * dt;
    }

    public override string GetSummary()
    {
        return $"직선 이동 (Speed: {baseSpeed})";
    }
}
