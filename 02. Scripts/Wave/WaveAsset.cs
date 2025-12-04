using UnityEngine;

[CreateAssetMenu(menuName = "Bullet/Wave")]
public class WaveAsset : ScriptableObject
{
    [Header("시간/횟수")]
    public float duration = 5f;
    public float fireInterval = 0.2f;
    public int maxFireCount = -1;

    [Header("패턴/탄 정보")]
    public BulletPatternAsset pattern;
    public BulletStatsAsset bulletStats;
    public BulletMoveProfile moveProfile;

    [Header("기타")]
    public bool loop = false;
}
