using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class HeartHealth : MonoBehaviour
{
    [Header("Player HP")]
    public int hp = 20;
    public int maxHp = 20;

    [Header("무적 / 깜빡임")]
    [SerializeField] private float invincibleDuration = 1f;
    [SerializeField] private float flashInterval = 0.1f;

    private bool isInvincible = false;
    private float invincibilityTimer = 0f;
    private float flashTimer = 0f;

    public bool IsInvincible => isInvincible;

    SpriteRenderer _spriteRenderer;
    Heart heart;   // 컨텍스트
    SansAnim sans;    // 연출용

    public void Init(Heart heart)
    {
        this.heart = heart;
        this.sans = heart?.Sans;
    }

    void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void InitFromBase(PlayerHeartStatAsset stats)
    {
        heart.baseStats = stats;
        maxHp = stats ? stats.baseMaxHp : maxHp;
        hp = maxHp;
    }

    public void IncreaseMaxHp(int delta, bool healToFull)
    {
        maxHp += delta;
        if (maxHp < 1) maxHp = 1;

        if (healToFull)
            hp = maxHp;
        else
            hp = Mathf.Min(hp, maxHp);
    }

    // 외부 호출
    public void Damaged(int dmg)
    {
        if (isInvincible || hp <= 0) return;

        if (sans != null)
            sans.FlashEye(1f);

        hp -= dmg;
        if (hp <= 0)
        {
            hp = 0;
            heart?.OnPlayerDead();
            return;
        }

        // 무적 시작
        isInvincible = true;
        invincibilityTimer = invincibleDuration;
        flashTimer = 0f;

        if (_spriteRenderer != null)
            _spriteRenderer.color = Color.black;

        if (sans != null)
            sans.FlashEye(1f);
    }

    // Heart.Update()에서 매 프레임 호출
    public void UpdateInvincibility()
    {
        if (!isInvincible) return;

        float dt = Time.deltaTime;
        invincibilityTimer -= dt;
        flashTimer += dt;

        if (_spriteRenderer != null && flashInterval > 0f)
        {
            while (flashTimer >= flashInterval)
            {
                flashTimer -= flashInterval;
                _spriteRenderer.color =
                    (_spriteRenderer.color == Color.white) ? Color.black : Color.white;
            }
        }

        if (invincibilityTimer <= 0f)
        {
            isInvincible = false;
            invincibilityTimer = 0f;
            flashTimer = 0f;

            if (_spriteRenderer != null)
                _spriteRenderer.color = Color.white;
        }
    }

}
