using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Bullet/Pattern/Ring")]
public class RingPatternAsset : BulletPatternAsset
{
    [Header("한 번에 몇 발?")]
    public int count = 12;

    [Header("각도 설정")]
    public float baseAngleDeg = 0f;   // 시작 오프셋

    public override List<Vector2> GetDirections(Vector2 origin, Transform player)
    {
        var result = new List<Vector2>();
        if (count <= 0) return result;

        float step = 360f / count;

        for (int i = 0; i < count; i++)
        {
            float ang = (baseAngleDeg + step * i) * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)).normalized;
            result.Add(dir);
        }

        return result;
    }
}
