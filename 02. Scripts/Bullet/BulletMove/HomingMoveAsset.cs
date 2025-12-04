using UnityEngine;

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
        if (!bullet.homingTarget)
        {
            bullet.Position += bullet.Direction.normalized * bullet.CurrentSpeed * dt;
            return;
        }

        Vector2 toTarget = ((Vector2)bullet.homingTarget.position - bullet.Position).normalized;
        float currentAngle = Mathf.Atan2(bullet.Direction.y, bullet.Direction.x) * Mathf.Rad2Deg;
        float targetAngle = Mathf.Atan2(toTarget.y, toTarget.x) * Mathf.Rad2Deg;

        float maxDelta = turnSpeed * dt;
        float newAngle = Mathf.MoveTowardsAngle(currentAngle, targetAngle, maxDelta);

        bullet.Direction = new Vector2(Mathf.Cos(newAngle * Mathf.Deg2Rad),
                                       Mathf.Sin(newAngle * Mathf.Deg2Rad));

        bullet.Position += bullet.Direction.normalized * bullet.CurrentSpeed * dt;
    }
}
