using UnityEngine;

public class HeartCombat : MonoBehaviour
{
    [Header("성장/버프 누적")]
    [SerializeField] private int bonusAttack = 0;
    Heart heart;

    public void Init(Heart heart)
    {
        this.heart = heart;
    }

    public int BaseAttack => heart.baseStats ? heart.baseStats.baseAttack : 1;
    public int CurrentAttack => BaseAttack + bonusAttack;

    public void AddAttack(int delta)
    {
        bonusAttack += delta;
        if (bonusAttack < 0) bonusAttack = 0;
    }

    public void ResetAttack()
    {
        bonusAttack = 0;
    }

    // 헬퍼
    public void ApplyUpgradeAttack(int attackDelta)
    {
        AddAttack(attackDelta);
    }

}