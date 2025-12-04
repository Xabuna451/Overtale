using UnityEngine;

[CreateAssetMenu(menuName = "Bullet/Wave")]
public class WaveAsset : ScriptableObject
{
    [Header("시간/횟수")]
    public float duration = 5f;         // 웨이브 전체 길이
    public float fireInterval = 0.2f;   // 발사 간격
    public int maxFireCount = -1;       // -1이면 무제한

    [Header("패턴/탄 정보")]
    public BulletPatternAsset pattern;
    public BulletStatsAsset bulletStats;
    public BulletMoveProfile moveProfile;

    [Header("스핀 옵션")]
    public float spinPerShotDeg = 0f;

    [Header("기타")]
    public bool loop = false;
}
