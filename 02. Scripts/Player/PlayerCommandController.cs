using UnityEngine;

public enum PlayerCommand
{
    Attack,
    Act,
    Item,
    Mercy
}

public class PlayerCommandController : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] private BattleContext battleContext;

    public AttackTimingController attackTiming;
    public KeyCode cancelKey = KeyCode.X;

    [Header("버튼들 (enum 순서대로: Attack, Act, Item, Mercy)")]
    public PlayerButton[] buttons;

    PlayerCommand currentCommand = PlayerCommand.Attack;
    bool isPlayerTurn = false;

    bool subscribed = false;

    void Start()
    {
        if (!battleContext) battleContext = FindFirstObjectByType<BattleContext>();
        // 시작 시 한 번 초기 하이라이트
        UpdateHighlight();
    }

    void OnEnable()
    {
        if (battleContext != null)
            battleContext.Turn.OnTurnChanged += HandleTurnChanged;
    }

    void OnDisable()
    {
        if (battleContext != null)
            battleContext.Turn.OnTurnChanged -= HandleTurnChanged;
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

    void HandleTurnChanged(TurnManager.TurnState prev, TurnManager.TurnState next)
    {
        // 플레이어 턴일 때만 커맨드 입력 받는다
        isPlayerTurn = next == TurnManager.TurnState.PlayerTurn;
        if (isPlayerTurn)
        {
            // 턴 시작할 때 기본 선택 커맨드
            currentCommand = PlayerCommand.Attack;
            Debug.Log("[PlayerCommand] PlayerTurn 시작, 초기 커맨드: Attack");
            UpdateHighlight();
        }
        else
        {
            // 적 턴일 때 버튼 하이라이트를 끄고 싶으면 아래 켜기
            ClearHighlight();
        }
    }

    void Update()
    {
        // 여전히 구독 안 됐고, TurnManager가 생겼다면 즉시 붙기
        if (!subscribed)
        {
            TrySubscribe();
        }

        if (!isPlayerTurn)
            return;

        if (buttons == null || buttons.Length == 0)
            return;

        // 타이밍 바가 돌고 있으면 메뉴 입력 무시
        if (attackTiming != null &&
            attackTiming.IsRunning)
            return;

        var input = battleContext.Input;

        // 좌/우 화살표로 커맨드 변경
        // 추후 인풋매니저로 뺄 에정
        if (Input.GetKeyDown(KeyCode.LeftArrow))
            MoveSelection(-1);
        else if (Input.GetKeyDown(KeyCode.RightArrow))
            MoveSelection(+1);

        // 확정
        if (input.confirm)
        {
            ConfirmCommand();
        }

        // 취소 키(X)는 나중에 서브 메뉴 열렸을 때 쓰면 됨
    }

    void MoveSelection(int dir)
    {
        int cmdCount = System.Enum.GetValues(typeof(PlayerCommand)).Length;
        int index = (int)currentCommand;

        index = (index + dir + cmdCount) % cmdCount;
        currentCommand = (PlayerCommand)index;

        Debug.Log($"[PlayerCommand] 선택 커맨드: {currentCommand}");
        UpdateHighlight();
    }

    void UpdateHighlight()
    {
        if (buttons == null) return;

        int selIndex = (int)currentCommand;

        for (int i = 0; i < buttons.Length; i++)
        {
            if (!buttons[i]) continue;
            buttons[i].Highlight(i == selIndex);
        }
    }

    void ClearHighlight()
    {
        if (buttons == null) return;
        for (int i = 0; i < buttons.Length; i++)
        {
            if (!buttons[i]) continue;
            buttons[i].Highlight(false);
        }
    }

    void ConfirmCommand()
    {
        Debug.Log($"[PlayerCommand] 확정: {currentCommand}");

        // Attack은 타이밍 모드로 넘긴다
        if (currentCommand == PlayerCommand.Attack)
        {
            battleContext.Battle.HandleAttackCommand();
            return;
        }

        // Attack 이외 커맨드는 기존처럼 바로 실행
        if (battleContext.Battle != null)
        {
            battleContext.Battle.ExecutePlayerCommand(currentCommand);
        }

        battleContext.Turn?.EndPlayerTurn();
    }
}
