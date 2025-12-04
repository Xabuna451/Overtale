using UnityEngine;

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
    }
}
