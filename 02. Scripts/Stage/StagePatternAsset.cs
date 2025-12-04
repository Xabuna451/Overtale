using UnityEngine;

[System.Serializable]
public class WaveEntry
{
    public WaveAsset wave;
    public float delayAfterWave = 0.5f; // 웨이브 끝난 뒤 다음까지 0.5초 대기
}

[CreateAssetMenu(menuName = "Bullet/StagePattern")]
public class StagePatternAsset : ScriptableObject
{
    [Header("웨이브 배열")]
    public WaveEntry[] waves;
    public bool loop = false;
}
