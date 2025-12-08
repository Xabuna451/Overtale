using System.Collections.Generic;
using UnityEngine;

public class BulletPool : MonoBehaviour
{
    [Header("풀링 설정")]
    public Bullet bulletPrefab;
    public int initialSize = 300;

    readonly Queue<Bullet> pool = new Queue<Bullet>();

    void Awake()
    {
        if (!bulletPrefab)
        {
            Debug.LogError("[BulletPool] bulletPrefab 비어 있음");
            return;
        }

        for (int i = 0; i < initialSize; i++)
        {
            CreateNewBullet();
        }
    }

    Bullet CreateNewBullet()
    {
        var bullet = Instantiate(bulletPrefab, transform);
        bullet.gameObject.SetActive(false);
        bullet.OwnerPool = this;
        pool.Enqueue(bullet);
        return bullet;
    }

    public Bullet GetBullet()
    {
        if (pool.Count == 0)
            CreateNewBullet();

        var bullet = pool.Dequeue();
        bullet.gameObject.SetActive(true);


        bullet.lifeTimer = 0f;
        bullet.Direction = Vector2.zero;
        bullet.CurrentSpeed = 0f;
        bullet.homingTarget = null;

        return bullet;
    }

    public void Return(Bullet bullet)
    {
        if (!bullet) return;

        bullet.gameObject.SetActive(false);

        pool.Enqueue(bullet);
    }
}
