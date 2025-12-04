using UnityEngine;

public class Emitter : MonoBehaviour
{
    [Header("참조")]
    public Transform firePoint;
    public Transform player;          // aimAtPlayer용

    [Header("풀 참조")]
    public BulletPool bulletPool;

    [Header("탄 프리팹")]
    public GameObject bulletPrefab;   // Bullet 컴포넌트 포함된 프리팹


    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Heart").transform;
    }
    public void Fire(BulletPatternAsset pattern,
                     BulletStatsAsset stats,
                     BulletMoveProfile moveProfile)
    {
        if (!pattern || !stats || !moveProfile || !bulletPrefab)
            return;

        Vector2 origin = firePoint ? (Vector2)firePoint.position
                                   : (Vector2)transform.position;

        var dirs = pattern.GetDirections(origin, player);

        foreach (var dir in dirs)
        {
            var bullet = bulletPool.GetBullet();
            bullet.Position = origin;
            bullet.transform.rotation = Quaternion.identity;

            bullet.Init(stats, moveProfile, dir,
                        moveProfile.moveType == BulletMoveType.Homing ? player : null);
        }
    }
}
