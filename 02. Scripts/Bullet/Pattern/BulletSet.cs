using UnityEngine;

[System.Serializable]
public class BulletSet
{
    public ShotPatternAsset pattern;
    public BulletStatsAsset stats;
    public BulletMoveAsset move;

    public int maxFireCount = -1;
}

public struct BulletSpawnContext
{
    public Vector2 origin;

    public Transform player;         // Heart
    public Transform auxTarget;
    public Transform moveTarget;     // Homing/Orbit용 (기존 targetForMove)
}
