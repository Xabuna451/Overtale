using UnityEngine;

public class AttackTimingController : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] private BattleContext battleContext;
    [Header("UI")]
    public Transform marker;
    public Transform leftPoint;
    public Transform rightPoint;

    [Header("하트/벽 스프라이트")]
    public SpriteRenderer heart;
    public SpriteRenderer[] wall;

    [Header("설정")]
    public float cycleTime = 1.2f;

    public bool IsRunning { get; private set; }

    float t;
    int dir;

    System.Action<float> onFinished;    // 배수 결과 콜백

    void Awake()
    {
        if (!battleContext) battleContext = FindFirstObjectByType<BattleContext>();
    }



    void Update()
    {
        if (!IsRunning) return;

        var input = battleContext.Input;

        // 마커 왕복 이동
        float speed = 2f / cycleTime;
        t += speed * Time.deltaTime * dir;

        if (t >= 1f) { t = 1f; dir = -1; }
        if (t <= 0f) { t = 0f; dir = 1; }

        UpdateMarker();

        // Z 누르면 종료
        if (input.confirm)
        {
            FinishAttack();
        }
    }

    public void BeginAttack(System.Action<float> callback)
    {
        if (IsRunning) return;

        onFinished = callback;

        IsRunning = true;
        t = 0f;
        dir = 1;

        gameObject.SetActive(true);

        // 잠깐 동안 안보이기
        heart.gameObject.SetActive(false);
        foreach (var h in wall)
        {
            h.gameObject.SetActive(false);
        }

        UpdateMarker();
    }
    void UpdateMarker()
    {
        marker.position = Vector3.Lerp(leftPoint.position, rightPoint.position, t);
    }

    void FinishAttack()
    {
        IsRunning = false;
        gameObject.SetActive(false);

        float center = 0.5f;
        float dist01 = Mathf.Abs(t - center) / 0.5f;
        float multiplier = Mathf.Clamp(1f - dist01, 0.1f, 1.5f);

        // 콜백 실행
        onFinished?.Invoke(multiplier);
        onFinished = null;

        // 다시 보여주기
        heart.gameObject.SetActive(true);
        foreach (var h in wall)
        {
            h.gameObject.SetActive(true);
        }
    }
}
