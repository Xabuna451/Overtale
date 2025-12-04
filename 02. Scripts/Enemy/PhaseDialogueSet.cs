using UnityEngine;

[CreateAssetMenu(menuName = "Dialogue/Phase Dialogue Set")]
public class PhaseDialogueSet : ScriptableObject
{
    [Header("이 대사 묶음이 언제 쓰이는가?")]
    public int minDeathCount = 0;        // 이 죽음 횟수 이상부터 사용
    public int maxDeathCount = 999;      // 이 죽음 횟수 이하까지 사용 (-1이면 무제한)

    [Header("각 페이즈별 대사")]
    public EnemyDialogueAsset phase1;
    public EnemyDialogueAsset phase2;
    public EnemyDialogueAsset phase3;
    public EnemyDialogueAsset phase4;
    public EnemyDialogueAsset phase5;
    public EnemyDialogueAsset phase6;
    public EnemyDialogueAsset phase7;
    public EnemyDialogueAsset phase8;
    public EnemyDialogueAsset phase9;
    public EnemyDialogueAsset phase10;
    public EnemyDialogueAsset phase11;
    public EnemyDialogueAsset phase12;

    // 편의용: 해당 페이즈 대사 가져오기
    public EnemyDialogueAsset GetDialogueForPhase(int phase)
    {
        switch (phase)
        {
            case 1: return phase1;
            case 2: return phase2;
            case 3: return phase3;
            case 4: return phase4;
            case 5: return phase5;
            case 6: return phase6;
            case 7: return phase7;
            case 8: return phase8;
            case 9: return phase9;
            case 10: return phase10;
            case 11: return phase11;
            case 12: return phase12;
            default: return phase12;
        }
    }
}