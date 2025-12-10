using UnityEngine;

/// <summary>
/// 역할(Role):
///   - 사인파 형태로 좌우 흔들리며 이동하는 이동 전략.
///
/// 책임:
///   - 초기 위치, 시간 기록
///   - forward + sine offset 계산
///
/// 규칙:
///   - Time.time 기반으로 계산하므로 deltaTime 의존적 logic 금지.
///   - StartPos를 반드시 OnSpawn에서 기록.
///   - SO 값(amplitude/frequency) 수정 금지.
///
/// 확장:
///   - 비선형 진동/삼각 진동 등을 만들려면 새로운 Move SO를 만들 것.
///
/// 주의:
///   - SineMove는 Bullet 방향 변경을 포함하지 않는다.
/// </summary>

[CreateAssetMenu(menuName = "Bullet/Move/Sine")]
public class SineMoveAsset : BulletMoveAsset
{
    [Header("속도 설정 안 했을 때 baseSpeed로 사용")]
    public float baseSpeed = 3f;

    [Header("사인 이동 설정")]
    public float amplitude = 0.5f;
    public float frequency = 5f;

    public override void OnSpawn(Bullet bullet)
    {
        bullet.CurrentSpeed = bullet.stats ? bullet.stats.speed : baseSpeed;

        // 시작 위치/시간 초기화
        bullet.StartPos = bullet.Position;
        bullet.lifeTimer = 0f;
    }

    public override void Tick(Bullet bullet, float dt)
    {
        // 1) 필요하면 유도 먼저 적용해서 방향 수정
        ApplyHoming(bullet, dt);

        // 2) 회전 옵션
        if (rotateBullet)
            bullet.transform.Rotate(Vector3.forward, rotateSpeed * dt);

        // 3) 사인 이동
        float t = bullet.lifeTimer;   // lifeTimer는 Bullet.Update에서 누적

        Vector2 forward = bullet.Direction;
        Vector2 side = new Vector2(-forward.y, forward.x);

        Vector2 offset =
            forward * (bullet.CurrentSpeed * t) +
            side * (Mathf.Sin(t * frequency) * amplitude);

        bullet.Position = bullet.StartPos + offset;
    }

    public override string GetSummary()
    {
        return $"사인 이동 (Speed: {baseSpeed}, Amp: {amplitude}, Freq: {frequency})";
    }
}

