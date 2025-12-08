using UnityEngine;

/// <summary>
/// 역할(Role):
///   - 패턴/스탯/이동 SO 조합으로 탄을 발사하는 공장.
///
/// 책임:
///   - Pattern.GetDirections 호출
///   - Bullet 프리팹 인스턴스 생성 + Init 호출
///
/// 규칙:
///   - 언제/얼마나 자주 쏠지는 WaveRunner가 결정.
///   - Turn/Stage 로직은 참조하지 않는다.
/// </summary>


public class Emitter : MonoBehaviour
{
    [Header("참조")]
    public Transform firePoint;
    public Transform player;          // aimAtPlayer용

    [Header("풀 참조")]
    public BulletPool bulletPool;

    void Start()
    {
        if (!player)
            player = GameObject.FindGameObjectWithTag("Heart")?.transform;
        if (!firePoint)
            firePoint = this.transform;
    }

    public void Fire(
        BulletPatternAsset pattern,
        BulletStatsAsset stats,
        BulletMoveAsset moveAsset,
        Transform targetForMove = null)   // Homing/Orbit용
    {
        if (!pattern || !stats || bulletPool == null)
            return;

        Vector2 origin = firePoint ? (Vector2)firePoint.position
                                   : (Vector2)transform.position;

        var dirs = pattern.GetDirections(origin, player);

        foreach (var dir in dirs)
        {
            var bullet = bulletPool.GetBullet();
            bullet.Position = origin;
            bullet.transform.rotation = Quaternion.identity;

            // targetForMove는 Homing/Orbit 등에서 중심/타겟으로 씀
            bullet.Init(stats, moveAsset, dir, targetForMove);
        }
    }
}
