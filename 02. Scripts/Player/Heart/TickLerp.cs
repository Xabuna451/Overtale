using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TickLerp : MonoBehaviour
{
    Heart heart;
    Image image;
    Slider slider;
    float timer;
    void Awake()
    {
        image = GetComponent<Image>();
        slider = GetComponentInParent<Slider>();
        timer = 0;
        if (!heart) heart = FindFirstObjectByType<Heart>();
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer <= 0.1f) return;

        if (image.fillAmount == slider.value) return;

        image.fillAmount = Mathf.Lerp(image.fillAmount, slider.value / heart.Health.maxHp, 0.1f);
        timer = 0;
    }
}
