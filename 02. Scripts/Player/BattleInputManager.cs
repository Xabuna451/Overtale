using UnityEngine;

public class BattleInputManager : MonoBehaviour
{
    public static BattleInputManager Instance { get; private set; }

    [Header("현재 입력 (읽기 전용)")]
    public Vector2 Move { get; private set; }
    public bool FocusHeld { get; private set; }
    public KeyCode confirmKey = KeyCode.Z;
    public bool confirm { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Update()
    {
        Vector2 input = Vector2.zero;

        if (Input.GetKey(KeyCode.UpArrow)) input.y = 1;
        if (Input.GetKey(KeyCode.DownArrow)) input.y = -1;
        if (Input.GetKey(KeyCode.LeftArrow)) input.x = -1;
        if (Input.GetKey(KeyCode.RightArrow)) input.x = 1;

        // 대각선 보정
        input = input.normalized;

        bool focus = Input.GetKey(KeyCode.LeftShift);

        Move = input;
        FocusHeld = focus;

        confirm = Input.GetKeyDown(confirmKey);
    }
}
