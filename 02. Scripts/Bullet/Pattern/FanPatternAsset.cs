using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Bullet/Pattern/Fan")]
public class FanPatternAsset : ShotPatternAsset
{
    [Header("한 번에 몇 발?")]
    public int count = 1;

    [Header("각도 설정")]
    public float baseAngleDeg = 0f;
    public float angleStepDeg = 10f;

    [Header("에이밍")]
    public bool aimAtPlayer = true;

    public override List<Vector2> GetDirections(BulletSpawnContext ctx)
    {
        var result = new List<Vector2>();
        if (count <= 0) return result;

        Vector2 origin = ctx.origin;

        // 여기서 “어디를 조준할지” 결정
        Transform target =
            aimAtPlayer ? ctx.player : ctx.auxTarget;

        // 기준 방향
        Vector2 baseDir;
        if (target != null)
            baseDir = ((Vector2)target.position - origin).normalized;
        else
            baseDir = Vector2.right;

        float baseRad = Mathf.Atan2(baseDir.y, baseDir.x) + baseAngleDeg * Mathf.Deg2Rad;

        int half = count / 2;
        for (int i = -half; i <= half; i++)
        {
            if (result.Count >= count) break;

            float rad = baseRad + i * angleStepDeg * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)).normalized;
            result.Add(dir);
        }

        return result;
    }
}
