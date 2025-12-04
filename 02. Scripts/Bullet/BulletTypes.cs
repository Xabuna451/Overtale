using UnityEngine;

public enum BulletMoveType
{
    Straight,   // 직선
    Sine,       // 사인파
    Accel,      // 가속
    Homing      // 유도 (타겟 필요)
}
public enum BulletPatternType
{
    Fan,        // 부채꼴 (지금 구조)
    Ring        // 원형 링 360로 발사
}