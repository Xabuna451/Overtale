using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HpText : MonoBehaviour
{
    [SerializeField] private Heart heart;
    [SerializeField] private Text hp;

    void Awake()
    {
        hp = GetComponent<Text>();
    }

    void Update()
    {
        hp.text = $"{heart.Health.hp}/{heart.Health.maxHp}";
    }
}
