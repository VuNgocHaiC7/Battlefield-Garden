using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopSunManager : MonoBehaviour
{
    public TextMeshProUGUI textSun;
    public int selectPlantCost;
    public GameObject donSelect;

    private SunManager _sunManager;

    private void Start()
    {
        _sunManager = FindObjectOfType<SunManager>();
        UpdateSunText();

        if (donSelect != null)
            donSelect.SetActive(false);
    }

    private void Update()
    {
        UpdateDonSelect();
    }

    public void SubtractionPlant(GameObject plantPrefabs, int sunPlant)
    {
        if(plantPrefabs == null) return;

        Plant plant = plantPrefabs.GetComponent<Plant>();
        if (plant == null) return;

        if(_sunManager.totalSun >= sunPlant)
        { 
            _sunManager.totalSun -= sunPlant;
            UpdateSunText();
            UpdateDonSelect();
        }

    }

    public void SelectedPlant(int plantCost)
    {
        selectPlantCost = plantCost;
        UpdateDonSelect();
    }

    public void UpdateSunText()
    {
        textSun.text = _sunManager.totalSun.ToString();
    }

    public bool HasEnoughSun(int cost)
    {
        return _sunManager.totalSun >= cost; //Nếu đủ trả về true, và ngược lại
    }

    public void UpdateDonSelect()
    {
        if (!HasEnoughSun(selectPlantCost))
        {
            donSelect.SetActive(true);
        }
        else
        {
            donSelect.SetActive(false);
        }
    }

}
