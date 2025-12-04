using System.Collections.Generic;
using UnityEngine;

public class BulletPool : MonoBehaviour
{
    [Header("풀링 설정")]
    public Bullet bulletPrefab;
    public int initialSize = 50;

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
        bullet.OwnerPool = this;   // Bullet에서 자기 풀 역참조할 수 있게
        pool.Enqueue(bullet);
        return bullet;
    }

    public Bullet GetBullet()
    {
        if (pool.Count == 0)
            CreateNewBullet();

        var bullet = pool.Dequeue();
        bullet.gameObject.SetActive(true);
        return bullet;
    }

    public void Return(Bullet bullet)
    {
        if (!bullet) return;

        bullet.gameObject.SetActive(false);
        pool.Enqueue(bullet);
    }
}
