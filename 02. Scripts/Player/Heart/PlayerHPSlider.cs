using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHPSlider : MonoBehaviour
{
    [SerializeField] private Heart heart;
    Slider slider;

    void Awake()
    {
        slider = GetComponent<Slider>();
        slider.maxValue = heart.Health.maxHp;
    }

    void Update()
    {
        slider.value = heart.Health.hp;
    }

}
