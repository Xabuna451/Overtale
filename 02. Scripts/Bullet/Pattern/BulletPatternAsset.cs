using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 역할(Role):
///   - 발사 지점(origin)과 기준(player)을 기반으로 탄 “방향 리스트” 생성.
///
/// 책임:
///   - 방향 벡터 배열 계산 (예: Fan, Ring, RandomSpread)
///
/// 규칙:
///   - 패턴 내부에서 이동이나 Wave 로직 접근 금지.
///   - SO 값은 데이터만, 런타임에 변경 금지.
///
/// 확장:
///   - 새로운 패턴(FanWide, Spiral, SectorRandom)은 해당 SO 상속하여 구현.
///
/// 주의:
///   - GetDirections는 반드시 “정규화된 direction”만 반환.
/// </summary>

public abstract class BulletPatternAsset : ScriptableObject
{
    /// <summary>
    /// origin 기준으로 발사 방향 목록 반환
    /// </summary>
    public abstract List<Vector2> GetDirections(Vector2 origin, Transform player);
}
