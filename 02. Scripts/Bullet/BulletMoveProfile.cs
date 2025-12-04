using UnityEngine;

[CreateAssetMenu(menuName = "Bullet/MoveProfile")]
public class BulletMoveProfile : ScriptableObject
{
    [Header("타입 선택")]
    public BulletMoveType moveType = BulletMoveType.Straight;

    [Header("공통 기본 속도(Stats 없을 때 fallback)")]
    public float baseSpeed = 5f;

    [Header("총알 회전 옵션")]
    public bool rotateBullet = false;
    public float rotateSpeed = 180f; // 초당 회전 각도

    [Header("사인 이동 설정")]
    public float sineAmplitude = 0.5f;
    public float sineFrequency = 5f;

    [Header("가속 이동 설정")]
    public float accel = 2f;

    [Header("유도 이동 설정")]
    public float homingTurnSpeed = 180f; // deg/sec
}
