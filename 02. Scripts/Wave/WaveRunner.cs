using UnityEngine;

/// <summary>
/// 역할(Role):
///   - WaveAsset을 받아 실제로 발사 타이밍을 관리하는 런타임 컨트롤러.
///
/// 책임:
///   - fireInterval 타이머 관리
///   - maxFireCount, duration 처리
///   - Emitter.Fire 호출
///
/// 규칙(Rules):
///   - WaveAsset의 값을 수정하지 않는다(SO 불변).
///   - running 상태는 WaveRunner가 단독으로 관리.
///   - EnemyTurn일 때만 갱신하도록 TurnManager를 읽을 수 있음.
///
/// 확장(Extension Points):
///   - 특별한 Wave 실행 로직이 필요하면 WaveRunner를 상속해 커스텀 가능.
///
/// 주의사항:
///   - 발사 각도 누적/타이밍 누적은 WaveRunner에서만 관리.
///   - Wave 종료 판단은 IsRunning으로 일관.
/// </summary>

public class WaveRunner : MonoBehaviour
{
    [Header("필수 참조")]
    public Emitter emitter;

    [Header("보기 용")]
    public WaveAsset wave;

    float elapsed;
    float fireTimer;
    int fireCount;
    bool running;

    public bool IsRunning => running;

    void Awake()
    {
        emitter = GetComponentInChildren<Emitter>();
    }
    public void Begin(WaveAsset waveAsset)
    {
        wave = waveAsset;

        elapsed = 0f;
        fireCount = 0;
        running = true;

        fireTimer = -wave.fireInterval;
    }

    public void Stop()
    {
        running = false;
    }

    void Update()
    {
        if (!running || wave == null || emitter == null)
            return;

        float dt = Time.deltaTime;
        elapsed += dt;
        fireTimer += dt;

        // 발사 타이밍
        if (wave.fireInterval > 0f && fireTimer >= wave.fireInterval)
        {
            fireTimer -= wave.fireInterval;

            if (wave.maxFireCount < 0 || fireCount < wave.maxFireCount)
            {
                emitter.Fire(wave.pattern, wave.bulletStats, wave.moveAsset);
                fireCount++;
            }
        }

        // 종료 조건
        if (!wave.loop && elapsed >= wave.duration)
        {
            running = false;
        }
    }
}
