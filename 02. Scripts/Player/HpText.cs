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
       // heart = GetComponent<Heart>();
        hp = GetComponent<Text>();
    }

    void Update()
    {
        hp.text = $"{heart.hp}/20";
    }
}
