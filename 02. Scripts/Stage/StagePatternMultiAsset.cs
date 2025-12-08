using UnityEngine;

//
// StagePatternMultiAsset.cs
//
// 역할:
//   - 여러 채널(WaveRunner)에 대해
//     "몇 초 뒤에, 몇 번 채널에서, 어떤 Wave를 실행할지"를
//     타임라인 형태로 정의하는 ScriptableObject.
//
// 사용 예:
//   - channelIndex 0  → LeftEmitter를 가진 WaveRunner
//   - channelIndex 1  → RightEmitter를 가진 WaveRunner
//   - channelIndex 2  → CenterEmitter를 가진 WaveRunner
//
//   delayFromStart 초 이후에 해당 Wave를 Begin() 호출하게 된다.
//

/// <summary>
/// 한 엔트리 = "delayFromStart초 뒤에, channelIndex 채널에서 wave 실행".
/// </summary>
[System.Serializable]
public struct ChannelWaveEntry
{
    [Tooltip("몇 번 채널(WaveRunner)에서 실행할지 (0 ~ n-1)")]
    public int channelIndex;

    [Tooltip("실행할 Wave 에셋")]
    public WaveAsset wave;

    [Tooltip("Phase 시작 기준, 몇 초 뒤에 이 Wave를 Begin()할지")]
    public float delayFromStart;
}

/// <summary>
/// 역할(Role):
///   - 여러 채널에 걸친 Wave 실행 타임라인을 정의하는 Stage 패턴 SO.
/// 책임:
///   - ChannelWaveEntry 배열 보관.
///   - StageRunnerMulti가 그대로 읽을 수 있는 순수 데이터 제공.
/// 규칙:
///   - 로직 없음, 오직 데이터만 가진다.
///   - 런타임 중 값 수정 금지 (WaveRunner가 상태를 관리).
/// </summary>
[CreateAssetMenu(menuName = "BulletHell/StagePattern(Multi Channel)")]
public class StagePatternMultiAsset : ScriptableObject
{
    [Header("채널별 Wave 실행 타임라인")]
    public ChannelWaveEntry[] entries;

    [Header("지속 루프 여부 (현재 버전에서는 사용 안 함)")]
    [Tooltip("true로 두면 외부에서 StopStage()를 호출하기 전까지 계속 반복시키는 용도로 확장 가능")]
    public bool loop = false;
}
