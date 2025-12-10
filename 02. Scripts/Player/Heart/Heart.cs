using UnityEngine;

public class Heart : MonoBehaviour
{
    [Header("컨텍스트 참조")]
    [SerializeField] private BattleContext battleContext;
    [SerializeField] public SansAnim sans;

    [Header("기본 스탯 템플릿")]
    [SerializeField] public PlayerHeartStatAsset baseStats;

    [Header("하위 컴포넌트")]
    [SerializeField] private HeartMovement heartMovement;
    [SerializeField] private HeartHealth heartHealth;
    [SerializeField] private HeartHitDetector heartHitDetector;
    [SerializeField] private HeartCombat heartCombat;

    public BattleContext Context => battleContext;
    public SansAnim Sans => sans;
    public HeartMovement Movement => heartMovement;
    public HeartHealth Health => heartHealth;
    public HeartHitDetector Hit => heartHitDetector;
    public HeartCombat Attack => heartCombat;
    void Awake()
    {
        // 기본 참조 세팅
        if (!battleContext) battleContext = FindFirstObjectByType<BattleContext>();

        if (!heartMovement) heartMovement = GetComponent<HeartMovement>();
        if (!heartHealth) heartHealth = GetComponent<HeartHealth>();
        if (!heartHitDetector) heartHitDetector = GetComponent<HeartHitDetector>();
        if (!heartCombat) heartCombat = GetComponent<HeartCombat>();

        // 하위 컴포넌트에 컨텍스트 주입
        heartMovement?.Init(this);
        heartHealth?.Init(this);
        heartHitDetector?.Init(this);
        heartCombat?.Init(this);

        // SO기반 초기화
        if (baseStats)
        {
            heartHealth.InitFromBase(baseStats);
            heartMovement.InitFromBase(baseStats);
        }

    }

    void Update()
    {
        // 1) 이동 입력 처리
        heartMovement?.HandleInput();

        // 2) 피격 판정
        heartHitDetector?.CheckHit();

        // 3) 무적/깜빡임 업데이트
        heartHealth?.UpdateInvincibility();
    }

    void FixedUpdate()
    {
        heartMovement?.PhysicsMove();
    }

    public void OnPlayerDead()
    {
        Debug.Log("플레이어 디짐");

        // 이동/피격 비활성화
        if (heartMovement) heartMovement.enabled = false;
        if (heartHitDetector) heartHitDetector.enabled = false;

        // BattleManager에 패배 알리기
        if (battleContext != null && battleContext.Battle != null)
            battleContext.Battle.OnPlayerDead();

        gameObject.SetActive(false);
    }
}
