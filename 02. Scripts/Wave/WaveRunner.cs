using UnityEngine;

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

    float currentSpin;

    public void Begin(WaveAsset waveAsset)
    {
        wave = waveAsset;
        elapsed = 0f;
        fireTimer = 0f;
        fireCount = 0;
        running = true;
    }

    public void Stop()
    {
        running = false;
    }

    void Update()
    {
        if (!running || wave == null || emitter == null)
            return;


        // 보스 턴이 아닐 땐 탄막 로직 정지
        if (TurnManager.Instance != null &&
            TurnManager.Instance.currentState != TurnManager.TurnState.EnemyTurn)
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
                // 발사 직전에 패턴 회전각을 누적해서 바꿔줌
                if (wave.pattern != null)
                    wave.pattern.baseAngleDeg += wave.spinPerShotDeg;

                emitter.Fire(wave.pattern, wave.bulletStats, wave.moveProfile);
                fireCount++;
            }
        }

        // 종료 조건
        if (!wave.loop && elapsed >= wave.duration)
        {
            running = false;
            // TODO: 여기서 다음 웨이브로 넘기는 콜백 호출 가능
        }
    }
}
