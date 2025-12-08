using UnityEngine;

public class BattleContext : MonoBehaviour
{
    [Header("전투 매니저들")]
    [SerializeField] private BattleManager battleManager;
    [SerializeField] private TurnManager turnManager;
    [SerializeField] private BattleInputManager inputManager;

    public BattleManager Battle => battleManager;
    public TurnManager Turn => turnManager;
    public BattleInputManager Input => inputManager;
}