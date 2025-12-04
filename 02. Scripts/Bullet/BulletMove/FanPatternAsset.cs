using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Bullet/Pattern/Fan")]
public class FanPatternAsset : BulletPatternAsset
{
    [Header("한 번에 몇 발?")]
    public int count = 1;

    [Header("각도 설정")]
    public float baseAngleDeg = 0f;   // 기준 각도 오프셋
    public float angleStepDeg = 10f;  // 탄 사이 각도

    [Header("에이밍")]
    public bool aimAtPlayer = true;

    public override List<Vector2> GetDirections(Vector2 origin, Transform player)
    {
        var result = new List<Vector2>();
        if (count <= 0) return result;

        // 기준 방향
        Vector2 baseDir;
        if (aimAtPlayer && player != null)
            baseDir = ((Vector2)player.position - origin).normalized;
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
