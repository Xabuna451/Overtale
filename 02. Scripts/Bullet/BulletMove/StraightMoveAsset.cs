using UnityEngine;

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
        bullet.Position += bullet.Direction.normalized * bullet.CurrentSpeed * dt;
    }
}
