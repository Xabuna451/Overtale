using UnityEngine;

[CreateAssetMenu(menuName = "Bullet/Stats")]
public class BulletStatsAsset : ScriptableObject
{
    [Header("전투 수치")]
    public int damage = 1;
    public float speed = 5f;
    public float lifetime = 4f;

    [Header("비주얼")]
    public GameObject bulletPrefab;
}
