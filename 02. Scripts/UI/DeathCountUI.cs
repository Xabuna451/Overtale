using UnityEngine;
using UnityEngine.UI;

public class DeathCountUI : MonoBehaviour
{
    public Text txt;

    void Start()
    {
        Refresh();
    }

    public void Refresh()
    {
        if (!txt) return;

        int count = SaveManager.Instance ? SaveManager.Instance.GetDeathCount() : 0;

        txt.text = $"죽음 횟수: {count}";
    }

    void Update()
    {
        // 심플하게 항상 갱신해도 되고,
        // 나중에 이벤트로만 갱신하게 바꿔도 됨
        // 이벤트 처리 후 리게임 만들기 Refresh();
    }
}
