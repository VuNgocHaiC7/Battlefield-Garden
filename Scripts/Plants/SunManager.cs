using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SunManager : MonoBehaviour
{
    public static SunManager Instance; //Tao singleton để dễ dàng gọi mà không bắt cứ phải tạo lại
    public int totalSun;
    public TextMeshProUGUI sunText;

    private void Awake()
    {
        Instance = this;
        UpdateSunText();
        
    }

    public void AddSun(int sun)
    {
        totalSun += sun;
        //Debug.Log("Update sun" + totalSun);
        UpdateSunText();
    }

    private void UpdateSunText()
    {
        sunText.text = totalSun.ToString();
        //Debug.Log("Sun: " + sunText.text);
    }
}
