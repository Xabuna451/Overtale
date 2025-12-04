using System.Collections;
using UnityEngine;

public class StageRunner : MonoBehaviour
{
    [Header("필수 참조")]
    public WaveRunner waveRunner;
    public StagePatternAsset stagePattern;

    int currentIndex;
    bool running;

    public bool IsFinished => !running; // BossController에서 턴 체크


    void Start()
    {
        if (stagePattern != null && waveRunner != null)
        {
            Debug.Log("stageParrtetetet tq");
        }
    }

    public void StartStage()
    {
        if (stagePattern == null || waveRunner == null)
        {
            Debug.LogWarning("[StageRunner] stagePattern 또는 waveRunner 비어 있음");
            return;
        }

        if (!running)
            StartCoroutine(RunStageCoroutine());
    }

    IEnumerator RunStageCoroutine()
    {
        Debug.Log("RunStageCoroutine tq");
        running = true;
        currentIndex = 0;

        while (running)
        {
            if (stagePattern.waves == null || stagePattern.waves.Length == 0)
            {
                Debug.LogWarning("[StageRunner] Stage에 Wave가 없음");
                break;
            }

            if (currentIndex >= stagePattern.waves.Length)
            {
                if (stagePattern.loop)
                {
                    currentIndex = 0;
                }
                else
                {
                    break;
                }
            }

            var entry = stagePattern.waves[currentIndex];
            if (entry.wave != null)
            {
                Debug.Log("StageRunner: wave 시작");
                // Wave 시작
                waveRunner.Begin(entry.wave);

                // Wave 끝날 때까지 기다리기
                yield return StartCoroutine(WaitForWaveEnd());

                // 딜레이
                if (entry.delayAfterWave > 0f)
                    yield return new WaitForSeconds(entry.delayAfterWave);
            }

            currentIndex++;
        }
        Debug.Log("[StageRunner] 스테이지 종료");
        running = false;
    }

    IEnumerator WaitForWaveEnd()
    {
        // WaveRunner 내부에서 running 여부를 public으로 노출해도 되고,
        // 여기서는 duration + 여유 시간으로 대충 기다려도 된다.
        // 지금은 간단하게 duration 만큼 기다리자.

        if (waveRunner.wave != null)
        {
            float duration = waveRunner.wave.duration;
            yield return new WaitForSeconds(duration);
        }
        else
        {
            yield break;
        }
    }
}
