using System.Collections;
using System.Linq;
using UnityEngine;

//
// StageRunnerMulti.cs
//
// 역할:
//   - 여러 WaveRunner(채널)를 동시에 스케줄링하는 컨트롤러.
//   - StagePatternMultiAsset에 정의된 타임라인을 읽어서,
//     각 채널의 WaveRunner.Begin()을 적절한 시점에 호출한다.
//
// 사용 방법:
//   1) 씬에 WaveRunner를 여러 개 배치 (예: Left / Right / Center).
//   2) StageRunnerMulti 컴포넌트 추가 후, channels 배열에 WaveRunner들을 할당.
//   3) stagePattern에 StagePatternMultiAsset 할당.
//   4) TurnManager에서:
//         stageRunnerMulti.StartStage();
//         yield return new WaitUntil(() => stageRunnerMulti.IsFinished);
//

/// <summary>
/// 역할(Role):
///   - 여러 채널 WaveRunner를 대상으로 StagePatternMultiAsset의 타임라인을 실행.
/// 책임:
///   - 시간 경과(elapsed)에 따라 ChannelWaveEntry들을 순차적으로 Begin() 호출.
///   - 모든 엔트리가 실행되고, 모든 채널이 정지하면 IsFinished = true.
/// 규칙:
///   - WaveAsset/StagePatternMultiAsset 등 SO는 수정하지 않는다.
///   - TurnManager를 직접 건드리지 않고, IsFinished로 상태만 노출.
/// </summary>
public class StageRunnerMulti : MonoBehaviour
{
    [Header("여러 채널용 WaveRunner들 (index = channelIndex)")]
    public WaveRunner[] channels;

    [Header("실행할 Stage 패턴(Multi Channel)")]
    public StagePatternMultiAsset stagePattern;

    bool running;
    float elapsed;

    /// <summary>
    /// 외부에서 보는 종료 여부. true면 이 Stage 실행이 완료된 상태.
    /// </summary>
    public bool IsFinished => !running;

    /// <summary>
    /// Stage 실행 시작. TurnManager에서 한 번 호출하면 됨.
    /// </summary>
    public void StartStage()
    {
        if (stagePattern == null)
        {
            Debug.LogWarning("[StageRunnerMulti] stagePattern 이 비어 있습니다.");
            return;
        }

        if (channels == null || channels.Length == 0)
        {
            Debug.LogWarning("[StageRunnerMulti] channels 배열이 비어 있습니다.");
            return;
        }

        // 이미 실행 중이면 무시
        if (running) return;

        // 모든 채널 초기화
        foreach (var ch in channels)
            ch?.Stop();

        StartCoroutine(RunStageCoroutine());  // 1번만 호출
    }

    /// <summary>
    /// 외부에서 강제로 중단하고 싶을 때 호출.
    /// </summary>
    public void StopStage()
    {
        running = false;

        if (channels != null)
        {
            foreach (var ch in channels)
            {
                if (ch != null)
                    ch.Stop();
            }
        }
    }

    IEnumerator RunStageCoroutine()
    {
        running = true;
        elapsed = 0f;

        // delayFromStart 기준으로 정렬해 사용
        var ordered = (stagePattern.entries ?? new ChannelWaveEntry[0])
            .OrderBy(e => e.delayFromStart)
            .ToArray();

        int idx = 0;
        int len = ordered.Length;

        if (len == 0)
        {
            Debug.LogWarning("[StageRunnerMulti] entries 가 비어 있습니다.");
            running = false;
            yield break;
        }

        while (running)
        {
            float dt = Time.deltaTime;
            elapsed += dt;

            // 현재 시간(elapsed)까지 도달한 엔트리들 실행
            while (idx < len && ordered[idx].delayFromStart <= elapsed)
            {
                var entry = ordered[idx];

                if (entry.channelIndex < 0 || entry.channelIndex >= channels.Length)
                {
                    Debug.LogWarning($"[StageRunnerMulti] 잘못된 channelIndex: {entry.channelIndex}");
                }
                else if (entry.wave == null)
                {
                    Debug.LogWarning("[StageRunnerMulti] WaveAsset 이 비어 있는 엔트리 발견");
                }
                else
                {
                    var runner = channels[entry.channelIndex];
                    if (runner != null)
                    {
                        runner.Begin(entry.wave);
                    }
                    else
                    {
                        Debug.LogWarning($"[StageRunnerMulti] channels[{entry.channelIndex}] 가 null 입니다.");
                    }
                }

                idx++;
            }

            // 모든 엔트리를 시작했고, 모든 채널이 끝났는지 체크
            bool allEntriesStarted = (idx >= len);
            bool allChannelsIdle = true;

            if (channels != null)
            {
                foreach (var ch in channels)
                {
                    if (ch != null && ch.IsRunning)
                    {
                        allChannelsIdle = false;
                        break;
                    }
                }
            }

            if (allEntriesStarted && allChannelsIdle)
                break;

            yield return null;
        }

        running = false;
    }
}
