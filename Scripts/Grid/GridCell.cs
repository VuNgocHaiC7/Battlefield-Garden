using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridCell : MonoBehaviour
{
    public GridType gridType;

    private GameObject _plant = null; //Cây đang trồng trên ô này
    private GameObject _lilyPad = null; // Lá bèo nếu có 
    private GameObject _pot = null; // Chậu nếu có

    private PlantSelector plantSelector;

    private void Start()
    {
        plantSelector = FindObjectOfType<PlantSelector>();
    }

    private void OnMouseDown()
    {
        if (plantSelector != null)
        {
            plantSelector.TryPlant(this);
        }
    }

    public bool CanPlacePlant(GameObject plantPrefab)
    {
        if(plantPrefab == null) return false;

        Plant incomingPlant = plantPrefab.GetComponent<Plant>();
        if (incomingPlant == null) return false;

        switch (incomingPlant.plantType)
        {
            case PlantType.Ground:
                if (_plant == null && (gridType == GridType.Ground || _lilyPad != null || _pot != null))
                {
                    return true;
                }
                break;
            case PlantType.Water:
                if(_lilyPad == null && _plant == null && gridType == GridType.Water)
                {
                    return true;
                }
                break;
            case PlantType.Pot:
                if (_pot == null && _plant == null && gridType == GridType.Roof)
                {
                    return true;
                }
                break;
        }
        return false;
    }

    // Đặt cây vào ô này
    public void SetPlant(GameObject newPlant)
    {
        if (newPlant == null)
        {
            _plant = null;
            _lilyPad = null;
            _pot = null;
            return;
        }

        Plant incomingPlant = newPlant.GetComponent<Plant>();
        if (incomingPlant == null) return;

        switch (incomingPlant.plantType)
        {
            case PlantType.Water:
                if(_lilyPad == null && _plant == null && gridType == GridType.Water)
                {
                    _lilyPad = newPlant;
                }
                break;
            case PlantType.Pot:
                if(_pot == null && _plant == null && gridType == GridType.Roof)
                {
                    _pot = newPlant;
                }
                break;
            case PlantType.Ground:
                if (_plant == null && (gridType == GridType.Ground || _lilyPad != null || _pot != null))
                {
                    _plant = newPlant;
                }
                break;
        }

        newPlant.transform.SetParent(this.transform);
    }

    public GridType GetGridType()
    {
        return gridType;
    }

    public GameObject GetMainPlant()
    {
        return _plant;
    }

    public GameObject GetLiLyPad()
    {
        return _lilyPad;
    }

    public GameObject GetPot()
    {
        return _pot;
    }

}
