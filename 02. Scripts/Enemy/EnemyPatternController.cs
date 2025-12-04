using UnityEngine;

/// <summary>
/// EnemyStatus의 페이즈 번호에 따라 StagePattern 교체.
/// </summary>
public class EnemyPatternController : MonoBehaviour
{
    public EnemyStatus enemyStatus;
    public StageRunner stageRunner;

    [Header("페이즈별 패턴")]
    public StagePatternAsset phase1Pattern;
    public StagePatternAsset phase2Pattern;
    public StagePatternAsset phase3Pattern;

    void Awake()
    {
        if (!enemyStatus) enemyStatus = GetComponent<EnemyStatus>();
    }

    void OnEnable()
    {
        if (enemyStatus != null)
        {
            enemyStatus.onPhaseChanged.AddListener(OnPhaseChanged);
            enemyStatus.onDead.AddListener(OnEnemyDead);
        }
    }

    void OnDisable()
    {
        if (enemyStatus != null)
        {
            enemyStatus.onPhaseChanged.RemoveListener(OnPhaseChanged);
            enemyStatus.onDead.RemoveListener(OnEnemyDead);
        }
    }

    void Start()
    {
        // 시작 페이즈 패턴
        TurnManager.Instance.stageRunner = enemyStatus.GetComponent<StageRunner>();
        ApplyPhasePattern(enemyStatus.currentPhase);
    }

    void OnPhaseChanged(int newPhase)
    {
        Debug.Log($"[BossPatternController] 패턴 교체: Phase {newPhase}");
        ApplyPhasePattern(newPhase);
    }

    void ApplyPhasePattern(int phase)
    {
        if (!stageRunner) return;

        switch (phase)
        {
            case 1:
                stageRunner.stagePattern = phase1Pattern;
                break;
            case 2:
                stageRunner.stagePattern = phase2Pattern;
                break;
            case 3:
                stageRunner.stagePattern = phase3Pattern;
                break;
        }
    }

    void OnEnemyDead()
    {
        // 죽으면 탄막 멈추고 싶으면 여기서 처리
        if (stageRunner != null)
        {
            // 코루틴 중단 + running false 같은 거 필요하면 StageRunner에 Stop 추가해서 호출
            Debug.Log("[BossPatternController] 보스 사망, 패턴 정지");
        }
    }
}
