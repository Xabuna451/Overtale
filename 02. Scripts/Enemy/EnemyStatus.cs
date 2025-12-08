using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 보스/적 HP 및 페이즈 관리
/// </summary>
public class EnemyStatus : MonoBehaviour
{
    [Header("기본 스탯")]
    public int maxHp = 100;
    public int currentHp;

    [Header("페이즈 설정")]
    [Tooltip("페이즈 개수 (예: 12면 1~12페이즈)")]
    public int maxPhase = 12;

    [Tooltip("현재 페이즈 (1 ~ maxPhase)")]
    public int currentPhase = 1;

    [Header("자동 할당")]
    [SerializeField] private SansAnim sans;

    [Header("이벤트")]
    public UnityEvent onDamaged;
    public UnityEvent onDead;
    public UnityEvent<int> onPhaseChanged;   // phase 번호

    void Awake()
    {
        currentHp = maxHp;
        currentPhase = 1;
        sans = GetComponent<SansAnim>();
    }

    void Start()
    {
        // 역참조
        EnemyDialogueController dialogueController = FindFirstObjectByType<EnemyDialogueController>();

        if (dialogueController != null)
            dialogueController.enemy = this;
    }

    public void TakeDamage(int dmg)
    {
        if (currentHp <= 0) return;

        currentHp -= dmg;
        if (currentHp < 0) currentHp = 0;

        Debug.Log($"[EnemyStatus] 피해: {dmg}, 남은 HP: {currentHp}/{maxHp}");
        onDamaged?.Invoke();

        if (sans != null)
            sans.OnHit(); // 샌즈 히트 애니메이션

        CheckPhase();

        if (currentHp <= 0)
        {
            Die();
        }
    }

    void CheckPhase()
    {
        if (maxPhase <= 1)
        {
            maxPhase = 1;
            currentPhase = 1;
            return;
        }

        float ratio = (float)currentHp / maxHp;  // 1.0(풀피) ~ 0.0(빈피)

        // HP 비율을 maxPhase 등분해서 페이즈 계산
        // 예: maxPhase=12
        // 100% ~ 91.6..%  → 1페이즈
        // 91.6..% ~ 83.3..% → 2페이즈
        // ...
        // 8.3..% 이하 → 12페이즈
        int newPhase = Mathf.Clamp(
            maxPhase - Mathf.FloorToInt(ratio * maxPhase),
            1,
            maxPhase
        );

        if (newPhase != currentPhase)
        {
            currentPhase = newPhase;
            Debug.Log($"[EnemyStatus] 페이즈 변경 → {currentPhase} 페이즈");
            onPhaseChanged?.Invoke(currentPhase);
        }
    }

    void Die()
    {
        Debug.Log("[EnemyStatus] 사망");
        onDead?.Invoke();
        // TODO: 여기서 죽는 연출 처리
    }
}
