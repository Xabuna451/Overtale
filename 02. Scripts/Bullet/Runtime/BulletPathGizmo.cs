using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 탄막 궤적을 Scene 뷰에서 시각화해주는 Gizmo 전용 스크립트.
/// </summary>
[ExecuteAlways]
public class BulletPathGizmo : MonoBehaviour
{
    [Header("참조")]
    public Transform firePoint;
    public Transform player;
    public Transform homingTarget;

    [Header("탄막 설정")]
    public BulletPatternAsset pattern;
    public BulletMoveAsset moveAsset;
    public BulletStatsAsset stats;

    [Header("프리뷰 설정")]
    [Min(0f)] public float previewSeconds = 3f;
    [Min(0.01f)] public float simulationStep = 0.1f;
    public bool drawWhenSelectedOnly = true;
    public Color gizmoColor = Color.cyan;

    void OnDrawGizmos()
    {
        if (!drawWhenSelectedOnly)
            DrawPaths();
    }

    void OnDrawGizmosSelected()
    {
        DrawPaths();
    }

    void DrawPaths()
    {
        if (!pattern || !moveAsset)
            return;

        Vector2 origin = firePoint ? (Vector2)firePoint.position : (Vector2)transform.position;
        List<Vector2> directions = pattern.GetDirections(origin, player);

        Gizmos.color = gizmoColor;
        Gizmos.DrawSphere(origin, 0.05f);

        foreach (var dir in directions)
        {
            var samples = SimulateTrajectory(origin, dir.normalized);
            for (int i = 1; i < samples.Count; i++)
                Gizmos.DrawLine(samples[i - 1], samples[i]);
        }
    }

    List<Vector3> SimulateTrajectory(Vector2 origin, Vector2 dir)
    {
        var points = new List<Vector3>();
        float duration = Mathf.Max(previewSeconds, stats ? stats.lifetime : 0f);
        float step = Mathf.Max(0.01f, simulationStep);

        float currentSpeed = GetInitialSpeed();
        Vector2 position = origin;
        Vector2 forward = dir;

        // 사인 이동용 캐시
        Vector2 side = new Vector2(-forward.y, forward.x);

        points.Add(position);
        for (float t = step; t <= duration; t += step)
        {
            switch (moveAsset)
            {
                case StraightMoveAsset straight:
                    position += forward * currentSpeed * step;
                    break;

                case AccelMoveAsset accelMove:
                    currentSpeed += accelMove.accel * step;
                    position += forward * currentSpeed * step;
                    break;

                case SineMoveAsset sineMove:
                    float sineSpeed = stats ? stats.speed : sineMove.baseSpeed;
                    Vector2 offset =
                        forward * (sineSpeed * t) +
                        side * (Mathf.Sin(t * sineMove.frequency) * sineMove.amplitude);
                    position = origin + offset;
                    break;

                case HomingMoveAsset homingMove:
                    if (homingTarget)
                    {
                        Vector2 toTarget = ((Vector2)homingTarget.position - position).normalized;
                        float currentAngle = Mathf.Atan2(forward.y, forward.x) * Mathf.Rad2Deg;
                        float targetAngle = Mathf.Atan2(toTarget.y, toTarget.x) * Mathf.Rad2Deg;
                        float newAngle = Mathf.MoveTowardsAngle(currentAngle, targetAngle, homingMove.turnSpeed * step);
                        forward = new Vector2(Mathf.Cos(newAngle * Mathf.Deg2Rad), Mathf.Sin(newAngle * Mathf.Deg2Rad));
                    }
                    position += forward.normalized * currentSpeed * step;
                    break;

                default:
                    position += forward * currentSpeed * step;
                    break;
            }

            points.Add(position);
        }

        return points;
    }

    float GetInitialSpeed()
    {
        if (stats)
            return stats.speed;

        switch (moveAsset)
        {
            case StraightMoveAsset straight:
                return straight.baseSpeed;
            case AccelMoveAsset accel:
                return accel.startSpeed;
            case SineMoveAsset sine:
                return sine.baseSpeed;
            case HomingMoveAsset homing:
                return homing.baseSpeed;
            default:
                return 5f;
        }
    }
}