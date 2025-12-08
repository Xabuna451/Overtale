using UnityEngine;

public class PlayerTurnController : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] private BattleContext battleContext;
    public Heart player;

    bool subscribed = false;

    void Awake()
    {
        if (!player) player = GetComponent<Heart>();
        if (!battleContext) battleContext = FindFirstObjectByType<BattleContext>();
    }

    void OnEnable()
    {
        TrySubscribe();
    }

    void Start()
    {
        // 혹시 OnEnable 때는 아직 TurnManager가 없었다면 Start에서 한 번 더 시도
        TrySubscribe();
    }

    void Update()
    {
        // 여전히 구독 안 됐고, TurnManager가 생겼다면 즉시 붙기
        if (!subscribed)
        {
            TrySubscribe();
        }
    }

    void TrySubscribe()
    {
        if (subscribed) return;
        if (battleContext.Turn == null) return;

        battleContext.Turn.OnTurnChanged += HandleTurnChanged;
        subscribed = true;

        // 현재 상태에 맞게 한 번 초기화
        HandleTurnChanged(TurnManager.TurnState.Start, battleContext.Turn.currentState);
    }

    void OnDisable()
    {
        if (subscribed && battleContext.Turn != null)
        {
            battleContext.Turn.OnTurnChanged -= HandleTurnChanged;
        }
        subscribed = false;
    }

    void HandleTurnChanged(TurnManager.TurnState prev, TurnManager.TurnState next)
    {
        if (!player) return;

        Debug.Log($"[PlayerTurnController] Turn changed: {prev} -> {next}");

        switch (next)
        {
            case TurnManager.TurnState.PlayerTurn:
                // 언더테일 스타일: 메뉴 턴, 하트 고정
                player.canMove = false;
                break;

            case TurnManager.TurnState.EnemyTurn:
                // 탄막 턴, 하트 이동 가능
                player.canMove = true;
                Debug.Log($"[PlayerTurnController] canMove = {player.canMove}");
                break;
        }
    }
}
