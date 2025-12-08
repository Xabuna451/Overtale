using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// 역할(Role):
///   - 탄막 한 “웨이브(Wave)”의 설정 데이터를 보관하는 ScriptableObject.
///   - 패턴(방향), 이동 방식, 스탯, 지속 시간 등 “발사 규칙”만 정의.
///
/// 책임(Single Responsibility):
///   - 웨이브 1개에 필요한 모든 정적 데이터 제공.
///   - WaveRunner가 읽어서 실행할 수 있는 순수 설정 유지.
///
/// 규칙(Rules):
///   1) WaveAsset 내부 값은 런타임에 수정하지 않는다. (SO 불변성)
///   2) 시간/카운트/상태 누적은 WaveRunner가 관리한다.
///   3) Move/Pattern의 구체 타입을 WaveAsset에서 해석하지 않는다.
///
/// 확장(Extension Points):
///   - 새 이동 타입은 BulletMoveAsset을 상속해 확장.
///   - 새 패턴은 BulletPatternAsset을 상속해 확장.
///   - WaveAsset은 그 조합을 선택할 뿐, 코드를 수정하지 않는다. (OCP 충족)
///
/// 주의사항(Notes):
///   - moveAsset은 BulletMoveProfile(레거시) 대신 BulletMoveAsset 기반 구조를 사용.
///   - StageRunner/Emitter는 WaveAsset을 “데이터”로만 취급해야 한다.
/// </summary>

[CreateAssetMenu(menuName = "Bullet/Wave")]
public class WaveAsset : ScriptableObject
{
    [Header("시간/횟수")]
    public float duration = 5f;
    public float fireInterval = 0.2f;
    public int maxFireCount = -1;

    [Header("패턴/탄 정보")]
    public BulletPatternAsset pattern;
    public BulletStatsAsset bulletStats;

    [FormerlySerializedAs("moveProfile")]
    public BulletMoveAsset moveAsset;

    [Header("기타")]
    public bool loop = false;
}
