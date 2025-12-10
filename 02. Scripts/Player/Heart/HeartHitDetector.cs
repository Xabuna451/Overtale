using UnityEngine;

public class HeartHitDetector : MonoBehaviour
{
    [Header("피격 판정")]
    [SerializeField] private LayerMask bulletLayer = -1;
    [SerializeField] private float hitRadius = 0.45f;
    [SerializeField] private Transform hitCheckCenter;

    private Collider2D[] hitBuffer = new Collider2D[64];

    Heart heart;
    HeartHealth health;
    HeartMovement movement;    // 필요하면 위치 참조용

    public void Init(Heart heart)
    {
        this.heart = heart;
        this.health = heart?.Health;
        this.movement = heart?.Movement;
    }

    // Heart.Update()에서 호출
    public void CheckHit()
    {
        if (health == null) return;
        if (health.IsInvincible || health.hp <= 0) return;

        Vector2 center;
        if (hitCheckCenter != null)
            center = hitCheckCenter.position;
        else if (movement != null)
            center = movement.Position;
        else
            center = transform.position;

        int count = Physics2D.OverlapCircleNonAlloc(center, hitRadius, hitBuffer, bulletLayer);
        if (count <= 0) return;

        int maxDamage = 0;

        // 1) 이번 프레임에 닿은 탄들 중 최댓값 한 번만 적용
        for (int i = 0; i < count; i++)
        {
            var col = hitBuffer[i];
            var bullet = col ? col.GetComponent<Bullet>() : null;
            if (bullet == null) continue;

            int dmg = (bullet.stats != null) ? bullet.stats.damage : 1;
            if (dmg > maxDamage) maxDamage = dmg;
        }

        if (maxDamage > 0)
        {
            health.Damaged(maxDamage);
        }

        // 2) 맞은 탄들은 전부 제거(풀 반환)
        for (int i = 0; i < count; i++)
        {
            var col = hitBuffer[i];
            var bullet = col ? col.GetComponent<Bullet>() : null;
            if (bullet != null)
            {
                bullet.Despawn();
            }

            hitBuffer[i] = null;
        }
    }

    // #if UNITY_EDITOR
    //     void OnDrawGizmosSelected()
    //     {
    //         Vector3 center;
    //         if (hitCheckCenter != null)
    //             center = hitCheckCenter.position;
    //         else
    //             center = transform.position;

    //         Gizmos.color = new Color(1, 0, 0, 0.3f);
    //         Gizmos.DrawSphere(center, hitRadius);
    //         Gizmos.color = Color.red;
    //         Gizmos.DrawWireSphere(center, hitRadius);
    //     }
    // #endif
}
