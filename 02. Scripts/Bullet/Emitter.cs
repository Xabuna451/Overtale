using UnityEngine;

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
