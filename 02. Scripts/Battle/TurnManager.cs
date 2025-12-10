using System;
using System.Collections;
using UnityEngine;

public class TurnManager : MonoBehaviour
{
    public enum TurnState
    {
        Start,
        PlayerTurn,
        EnemyTurn,
        Win,
        Lose,
    }

    public TurnState currentState;
    public System.Action<TurnState, TurnState> OnTurnChanged;

    [Header("보스 탄막 컨트롤")]
    public StageTimelineRunner stageController;
    [Header("적 대사 컨트롤러")]
    public EnemyDialogueController enemyDialogue;

    public void SetWin() => ChangeState(TurnState.Win);
    public void SetLose() => ChangeState(TurnState.Lose);

    private void Start()
    {
        currentState = TurnState.Start;
        StartCoroutine(TurnFlow());
    }

    void ChangeState(TurnState next)
    {
        if (currentState == next) return;

        var prev = currentState;
        currentState = next;
        Debug.Log($"[TurnManager] {prev} -> {next}");
        OnTurnChanged?.Invoke(prev, next);
    }

    IEnumerator TurnFlow()
    {
        Debug.Log("전투 시작 - 턴 매니저 활성화");

        yield return new WaitForSeconds(1f);

        ChangeState(TurnState.EnemyTurn);

        while (currentState != TurnState.Win && currentState != TurnState.Lose)
        {
            switch (currentState)
            {
                case TurnState.PlayerTurn:
                    Debug.Log("플레이어 턴 진행");
                    PlayerTurn();

                    // 플레이어가 EndPlayerTurn() 부를 때까지 대기
                    yield return new WaitUntil(() => currentState != TurnState.PlayerTurn);
                    break;

                case TurnState.EnemyTurn:
                    Debug.Log("적 턴 진행");
                    yield return StartCoroutine(EnemyTurn());

                    if (currentState == TurnState.EnemyTurn)
                    {
                        ChangeState(TurnState.PlayerTurn);
                    }
                    break;
            }
        }

        if (currentState == TurnState.Win)
            Debug.Log("전투 종료 - 플레이어 승리");
        else if (currentState == TurnState.Lose)
            Debug.Log("전투 종료 -  플레이어 패배");
    }

    void PlayerTurn()
    {
        Debug.Log("플레이어가 행동을 선택할 차례입니다.");
    }

    // TODO: 플레이어가 턴 끝낼 때 이 함수 호출.
    public void EndPlayerTurn()
    {
        if (currentState == TurnState.PlayerTurn)
            ChangeState(TurnState.EnemyTurn);
    }

    IEnumerator EnemyTurn()
    {
        Debug.Log("적이 행동을 수행합니다.");

        // 1초 쉬고
        yield return new WaitForSeconds(1f);

        // 1) 적 대사 먼저
        if (enemyDialogue != null)
        {
            yield return enemyDialogue.PlayDialogueForCurrentPhase();
        }

        // 2) 대사가 끝나면 탄막 패턴 실행
        if (stageController != null)
        {
            stageController.StartStage();
            yield return new WaitUntil(() => stageController.IsFinished);

            // 씬에 남아있는 탄막들 다 갖고와서 지워 버림
            Bullet[] bullets = FindObjectsByType<Bullet>(FindObjectsSortMode.None);
            foreach (var b in bullets)
            {
                b.Despawn();
            }
        }
        else
        {
            // 탄막이 없는 적 턴이라면, 그냥 잠깐 대기만
            yield return new WaitForSeconds(0.5f);
        }
    }


}

