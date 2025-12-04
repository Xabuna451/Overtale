using System.Collections.Generic;
using UnityEngine;

public abstract class BulletPatternAsset : ScriptableObject
{
    /// <summary>
    /// origin 기준으로 발사 방향 목록 반환
    /// </summary>
    public abstract List<Vector2> GetDirections(Vector2 origin, Transform player);
}
