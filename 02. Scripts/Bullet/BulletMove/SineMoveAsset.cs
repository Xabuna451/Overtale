using UnityEngine;

[CreateAssetMenu(menuName = "Bullet/Move/Sine")]
public class SineMoveAsset : BulletMoveAsset
{
    public float baseSpeed = 3f;
    public float amplitude = 0.5f;
    public float frequency = 5f;

    public override void OnSpawn(Bullet bullet)
    {
        bullet.CurrentSpeed = bullet.stats ? bullet.stats.speed : baseSpeed;
        bullet.StartPos = bullet.Position;
        bullet.SpawnTime = Time.time;
    }

    public override void Tick(Bullet bullet, float dt)
    {
        float t = Time.time - bullet.SpawnTime;

        Vector2 forward = bullet.Direction.normalized;
        Vector2 side = new Vector2(-forward.y, forward.x);

        Vector2 offset =
            forward * (bullet.CurrentSpeed * t) +
            side * (Mathf.Sin(t * frequency) * amplitude);

        bullet.Position = bullet.StartPos + offset;
    }
}
