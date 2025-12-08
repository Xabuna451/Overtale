using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class StartBtn : MonoBehaviour
{
    public void LoadScene()
    {
        SoundManager.Instance.PlaySFX(1);
        SceneManager.LoadScene("BattleScene");
    }
}
