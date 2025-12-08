using UnityEngine;

/// <summary>
/// EnemyStatus의 페이즈 번호에 따라
/// StageRunnerMulti가 사용할 StagePatternMultiAsset을 교체.
/// </summary>
public class EnemyPatternController : MonoBehaviour
{
    [Header("필수 참조")]
    public EnemyStatus enemyStatus;
    public StageRunnerMulti stageRunnerMulti;

    [Header("페이즈별 패턴 (Multi Channel)")]
    public StagePatternMultiAsset phase1Pattern;
    public StagePatternMultiAsset phase2Pattern;
    public StagePatternMultiAsset phase3Pattern;

    void Awake()
    {
        if (!enemyStatus) enemyStatus = GetComponent<EnemyStatus>();
        if (!stageRunnerMulti) stageRunnerMulti = FindFirstObjectByType<StageRunnerMulti>();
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
        // 시작 페이즈에 맞는 패턴 한 번 적용
        if (enemyStatus != null)
            ApplyPhasePattern(enemyStatus.currentPhase);
    }

    void OnPhaseChanged(int newPhase)
    {
        Debug.Log($"[EnemyPatternController] 패턴 교체: Phase {newPhase}");

        // 현재 탄막 중지
        if (stageRunnerMulti != null)
            stageRunnerMulti.StopStage();

        // 페이즈에 맞는 패턴 교체
        ApplyPhasePattern(newPhase);
    }

    void ApplyPhasePattern(int phase)
    {
        if (!stageRunnerMulti) return;

        switch (phase)
        {
            case 1:
                stageRunnerMulti.stagePattern = phase1Pattern;
                break;
            case 2:
                stageRunnerMulti.stagePattern = phase2Pattern;
                break;
            case 3:
                stageRunnerMulti.stagePattern = phase3Pattern;
                break;
            default:
                Debug.LogWarning($"[EnemyPatternController] 지원하지 않는 페이즈: {phase}");
                break;
        }
    }

    void OnEnemyDead()
    {
        if (stageRunnerMulti != null)
        {
            Debug.Log("[EnemyPatternController] 보스 사망, 패턴 정지");
            stageRunnerMulti.StopStage();
        }
    }
}
