using UnityEngine;

/// <summary>
/// 배틀 매니저 싱글톤 구현.
/// 배틀 상태 관리 등 담당.
/// </summary>
public partial class BattleManager : MonoBehaviour
{

    public static BattleManager Instance { get; private set; }
    public GameObject enemyPrefab;

    public Heart playerHeart;
    public EnemyStatus enemy;
    public AttackTimingController attackTiming;

    public enum BattleState
    {
        Start,
        Battling,
        End,
    }

    public BattleState currentState;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        currentState = BattleState.Start;
        SetUpBattle();

        if (!playerHeart) playerHeart = FindObjectOfType<Heart>();
        if (!enemy) enemy = FindObjectOfType<EnemyStatus>();

        // 플레이어/적 사망 시 TurnManager에 알려주기
        if (enemy != null)
            enemy.onDead.AddListener(OnEnemyDead);
    }



    void SetUpBattle()
    {
        // 플레이어 하트 찾기
        playerHeart = FindObjectOfType<Heart>();
        if (playerHeart == null)
        {
            Debug.LogError("플레이어 하트 오브젝트 못 찾음");
            return;
        }

        // 적 생성
        GameObject enemyGO = Instantiate(enemyPrefab, new Vector3(0, 2.7f, 0), Quaternion.identity);
        enemy = enemyGO.GetComponent<EnemyStatus>();

        // 전투 UI 초기화
        playerHeart.hp = playerHeart.maxHp;

        // 전투 상태 변경
        currentState = BattleState.Battling;

        SoundManager.Instance.Megalovania();
        Debug.Log("Megal 호출");
    }

    void Update()
    {
        if (currentState == BattleState.Battling)
        {
            CheckBattleEndCondition();
        }
    }

    void CheckBattleEndCondition()
    {
        if (playerHeart.hp <= 0)
        {
            currentState = BattleState.End;
            EndBattle(false);
        }
        else if (enemy != null && enemy.currentHp <= 0)
        {
            EndBattle(true);
        }
    }

    void EndBattle(bool isWin)
    {
        currentState = BattleState.End;

        if (isWin)
        {
            TurnManager.Instance.currentState = TurnManager.TurnState.Win;
            Debug.Log("플레이어가 승리했습니다!");
        }
        else
        {
            TurnManager.Instance.currentState = TurnManager.TurnState.Lose;
            Debug.Log("플레이어가 패배했습니다...");
        }
    }

    // ============================== 플레이어 턴 =================================
    public void ExecutePlayerCommand(PlayerCommand cmd)
    {
        switch (cmd)
        {
            case PlayerCommand.Attack:
                HandleAttackCommand();
                break;
            case PlayerCommand.Act:
                HandleActCommand();
                break;
            case PlayerCommand.Item:
                HandleItemCommand();
                break;
            case PlayerCommand.Mercy:
                HandleMercyCommand();
                break;
        }
    }

    public void HandleAttackCommand()
    {
        Debug.Log("[BattleManager] Attack - 타이밍 바 시작");

        if (attackTiming != null)
        {
            attackTiming.BeginAttack(OnAttackTimingFinished);
        }
        else
        {
            Debug.LogWarning("[BattleManager] attackTiming 없음 → 기본공격");
            ExecuteAttackWithMultiplier(1f);
            TurnManager.Instance?.EndPlayerTurn();
        }
    }

    void HandleActCommand()
    {
        Debug.Log("[BattleManager] Act 실행 (TODO: 적 상태/플래그 변경)");
        // TODO: 호감도 / 플래그 / 패턴 변경 등
    }

    void HandleItemCommand()
    {
        Debug.Log("[BattleManager] Item 실행 (TODO: 힐 or 버프)");
        // TODO: 인벤토리/아이템 사용 → playerHeart.hp 회복 등
    }

    void HandleMercyCommand()
    {
        Debug.Log("[BattleManager] Spare 시도 (TODO: 조건 확인 후 승리 처리)");
        // TODO:
        // 1) 적이 스페어 가능한 상태인지 체크
        // 2) 가능하면 Win 상태로, 아니면 "아직 놓아줄 수 없다" 대사 후 EnemyTurn 진행
    }

    // // 임시용
    // void HandleAttack()
    // {
    //     int dmg = playerHeart.AtkDmg;
    //     enemy.TakeDamage(dmg);
    // }

    public void ExecuteAttackWithMultiplier(float multiplier)
    {
        if (!enemy || !playerHeart)
        {
            Debug.LogWarning("[BattleManager] EnemyStatus 또는 Heart 없음");
            return;
        }

        int baseDmg = playerHeart.AtkDmg;
        int dmg = Mathf.RoundToInt(baseDmg * multiplier);
        if (dmg < 1) dmg = 1;   // 최소 1

        Debug.Log($"[BattleManager] Attack 배수 {multiplier:0.00}, 최종 데미지 {dmg}");

        // TODO: 텍스트로 대미지 입힌거 보이기
        enemy.TakeDamage(dmg);
    }

    // 타이밍 끝났을 때 받는 콜백
    void OnAttackTimingFinished(float multiplier)
    {
        ExecuteAttackWithMultiplier(multiplier);
        TurnManager.Instance?.EndPlayerTurn();
    }

    void OnEnemyDead()
    {
        Debug.Log("[BattleManager] 적 사망 → 승리 처리");

        if (TurnManager.Instance != null)
        {
            // TurnManager에 Win 상태 알려주기 위한 public 메서드 하나 추가해두는 게 좋다.
            // 예: TurnManager.Instance.SetWin();
        }
    }

    // 플레이어 사망 처리 예시 (Heart.Hit 안에서 호출)
    public void OnPlayerDead()
    {
        Debug.Log("[BattleManager] 플레이어 사망 → 패배 처리");

        // 세이브 저장
        if (SaveManager.Instance != null)
            SaveManager.Instance.AddDeath();

        if (TurnManager.Instance != null)
        {
            // TurnManager.Instance.SetLose();
        }
    }
}
