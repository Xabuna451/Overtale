using UnityEngine;

/// <summary>
/// 역할(Role):
///   - 탄 하나의 “이동 전략(Strategy)”을 담당하는 ScriptableObject.
///
/// 책임(Single Responsibility):
///   - Bullet 스폰 시 초기 변경(OnSpawn)
///   - Bullet 프레임별 이동 계산(Tick)
///
/// 규칙(Rules):
///   1) BulletMoveAsset은 순수한 이동 로직만 가진다.
///   2) BulletMoveAsset 내부에서 Bullet의 나머지 시스템(Stage/Wave/Pattern)을 참조하지 않는다.
///   3) BulletMoveAsset의 필드는 SO 설정값이므로 런타임에 수정하지 않는다.
///   4) BulletMoveAsset의 구체 타입을 외부 코드에서 다운캐스팅하지 않는다. (LSP 유지)
///
/// 확장(Extension Points):
///   - 새로운 이동 방식을 만들고 싶으면 BulletMoveAsset을 상속해서 구현.
///   - Emitter/WaveRunner/Bullet 등 기존 시스템을 수정할 필요 없음. (OCP 충족)
///
/// 주의사항(Notes):
///   - Homing/Orbit 등 특수 Move는 공용 필드만 Bullet이 제공해야 한다.
///   - Tick에서 Position/Direction을 반드시 갱신해야 한다.
/// </summary>



//[CreateAssetMenu(fileName = "BulletMoveAsset", menuName = "Scriptable Objects/BulletMoveAsset")]
public abstract class BulletMoveAsset : ScriptableObject
{
    // 스폰될 때 한 번 호출해서 초기화할 때 쓰고
    public virtual void OnSpawn(Bullet bullet) { }

    // 매 프레임(또는 FixedUpdate)마다 호출
    public abstract void Tick(Bullet bullet, float deltaTime);

    // 인스펙터 요약용 간단한 설명

    public virtual string GetSummary() => string.Empty;
    // public virtual string GetSummary()
    // {
    //     return string.Empty;
    // }
}
