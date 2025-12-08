using System;
using UnityEngine;

public class SansAnim : MonoBehaviour
{
    [SerializeField] private Animator anim;

    // 외부에서 호출할 이벤트들
    public event Action OnEyeOn;   // 눈 켜기
    public event Action OnEyeOff;  // 눈 끄기
    public event Action OnHitTrigger;

    private void Awake()
    {
        // 병합연산자
        anim ??= GetComponent<Animator>();
    }

    private void Start()
    {
        Heart heart = FindFirstObjectByType<Heart>();
        if (heart != null)
            heart.sans = this;
    }

    private void OnEnable()
    {
        OnEyeOn += EyeOn;
        OnEyeOff += EyeOff;
        OnHitTrigger += OnHit;
    }

    private void OnDisable()
    {
        OnEyeOn -= EyeOn;
        OnEyeOff -= EyeOff;
        OnHitTrigger -= OnHit;
    }

    // 외부에서 직접 호출도 가능하게 public 메서드
    public void EyeOn() => anim.SetBool("Eye", true);
    public void EyeOff() => anim.SetBool("Eye", false);
    public void FlashEye(float duration = 0.2f)
    {
        EyeOn();
        Invoke(nameof(EyeOff), duration);  // duration초 후에 자동으로 꺼짐
    }

    public void OnHit() => anim.SetTrigger("Hit");
}