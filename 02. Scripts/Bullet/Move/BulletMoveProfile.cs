// using UnityEngine;

// [CreateAssetMenu(menuName = "Bullet/MoveProfile")]
// public class BulletMoveProfile : BulletMoveAsset
// {
//     [Header("타입 선택")]
//     public BulletMoveType moveType = BulletMoveType.Straight;

//     [Header("공통 기본 속도(Stats 없을 때 fallback)")]
//     public float baseSpeed = 5f;

//     [Header("총알 회전 옵션")]
//     public bool rotateBullet = false;
//     public float rotateSpeed = 180f; // 초당 회전 각도

//     [Header("사인 이동 설정")]
//     public float sineAmplitude = 0.5f;
//     public float sineFrequency = 5f;

//     [Header("가속 이동 설정")]
//     public float accel = 2f;

//     [Header("유도 이동 설정")]
//     public float homingTurnSpeed = 180f; // deg/sec

//     public override void OnSpawn(Bullet bullet)
//     {
//         bullet.CurrentSpeed = bullet.stats ? bullet.stats.speed : baseSpeed;
//         bullet.StartPos = bullet.Position;
//         bullet.SpawnTime = Time.time;
//     }

//     public override void Tick(Bullet bullet, float deltaTime)
//     {
//         switch (moveType)
//         {
//             case BulletMoveType.Sine:
//                 TickSine(bullet, deltaTime);
//                 break;
//             case BulletMoveType.Accel:
//                 TickAccel(bullet, deltaTime);
//                 break;
//             case BulletMoveType.Homing:
//                 TickHoming(bullet, deltaTime);
//                 break;
//             default:
//                 TickStraight(bullet, deltaTime);
//                 break;
//         }

//         if (rotateBullet)
//             bullet.transform.Rotate(Vector3.forward, rotateSpeed * deltaTime);
//     }

//     public override string GetSummary()
//     {
//         return $"Legacy Move ({moveType})";
//     }

//     void TickStraight(Bullet bullet, float dt)
//     {
//         bullet.Position += bullet.Direction.normalized * bullet.CurrentSpeed * dt;
//     }

//     void TickSine(Bullet bullet, float dt)
//     {
//         float t = Time.time - bullet.SpawnTime;

//         Vector2 forward = bullet.Direction.normalized;
//         Vector2 side = new Vector2(-forward.y, forward.x);

//         Vector2 offset =
//             forward * (bullet.CurrentSpeed * t) +
//             side * (Mathf.Sin(t * sineFrequency) * sineAmplitude);

//         bullet.Position = bullet.StartPos + offset;
//     }

//     void TickAccel(Bullet bullet, float dt)
//     {
//         bullet.CurrentSpeed += accel * dt;
//         bullet.Position += bullet.Direction.normalized * bullet.CurrentSpeed * dt;
//     }

//     void TickHoming(Bullet bullet, float dt)
//     {
//         if (!bullet.homingTarget)
//         {
//             TickStraight(bullet, dt);
//             return;
//         }

//         Vector2 toTarget = ((Vector2)bullet.homingTarget.position - bullet.Position).normalized;
//         float currentAngle = Mathf.Atan2(bullet.Direction.y, bullet.Direction.x) * Mathf.Rad2Deg;
//         float targetAngle = Mathf.Atan2(toTarget.y, toTarget.x) * Mathf.Rad2Deg;

//         float maxDelta = homingTurnSpeed * dt;
//         float newAngle = Mathf.MoveTowardsAngle(currentAngle, targetAngle, maxDelta);

//         bullet.Direction = new Vector2(Mathf.Cos(newAngle * Mathf.Deg2Rad),
//                                        Mathf.Sin(newAngle * Mathf.Deg2Rad));

//         TickStraight(bullet, dt);
//     }
// }
