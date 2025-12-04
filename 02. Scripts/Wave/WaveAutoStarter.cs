using UnityEngine;

public class WaveAutoStarter : MonoBehaviour
{
    public WaveRunner waveRunner;
    public WaveAsset wave;

    void Start()
    {
        if (waveRunner && wave)
        {
            waveRunner.Begin(wave);
        }
        else
        {
            Debug.LogWarning("[WaveAutoStarter] waveRunner 또는 wave가 비어 있음");
        }
    }
}
